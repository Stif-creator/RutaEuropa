using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Filters;
using RutaEuropa.Services;
using RutaEuropa.Models;

namespace RutaEuropa.Controllers
{
    // CRUD de fuentes oficiales. Mismo patrón que CoursesController.
    // Diferencia: las fuentes no tienen IsActive. Si una fuente está en uso,
    // NO se puede borrar (se bloquea con un mensaje), porque los datos perderían su respaldo.
    [Authorize(Roles = "Admin")]
    [RequireRecentVerification] // cambios críticos: huella en los últimos 30 minutos
    public class OfficialSourcesController : Controller
    {
        private readonly AppDbContext _context;

        public OfficialSourcesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /OfficialSources
        public async Task<IActionResult> Index()
        {
            var sources = await _context.OfficialSources
                .AsNoTracking()
                .Include(s => s.Courses)
                .Include(s => s.CostItems)
                .Include(s => s.Requirements)
                .OrderBy(s => s.Name)
                .ToListAsync();
            return View(sources);
        }

        // GET: /OfficialSources/Create
        public IActionResult Create()
        {
            return View(new OfficialSource());
        }

        // POST: /OfficialSources/Create
        // [Bind] = lista blanca: solo se aceptan Name y Url del formulario.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Url")] OfficialSource source)
        {
            if (!ModelState.IsValid) return View(source);

            _context.OfficialSources.Add(new OfficialSource { Name = source.Name.Trim(), Url = source.Url.Trim() });
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Fuente \"{source.Name}\" creada.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /OfficialSources/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var source = await _context.OfficialSources.AsNoTracking().FirstOrDefaultAsync(s => s.OfficialSourceId == id);
            if (source == null) return NotFound();
            return View(source);
        }

        // POST: /OfficialSources/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Name,Url")] OfficialSource form)
        {
            if (!ModelState.IsValid)
            {
                form.OfficialSourceId = id;
                return View(form);
            }

            var source = await _context.OfficialSources.FindAsync(id);
            if (source == null) return NotFound();

            source.Name = form.Name.Trim();
            source.Url = form.Url.Trim();
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Fuente \"{source.Name}\" actualizada.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /OfficialSources/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var source = await _context.OfficialSources.AsNoTracking().FirstOrDefaultAsync(s => s.OfficialSourceId == id);
            if (source == null) return NotFound();

            ViewBag.UsageCount = await CountUsageAsync(source.OfficialSourceId);
            return View(source);
        }

        // POST: /OfficialSources/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var source = await _context.OfficialSources.FindAsync(id);
            if (source == null) return NotFound();

            if (await CountUsageAsync(id) > 0)
            {
                TempData["Warning"] = $"No se puede eliminar \"{source.Name}\": la usan cursos, costos o requisitos. Primero cámbiales la fuente.";
                return RedirectToAction(nameof(Index));
            }

            _context.OfficialSources.Remove(source);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Fuente \"{source.Name}\" eliminada.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        private async Task<int> CountUsageAsync(int sourceId)
        {
            return await _context.Courses.CountAsync(c => c.OfficialSourceId == sourceId)
                 + await _context.CostItems.CountAsync(c => c.OfficialSourceId == sourceId)
                 + await _context.Requirements.CountAsync(r => r.OfficialSourceId == sourceId);
        }
    }
}
