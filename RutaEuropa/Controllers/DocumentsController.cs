using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // Documentos del estudiante: solo se guarda INFORMACIÓN (nombre, estado, notas), no el archivo.
    // Regla de seguridad: TODAS las consultas filtran por el UserId del claim.
    // Si alguien escribe el id de un documento ajeno en la URL, recibe 404.
    [Authorize]
    public class DocumentsController : Controller
    {
        private readonly AppDbContext _context;

        public DocumentsController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Documents
        public async Task<IActionResult> Index()
        {
            var documents = await _context.UserDocuments
                .AsNoTracking()
                .Include(d => d.Requirement)
                .Where(d => d.UserId == CurrentUserId)
                .OrderBy(d => d.Status).ThenBy(d => d.Name)
                .ToListAsync();

            // ¿Cuántos requisitos aplicables todavía no tienen documento? (para el botón de sugeridos)
            var snapshot = await ChecklistSnapshot.LoadAsync(_context, CurrentUserId);
            var withDocument = documents.Where(d => d.RequirementId.HasValue).Select(d => d.RequirementId!.Value).ToHashSet();
            ViewBag.SuggestedCount = snapshot.Applicable.Count(r => !withDocument.Contains(r.RequirementId));

            return View(documents);
        }

        // GET: /Documents/Create
        public async Task<IActionResult> Create()
        {
            var model = new DocumentFormViewModel();
            model.Requirements = await BuildRequirementListAsync(null);
            return View(model);
        }

        // POST: /Documents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DocumentFormViewModel model)
        {
            await ValidateAsync(model, currentRequirementId: null);
            if (!ModelState.IsValid)
            {
                model.Requirements = await BuildRequirementListAsync(model.RequirementId);
                return View(model);
            }

            var document = new UserDocument { UserId = CurrentUserId };
            CopyFields(model, document);
            _context.UserDocuments.Add(document);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Documento \"{document.Name}\" agregado.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Documents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var document = await FindOwnAsync(id.Value);
            if (document == null) return NotFound();

            var model = new DocumentFormViewModel
            {
                UserDocumentId = document.UserDocumentId,
                Name = document.Name,
                Status = document.Status,
                Notes = document.Notes,
                RequirementId = document.RequirementId
            };
            model.Requirements = await BuildRequirementListAsync(document.RequirementId);
            return View(model);
        }

        // POST: /Documents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DocumentFormViewModel model)
        {
            var document = await FindOwnAsync(id);
            if (document == null) return NotFound();

            await ValidateAsync(model, currentRequirementId: document.RequirementId);
            if (!ModelState.IsValid)
            {
                model.UserDocumentId = id;
                model.Requirements = await BuildRequirementListAsync(model.RequirementId);
                return View(model);
            }

            CopyFields(model, document);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Documento \"{document.Name}\" actualizado.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Documents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var document = await _context.UserDocuments.AsNoTracking().Include(d => d.Requirement)
                .FirstOrDefaultAsync(d => d.UserDocumentId == id && d.UserId == CurrentUserId);
            if (document == null) return NotFound();
            return View(document);
        }

        // POST: /Documents/Delete/5  → es un dato del propio estudiante: se borra de verdad.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var document = await FindOwnAsync(id);
            if (document == null) return NotFound();

            _context.UserDocuments.Remove(document);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Documento \"{document.Name}\" eliminado.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Documents/GenerateSuggested
        // Crea un documento "Pendiente" por cada requisito aplicable que todavía no tenga uno.
        // Se puede pulsar varias veces: nunca duplica.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateSuggested()
        {
            int userId = CurrentUserId;
            var snapshot = await ChecklistSnapshot.LoadAsync(_context, userId);

            var alreadyLinked = (await _context.UserDocuments
                .Where(d => d.UserId == userId && d.RequirementId != null)
                .Select(d => d.RequirementId!.Value)
                .ToListAsync()).ToHashSet();

            var newDocuments = snapshot.Applicable
                .Where(r => !alreadyLinked.Contains(r.RequirementId))
                .Select(r => new UserDocument
                {
                    UserId = userId,
                    RequirementId = r.RequirementId,
                    Name = r.Title.Length > 150 ? r.Title[..150] : r.Title,
                    Status = DocumentStatus.Pending,
                    UpdatedAt = DateTime.Now
                })
                .ToList();

            if (newDocuments.Count == 0)
            {
                TempData["Warning"] = "Ya tienes un documento para cada requisito de tu checklist.";
            }
            else
            {
                _context.UserDocuments.AddRange(newDocuments);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Se agregaron {newDocuments.Count} documento(s) sugerido(s) como Pendientes.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ==================== Métodos de ayuda ====================

        private Task<UserDocument?> FindOwnAsync(int id) =>
            _context.UserDocuments.FirstOrDefaultAsync(d => d.UserDocumentId == id && d.UserId == CurrentUserId);

        private async Task ValidateAsync(DocumentFormViewModel model, int? currentRequirementId)
        {
            if (!Enum.IsDefined(model.Status))
                ModelState.AddModelError(nameof(model.Status), "Elige un estado válido.");

            // El requisito debe ser uno de MI checklist (o el que el documento ya tenía).
            if (model.RequirementId.HasValue && model.RequirementId != currentRequirementId)
            {
                var snapshot = await ChecklistSnapshot.LoadAsync(_context, CurrentUserId);
                if (!snapshot.Applicable.Any(r => r.RequirementId == model.RequirementId))
                    ModelState.AddModelError(nameof(model.RequirementId), "Elige un requisito de tu checklist.");
            }
        }

        private static void CopyFields(DocumentFormViewModel from, UserDocument to)
        {
            to.Name = from.Name.Trim();
            to.Status = from.Status;
            to.Notes = from.Notes?.Trim();
            to.RequirementId = from.RequirementId;
            to.UpdatedAt = DateTime.Now;
        }

        // Combo con los requisitos de MI checklist (+ el que ya tenía el documento).
        private async Task<SelectList> BuildRequirementListAsync(int? selectedId)
        {
            var snapshot = await ChecklistSnapshot.LoadAsync(_context, CurrentUserId);
            var items = snapshot.Applicable
                .Select(r => new { r.RequirementId, Text = (r.Stage == RequirementStage.PreTravel ? "Antes · " : "Después · ") + r.Title })
                .ToList();

            if (selectedId.HasValue && !items.Any(i => i.RequirementId == selectedId))
            {
                var current = await _context.Requirements.AsNoTracking().FirstOrDefaultAsync(r => r.RequirementId == selectedId);
                if (current != null) items.Add(new { current.RequirementId, Text = current.Title + " (ya no aplica)" });
            }

            return new SelectList(items, "RequirementId", "Text", selectedId);
        }
    }
}
