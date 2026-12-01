using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Services;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;

namespace RutaEuropa.Controllers
{
    // Contacto con un asesor.
    //   Estudiante: /AdvisorRequests/Create  → formulario + "mis solicitudes".
    //   Asesor:     /AdvisorRequests         → listado + "Marcar atendida" (rol Advisor).
    [Authorize] // como mínimo hay que haber iniciado sesión; las acciones del asesor piden además el rol Advisor
    public class AdvisorRequestsController : Controller
    {
        private readonly AppDbContext _context;

        public AdvisorRequestsController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // ==================== Estudiante ====================

        // GET: /AdvisorRequests/Create  → nombre y correo precargados desde la cuenta.
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Create()
        {
            var phone = await _context.StudentProfiles
                .Where(p => p.UserId == CurrentUserId)
                .Select(p => p.Phone)
                .FirstOrDefaultAsync();

            var page = new AdvisorContactPageViewModel
            {
                Form = new AdvisorRequestFormViewModel
                {
                    FullName = User.Identity!.Name ?? string.Empty,
                    Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
                    Phone = phone
                },
                MyRequests = await LoadMyRequestsAsync()
            };
            return View(page);
        }

        // POST: /AdvisorRequests/Create
        // [Bind(Prefix = "Form")]: los campos llegan como "Form.Message", etc.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Create([Bind(Prefix = "Form")] AdvisorRequestFormViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View(new AdvisorContactPageViewModel { Form = form, MyRequests = await LoadMyRequestsAsync() });
            }

            _context.AdvisorRequests.Add(new AdvisorRequest
            {
                UserId = CurrentUserId,                 // del claim, nunca del formulario
                FullName = form.FullName.Trim(),
                Email = form.Email.Trim().ToLowerInvariant(),
                Phone = string.IsNullOrWhiteSpace(form.Phone) ? null : form.Phone.Trim(),
                Message = form.Message.Trim(),
                Status = AdvisorRequestStatus.New,      // siempre nace como "Nueva"
                CreatedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            Notifier.AddForAdvisors(_context, $"Nueva solicitud de contacto de {User.Identity!.Name}.", "/AdvisorRequests", Notifier.KindMessage);
            await Auditor.LogAsync(_context, User, Auditor.Requests, "Envió una solicitud de contacto al asesor");
            TempData["Success"] = "¡Tu consulta fue enviada! Un asesor te contactará pronto.";
            return RedirectToAction(nameof(Create));
        }

        private Task<List<AdvisorRequest>> LoadMyRequestsAsync() =>
            _context.AdvisorRequests
                .AsNoTracking()
                .Where(a => a.UserId == CurrentUserId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

        // ==================== Admin ====================

        // GET: /AdvisorRequests?status=new|attended|all
        [Authorize(Roles = "Advisor")]
        public async Task<IActionResult> Index(string status = "new")
        {
            IQueryable<AdvisorRequest> query = _context.AdvisorRequests.AsNoTracking();
            if (status == "new") query = query.Where(a => a.Status == AdvisorRequestStatus.New);
            else if (status == "attended") query = query.Where(a => a.Status == AdvisorRequestStatus.Attended);

            ViewBag.Status = status;
            ViewBag.NewCount = await _context.AdvisorRequests.CountAsync(a => a.Status == AdvisorRequestStatus.New);
            // Las nuevas primero; dentro de cada grupo, las más antiguas primero (orden de atención).
            return View(await query.OrderBy(a => a.Status).ThenBy(a => a.CreatedAt).ToListAsync());
        }

        // POST: /AdvisorRequests/MarkAttended/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Advisor")]
        public async Task<IActionResult> MarkAttended(int id, string status = "new")
        {
            var request = await _context.AdvisorRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.Status = AdvisorRequestStatus.Attended;
            Auditor.Add(_context, User, Auditor.Requests, $"Marcó como atendida la solicitud de {request.FullName}");
            await _context.SaveChangesAsync();

            TempData["Success"] = $"La solicitud de {request.FullName} quedó marcada como atendida.";
            return RedirectToAction(nameof(Index), new { status });
        }
    }
}
