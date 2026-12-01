using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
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

        // GET: /Advisor
        public async Task<IActionResult> Index()
        {
            var model = new AdvisorDashboardViewModel
            {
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
    }
}
