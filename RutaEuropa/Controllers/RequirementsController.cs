using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Filters;
using RutaEuropa.Models;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // CRUD de requisitos del checklist. Mismo patrón que CoursesController:
    // si un requisito está en uso (progreso del checklist o documentos de estudiantes) se DESACTIVA;
    // si nadie lo usa, se borra.
    [Authorize(Roles = "Admin")]
    [RequireRecentVerification] // cambios críticos: huella en los últimos 30 minutos
    public class RequirementsController : Controller
    {
        private readonly AppDbContext _context;

        public RequirementsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Requirements?status=active|inactive|all
        public async Task<IActionResult> Index(string status = "active")
        {
            IQueryable<Requirement> query = _context.Requirements.AsNoTracking().Include(r => r.OfficialSource);
            if (status == "active") query = query.Where(r => r.IsActive);
            else if (status == "inactive") query = query.Where(r => !r.IsActive);

            ViewBag.Status = status;
            return View(await query.OrderBy(r => r.Stage).ThenBy(r => r.SortOrder).ToListAsync());
        }

        // GET: /Requirements/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var requirement = await _context.Requirements.AsNoTracking().Include(r => r.OfficialSource)
                .FirstOrDefaultAsync(r => r.RequirementId == id);
            if (requirement == null) return NotFound();

            ViewBag.UsageCount = await CountUsageAsync(requirement.RequirementId);
            return View(requirement);
        }

        // GET: /Requirements/Create
        public async Task<IActionResult> Create()
        {
            var model = new RequirementFormViewModel { Requirement = new Requirement { IsActive = true, IsMandatory = true } };
            model.Sources = await BuildSourcesAsync(null);
            return View(model);
        }

        // POST: /Requirements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequirementFormViewModel model)
        {
            ValidateExtra(model.Requirement);
            if (!ModelState.IsValid)
            {
                model.Sources = await BuildSourcesAsync(model.Requirement.OfficialSourceId);
                return View(model);
            }

            var requirement = new Requirement();
            CopyFields(model.Requirement, requirement);
            _context.Requirements.Add(requirement);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Requisito \"{requirement.Title}\" creado.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Requirements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var requirement = await _context.Requirements.AsNoTracking().FirstOrDefaultAsync(r => r.RequirementId == id);
            if (requirement == null) return NotFound();

            var model = new RequirementFormViewModel { Requirement = requirement };
            model.Sources = await BuildSourcesAsync(requirement.OfficialSourceId);
            return View(model);
        }

        // POST: /Requirements/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RequirementFormViewModel model)
        {
            ValidateExtra(model.Requirement);
            if (!ModelState.IsValid)
            {
                model.Requirement.RequirementId = id;
                model.Sources = await BuildSourcesAsync(model.Requirement.OfficialSourceId);
                return View(model);
            }

            var requirement = await _context.Requirements.FindAsync(id);
            if (requirement == null) return NotFound();

            CopyFields(model.Requirement, requirement);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Requisito \"{requirement.Title}\" actualizado.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Requirements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var requirement = await _context.Requirements.AsNoTracking().Include(r => r.OfficialSource)
                .FirstOrDefaultAsync(r => r.RequirementId == id);
            if (requirement == null) return NotFound();

            ViewBag.UsageCount = await CountUsageAsync(requirement.RequirementId);
            return View(requirement);
        }

        // POST: /Requirements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var requirement = await _context.Requirements.FindAsync(id);
            if (requirement == null) return NotFound();

            if (await CountUsageAsync(id) > 0)
            {
                requirement.IsActive = false;
                TempData["Warning"] = $"El requisito \"{requirement.Title}\" está en uso, así que se DESACTIVÓ en lugar de borrarse.";
                await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Warning"]!);
            }
            else
            {
                _context.Requirements.Remove(requirement);
                TempData["Success"] = $"Requisito \"{requirement.Title}\" eliminado.";
                await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ==================== Métodos de ayuda ====================

        private async Task<int> CountUsageAsync(int requirementId)
        {
            return await _context.UserRequirementProgress.CountAsync(p => p.RequirementId == requirementId)
                 + await _context.UserDocuments.CountAsync(d => d.RequirementId == requirementId);
        }

        private void ValidateExtra(Requirement requirement)
        {
            VerificationRules.Validate(ModelState, "Requirement", requirement.LastVerifiedDate, requirement.OfficialSourceId);

            if (!Enum.IsDefined(requirement.Stage))
                ModelState.AddModelError("Requirement.Stage", "Elige una etapa válida.");
            if (!Enum.IsDefined(requirement.Condition))
                ModelState.AddModelError("Requirement.Condition", "Elige una condición válida.");
        }

        private static void CopyFields(Requirement from, Requirement to)
        {
            to.Title = from.Title.Trim();
            to.Description = from.Description?.Trim();
            to.Stage = from.Stage;
            to.SortOrder = from.SortOrder;
            to.IsMandatory = from.IsMandatory;
            to.Condition = from.Condition;
            to.IsActive = from.IsActive;
            to.OfficialSourceId = from.OfficialSourceId;
            to.LastVerifiedDate = from.LastVerifiedDate?.Date;
        }

        private async Task<SelectList> BuildSourcesAsync(int? selectedId)
        {
            var sources = await _context.OfficialSources.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
            return new SelectList(sources, "OfficialSourceId", "Name", selectedId);
        }
    }
}
