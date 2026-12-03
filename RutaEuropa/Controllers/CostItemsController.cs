using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Filters;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // CRUD de costos (Pagos y Fondos a demostrar). Mismo patrón que CoursesController.
    // Como los servicios, ninguna tabla apunta a un costo (los presupuestos guardan una copia),
    // así que la pantalla de eliminar ofrece DESACTIVAR (recomendado) o borrar.
    [Authorize(Roles = "Admin")]
    [RequireRecentVerification] // cambios críticos: huella en los últimos 30 minutos
    public class CostItemsController : Controller
    {
        private readonly AppDbContext _context;

        public CostItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /CostItems?status=active|inactive|all
        public async Task<IActionResult> Index(string status = "active")
        {
            IQueryable<CostItem> query = _context.CostItems.AsNoTracking().Include(c => c.OfficialSource);
            if (status == "active") query = query.Where(c => c.IsActive);
            else if (status == "inactive") query = query.Where(c => !c.IsActive);

            ViewBag.Status = status;
            // Primero los pagos y después los fondos, para que se lean como en la calculadora.
            return View(await query.OrderBy(c => c.CostType).ThenBy(c => c.Name).ToListAsync());
        }

        // GET: /CostItems/Create
        public async Task<IActionResult> Create()
        {
            var model = new CostItemFormViewModel { CostItem = new CostItem { IsActive = true } };
            model.Sources = await BuildSourcesAsync(null);
            return View(model);
        }

        // POST: /CostItems/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CostItemFormViewModel model)
        {
            ValidateExtra(model.CostItem);
            if (!ModelState.IsValid)
            {
                model.Sources = await BuildSourcesAsync(model.CostItem.OfficialSourceId);
                return View(model);
            }

            var item = new CostItem();
            CopyFields(model.CostItem, item);
            _context.CostItems.Add(item);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Costo \"{item.Name}\" creado.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /CostItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.CostItems.AsNoTracking().FirstOrDefaultAsync(c => c.CostItemId == id);
            if (item == null) return NotFound();

            var model = new CostItemFormViewModel { CostItem = item };
            model.Sources = await BuildSourcesAsync(item.OfficialSourceId);
            return View(model);
        }

        // POST: /CostItems/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CostItemFormViewModel model)
        {
            ValidateExtra(model.CostItem);
            if (!ModelState.IsValid)
            {
                model.CostItem.CostItemId = id;
                model.Sources = await BuildSourcesAsync(model.CostItem.OfficialSourceId);
                return View(model);
            }

            var item = await _context.CostItems.FindAsync(id);
            if (item == null) return NotFound();

            CopyFields(model.CostItem, item);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Costo \"{item.Name}\" actualizado.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /CostItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = await _context.CostItems.AsNoTracking().Include(c => c.OfficialSource).FirstOrDefaultAsync(c => c.CostItemId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /CostItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, bool permanently = false)
        {
            var item = await _context.CostItems.FindAsync(id);
            if (item == null) return NotFound();

            if (permanently)
            {
                _context.CostItems.Remove(item);
                TempData["Success"] = $"Costo \"{item.Name}\" eliminado.";
                await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            }
            else
            {
                item.IsActive = false;
                TempData["Success"] = $"Costo \"{item.Name}\" desactivado: ya no se suma en la calculadora.";
                await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ==================== Métodos de ayuda ====================

        private void ValidateExtra(CostItem item)
        {
            VerificationRules.Validate(ModelState, "CostItem", item.LastVerifiedDate, item.OfficialSourceId);

            // El enum llega como número: comprobamos que sea 1 (Pago) o 2 (Fondos).
            if (!Enum.IsDefined(item.CostType))
                ModelState.AddModelError("CostItem.CostType", "Elige un tipo de costo válido.");
        }

        private static void CopyFields(CostItem from, CostItem to)
        {
            to.Name = from.Name.Trim();
            to.Description = from.Description?.Trim();
            to.AmountEur = from.AmountEur;
            to.CostType = from.CostType;
            to.IsPerWeek = from.IsPerWeek;
            to.IsMandatory = from.IsMandatory;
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
