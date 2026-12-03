using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Filters;
using RutaEuropa.Services;
using RutaEuropa.Models;

namespace RutaEuropa.Controllers
{
    // CRUD de servicios de la agencia. Mismo patrón que CoursesController.
    // Los servicios son precios PROPIOS de la agencia: no llevan fuente oficial ni fecha de verificación.
    // Ninguna tabla los referencia (los presupuestos guardan una copia), así que se pueden borrar;
    // aun así, la opción recomendada es desactivarlos desde "Editar" para conservar el historial.
    [Authorize(Roles = "Admin")]
    [RequireRecentVerification] // cambios críticos: huella en los últimos 30 minutos
    public class AgencyServicesController : Controller
    {
        private readonly AppDbContext _context;

        public AgencyServicesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /AgencyServices?status=active|inactive|all
        public async Task<IActionResult> Index(string status = "active")
        {
            IQueryable<AgencyService> query = _context.AgencyServices.AsNoTracking();
            if (status == "active") query = query.Where(s => s.IsActive);
            else if (status == "inactive") query = query.Where(s => !s.IsActive);

            ViewBag.Status = status;
            return View(await query.OrderBy(s => s.Name).ToListAsync());
        }

        // GET: /AgencyServices/Create
        public IActionResult Create()
        {
            return View(new AgencyService { IsActive = true });
        }

        // POST: /AgencyServices/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,PriceEur,IsActive")] AgencyService form)
        {
            if (!ModelState.IsValid) return View(form);

            var service = new AgencyService();
            CopyFields(form, service);
            _context.AgencyServices.Add(service);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Servicio \"{service.Name}\" creado.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /AgencyServices/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var service = await _context.AgencyServices.AsNoTracking().FirstOrDefaultAsync(s => s.AgencyServiceId == id);
            if (service == null) return NotFound();
            return View(service);
        }

        // POST: /AgencyServices/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Name,Description,PriceEur,IsActive")] AgencyService form)
        {
            if (!ModelState.IsValid)
            {
                form.AgencyServiceId = id;
                return View(form);
            }

            var service = await _context.AgencyServices.FindAsync(id);
            if (service == null) return NotFound();

            CopyFields(form, service);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Servicio \"{service.Name}\" actualizado.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /AgencyServices/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var service = await _context.AgencyServices.AsNoTracking().FirstOrDefaultAsync(s => s.AgencyServiceId == id);
            if (service == null) return NotFound();
            return View(service);
        }

        // POST: /AgencyServices/Delete/5  → aquí la pantalla ofrece DESACTIVAR (recomendado) o borrar.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, bool permanently = false)
        {
            var service = await _context.AgencyServices.FindAsync(id);
            if (service == null) return NotFound();

            if (permanently)
            {
                _context.AgencyServices.Remove(service);
                TempData["Success"] = $"Servicio \"{service.Name}\" eliminado.";
                await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            }
            else
            {
                service.IsActive = false;
                TempData["Success"] = $"Servicio \"{service.Name}\" desactivado: ya no aparece en la calculadora.";
                await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private static void CopyFields(AgencyService from, AgencyService to)
        {
            to.Name = from.Name.Trim();
            to.Description = from.Description?.Trim();
            to.PriceEur = from.PriceEur;
            to.IsActive = from.IsActive;
        }
    }
}
