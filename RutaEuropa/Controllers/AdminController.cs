using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // Panel administrativo: resumen, tipo de cambio y usuarios.
    // Solo el rol Admin. Un Student que entra aquí es enviado a /Access/Denied.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        public const string EurToBobKey = "EurToBobRate";

        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Admin  → contadores del catálogo.
        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                CoursesActive = await _context.Courses.CountAsync(c => c.IsActive),
                CoursesTotal = await _context.Courses.CountAsync(),
                ServicesActive = await _context.AgencyServices.CountAsync(s => s.IsActive),
                ServicesTotal = await _context.AgencyServices.CountAsync(),
                CostItemsActive = await _context.CostItems.CountAsync(c => c.IsActive),
                CostItemsTotal = await _context.CostItems.CountAsync(),
                RequirementsActive = await _context.Requirements.CountAsync(r => r.IsActive),
                RequirementsTotal = await _context.Requirements.CountAsync(),
                OfficialSources = await _context.OfficialSources.CountAsync(),
                Students = await _context.Users.CountAsync(u => u.Rol!.RolName == "Student"),
                NewAdvisorRequests = await _context.AdvisorRequests.CountAsync(a => a.Status == AdvisorRequestStatus.New),
                DocumentsToReview = await _context.UserRequirementProgress.CountAsync(p => p.Status == ReviewStatus.Submitted),
                UnreadChatMessages = await _context.AdvisorMessages.CountAsync(m => !m.IsFromAdvisor && m.ReadAt == null),
                UnverifiedItems =
                    await _context.Courses.CountAsync(c => c.IsActive && c.LastVerifiedDate == null) +
                    await _context.CostItems.CountAsync(c => c.IsActive && c.LastVerifiedDate == null) +
                    await _context.Requirements.CountAsync(r => r.IsActive && r.LastVerifiedDate == null),
                EurToBobRate = await GetRateAsync()
            };

            return View(model);
        }

        // GET: /Admin/Settings  → tipo de cambio EUR → BOB.
        public async Task<IActionResult> Settings()
        {
            var setting = await _context.AppSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == EurToBobKey);
            var minWeeks = await _context.AppSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == WorkPermissionRule.Key);
            return View(new SettingsViewModel
            {
                EurToBobRate = await GetRateAsync(),
                UpdatedAt = setting?.UpdatedAt,
                MinWeeksForWorkPermission = await WorkPermissionRule.GetMinWeeksAsync(_context),
                MinWeeksUpdatedAt = minWeeks?.UpdatedAt
            });
        }

        // POST: /Admin/Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(SettingsViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var setting = await _context.AppSettings.FirstOrDefaultAsync(s => s.Key == EurToBobKey);
            if (setting == null)
            {
                setting = new AppSetting { Key = EurToBobKey };
                _context.AppSettings.Add(setting);
            }

            // Se guarda como texto con punto decimal (InvariantCulture), igual en cualquier PC.
            setting.Value = model.EurToBobRate!.Value.ToString(CultureInfo.InvariantCulture);
            setting.UpdatedAt = DateTime.Now;

            // Semanas mínimas para poder trabajar (se usa en el perfil y la calculadora).
            var minWeeks = await _context.AppSettings.FirstOrDefaultAsync(s => s.Key == WorkPermissionRule.Key);
            if (minWeeks == null)
            {
                minWeeks = new AppSetting { Key = WorkPermissionRule.Key };
                _context.AppSettings.Add(minWeeks);
            }
            string newWeeks = model.MinWeeksForWorkPermission!.Value.ToString(CultureInfo.InvariantCulture);
            if (minWeeks.Value != newWeeks)
            {
                minWeeks.Value = newWeeks;
                minWeeks.UpdatedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Configuración guardada. La calculadora y el perfil ya usan los nuevos valores.";
            return RedirectToAction(nameof(Settings));
        }

        // GET: /Admin/Users  → lista de usuarios (solo lectura).
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.Rol!.RolName).ThenBy(u => u.FullName)
                .Select(u => new UserListItemViewModel
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    RolName = u.Rol!.RolName,
                    CreatedAt = u.CreatedAt,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            ViewBag.CurrentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return View(users);
        }

        // POST: /Admin/ToggleUserActive/5  → activa o desactiva una cuenta (no se borra).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserActive(int id)
        {
            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (id == currentUserId)
            {
                TempData["Warning"] = "No puedes desactivar tu propia cuenta.";
                return RedirectToAction(nameof(Users));
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = user.IsActive
                ? $"La cuenta de {user.FullName} fue reactivada."
                : $"La cuenta de {user.FullName} fue desactivada: ya no podrá iniciar sesión.";
            return RedirectToAction(nameof(Users));
        }

        private async Task<decimal?> GetRateAsync()
        {
            var setting = await _context.AppSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == EurToBobKey);
            if (setting != null
                && decimal.TryParse(setting.Value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal rate)
                && rate > 0)
            {
                return rate;
            }
            return null;
        }
    }
}
