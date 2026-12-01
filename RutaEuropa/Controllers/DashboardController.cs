using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // [Authorize]: solo usuarios con sesión. Sin sesión → redirige a /Access/Login.
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // El Admin no tiene "dashboard de estudiante": va a su panel.
            if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
            if (User.IsInRole("Advisor")) return RedirectToAction("Index", "Advisor");

            // El id SIEMPRE se toma del claim de la cookie, nunca de la URL ni del formulario.
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var lastBudget = await _context.BudgetEstimates
                .AsNoTracking()
                .Include(b => b.Course)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .FirstOrDefaultAsync();

            // Perfil + requisitos que le aplican + completados (la misma "foto" que usa el Checklist).
            var checklist = await ChecklistSnapshot.LoadAsync(_context, userId);

            var model = new DashboardViewModel
            {
                FullName = User.Identity!.Name ?? string.Empty,
                ProfilePercent = ProfileCompletion.Calculate(checklist.Profile),
                ChecklistPercent = checklist.Percent(),
                ChecklistCompleted = checklist.CompletedCount(),
                ChecklistTotal = checklist.TotalCount(),
                DocumentsToUpload = checklist.CountByStatus(ReviewStatus.NotSubmitted),
                DocumentsInReview = checklist.CountByStatus(ReviewStatus.Submitted),
                DocumentsRejected = checklist.CountByStatus(ReviewStatus.Rejected),
                AdvisorRequestsTotal = await _context.AdvisorRequests.CountAsync(a => a.UserId == userId),
                AdvisorRequestsWaiting = await _context.AdvisorRequests.CountAsync(a => a.UserId == userId && a.Status == AdvisorRequestStatus.New),
                LastBudgetPaymentsEur = lastBudget?.TotalPaymentsEur,
                LastBudgetFundsEur = lastBudget?.TotalFundsEur,
                LastBudgetDate = lastBudget?.CreatedAt,
                LastBudgetCourse = lastBudget?.Course?.Name,
                LastBudgetId = lastBudget?.BudgetEstimateId
            };

            return View(model);
        }
    }
}
