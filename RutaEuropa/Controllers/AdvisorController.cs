using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Services;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;

namespace RutaEuropa.Controllers
{
    // Panel del ASESOR: lo que tiene pendiente hoy (documentos por revisar, mensajes sin leer
    // y solicitudes de contacto nuevas). Solo el rol Advisor.
    [Authorize(Roles = "Advisor")]
    public class AdvisorController : Controller
    {
        private readonly AppDbContext _context;

        public AdvisorController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Advisor
        public async Task<IActionResult> Index()
        {
            var model = new AdvisorDashboardViewModel
            {
                // Mi turno y el de mis compañeros (el chat es grupal: lo atiende quien esté en turno).
                IAmOnDuty = await _context.Users.Where(u => u.UserId == CurrentUserId).Select(u => u.IsOnDuty).FirstAsync(),
                Team = await _context.Users.AsNoTracking()
                    .Where(u => u.IsActive && u.Rol!.RolName == DbSeeder.RoleAdvisor)
                    .OrderByDescending(u => u.IsOnDuty).ThenBy(u => u.FullName)
                    .Select(u => new AdvisorTeamMember { FullName = u.FullName, IsOnDuty = u.IsOnDuty, IsMe = u.UserId == CurrentUserId })
                    .ToListAsync(),

                DocumentsToReview = await _context.UserRequirementProgress.CountAsync(p => p.Status == ReviewStatus.Submitted),
                UnreadMessages = await _context.AdvisorMessages.CountAsync(m => !m.IsFromAdvisor && m.ReadAt == null),
                NewRequests = await _context.AdvisorRequests.CountAsync(a => a.Status == AdvisorRequestStatus.New),
                ActiveStudents = await _context.Users.CountAsync(u => u.IsActive && u.Rol!.RolName == DbSeeder.RoleStudent),

                // Los 5 documentos que llevan más tiempo esperando (se atienden por orden de llegada).
                OldestPendingDocuments = await _context.UserRequirementProgress
                    .AsNoTracking()
                    .Where(p => p.Status == ReviewStatus.Submitted)
                    .OrderBy(p => p.UploadedAt)
                    .Take(5)
                    .Select(p => new AdvisorPendingItem
                    {
                        Title = p.Requirement!.Title,
                        StudentName = p.User!.FullName,
                        At = p.UploadedAt ?? DateTime.Now
                    })
                    .ToListAsync(),

                // Estudiantes con mensajes sin leer (LINQ group by, como los reportes de clase).
                StudentsWaitingReply = await _context.AdvisorMessages
                    .AsNoTracking()
                    .Where(m => !m.IsFromAdvisor && m.ReadAt == null)
                    .GroupBy(m => new { m.StudentUserId, m.Student!.FullName })
                    .Select(g => new AdvisorPendingItem
                    {
                        StudentUserId = g.Key.StudentUserId,
                        StudentName = g.Key.FullName,
                        Title = g.Count() + " mensaje(s) sin leer",
                        At = g.Max(m => m.SentAt)
                    })
                    .OrderBy(i => i.At)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }

        // POST: /Advisor/ToggleDuty  → entrar o salir de turno (según el horario de cada asesor).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleDuty()
        {
            var me = await _context.Users.FirstAsync(u => u.UserId == CurrentUserId);
            me.IsOnDuty = !me.IsOnDuty;
            Auditor.Add(_context, User, Auditor.Chat, me.IsOnDuty ? "Entró en turno" : "Salió de turno");
            await _context.SaveChangesAsync();

            TempData["Success"] = me.IsOnDuty
                ? "Estás EN TURNO: recibirás los avisos de los mensajes y documentos nuevos."
                : "Saliste de turno: los avisos irán a los asesores que estén en turno.";
            return RedirectToAction(nameof(Index));
        }
    }
}
