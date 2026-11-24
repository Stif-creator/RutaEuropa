using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models.ViewModels;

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
            // El id SIEMPRE se toma del claim de la cookie, nunca de la URL ni del formulario.
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var lastBudget = await _context.BudgetEstimates
                .AsNoTracking()
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .FirstOrDefaultAsync();

            var model = new DashboardViewModel
            {
                FullName = User.Identity!.Name ?? string.Empty,
                ProfilePercent = 0,   // placeholder: se calcula en el Sprint 3
                ChecklistPercent = 0, // placeholder: se calcula en el Sprint 5
                LastBudgetPaymentsEur = lastBudget?.TotalPaymentsEur,
                LastBudgetFundsEur = lastBudget?.TotalFundsEur,
                LastBudgetDate = lastBudget?.CreatedAt
            };

            return View(model);
        }
    }
}
