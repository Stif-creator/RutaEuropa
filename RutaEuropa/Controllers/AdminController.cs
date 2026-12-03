using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Filters;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // Panel del ADMINISTRADOR: visión general de todo el sistema, auditoría, usuarios/asesores
    // y configuración. El Admin NO atiende estudiantes (eso es del rol Advisor): solo supervisa.
    // Solo el rol Admin. Cualquier otro rol que entre aquí es enviado a /Access/Denied.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        public const string EurToBobKey = "EurToBobRate";
        private const int AuditPageSize = 50;

        private readonly AppDbContext _context;
        private readonly ExchangeRateService _fx;
        private readonly PasswordHasher<User> _hasher = new();

        public AdminController(AppDbContext context, ExchangeRateService fx)
        {
            _context = context;
            _fx = fx;
        }

        // GET: /Admin  → panel general: usuarios, documentos, chat, solicitudes, catálogo y actividad reciente.
        public async Task<IActionResult> Index()
        {
            DateTime since = DateTime.Now.AddDays(-7);
            var model = new AdminDashboardViewModel
            {
                // Personas
                StudentsActive = await _context.Users.CountAsync(u => u.IsActive && u.Rol!.RolName == DbSeeder.RoleStudent),
                Advisors = await _context.Users.CountAsync(u => u.IsActive && u.Rol!.RolName == DbSeeder.RoleAdvisor),
                NewStudents7d = await _context.Users.CountAsync(u => u.Rol!.RolName == DbSeeder.RoleStudent && u.CreatedAt >= since),
                Logins7d = await _context.AuditLogs.CountAsync(a => a.Category == Auditor.Access && a.Action.StartsWith("Inició sesión") && a.CreatedAt >= since),
                FailedLogins7d = await _context.AuditLogs.CountAsync(a => a.Category == Auditor.Access && a.Action.StartsWith("Inicio de sesión fallido") && a.CreatedAt >= since),

                // Trabajo de los asesores (solo números: el Admin no lee documentos ni mensajes)
                DocumentsApproved = await _context.UserRequirementProgress.CountAsync(p => p.Status == ReviewStatus.Approved),
                DocumentsRejected = await _context.UserRequirementProgress.CountAsync(p => p.Status == ReviewStatus.Rejected),
                Conversations = await _context.AdvisorMessages.Select(m => m.StudentUserId).Distinct().CountAsync(),
                Messages7d = await _context.AdvisorMessages.CountAsync(m => m.SentAt >= since),
                RequestsAttended = await _context.AdvisorRequests.CountAsync(a => a.Status == AdvisorRequestStatus.Attended),
                BudgetsSaved = await _context.BudgetEstimates.CountAsync(),

                // Últimos movimientos registrados en la auditoría
                RecentActivity = await _context.AuditLogs.AsNoTracking()
                    .OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.AuditLogId)
                    .Take(10).ToListAsync(),

                CoursesActive = await _context.Courses.CountAsync(c => c.IsActive),
                CoursesTotal = await _context.Courses.CountAsync(),
                ServicesActive = await _context.AgencyServices.CountAsync(s => s.IsActive),
                ServicesTotal = await _context.AgencyServices.CountAsync(),
                CostItemsActive = await _context.CostItems.CountAsync(c => c.IsActive),
                CostItemsTotal = await _context.CostItems.CountAsync(),
                RequirementsActive = await _context.Requirements.CountAsync(r => r.IsActive),
                RequirementsTotal = await _context.Requirements.CountAsync(),
                OfficialSources = await _context.OfficialSources.CountAsync(),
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

        // GET: /Admin/Settings  → tipo de cambio (automático en tiempo real o manual) y semanas mínimas.
        [RequireRecentVerification]
        public async Task<IActionResult> Settings()
        {
            var minWeeks = await _context.AppSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == WorkPermissionRule.Key);
            var manual = await ExchangeRateService.GetManualAsync(_context);
            return View(await FillLiveAsync(new SettingsViewModel
            {
                ExchangeRateMode = await ExchangeRateService.GetModeAsync(_context),
                EurToBobRate = manual?.EurToBob,
                UpdatedAt = manual?.UpdatedAt,
                MinWeeksForWorkPermission = await WorkPermissionRule.GetMinWeeksAsync(_context),
                MinWeeksUpdatedAt = minWeeks?.UpdatedAt
            }));
        }

        // POST: /Admin/Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireRecentVerification]
        public async Task<IActionResult> Settings(SettingsViewModel model)
        {
            string mode = model.ExchangeRateMode == ExchangeRateService.ModeManual ? ExchangeRateService.ModeManual : ExchangeRateService.ModeAuto;
            if (mode == ExchangeRateService.ModeManual && model.EurToBobRate == null)
                ModelState.AddModelError(nameof(model.EurToBobRate), "En modo manual indica el tipo de cambio.");
            if (!ModelState.IsValid) return View(await FillLiveAsync(model));

            await SaveSettingAsync(ExchangeRateService.ModeKey, mode);
            // El valor manual se guarda aunque el modo sea automático: es el respaldo si internet falla.
            if (model.EurToBobRate.HasValue)
                await SaveSettingAsync(EurToBobKey, model.EurToBobRate.Value.ToString(CultureInfo.InvariantCulture));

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

            Auditor.Add(_context, User, Auditor.Settings,
                $"Cambió la configuración: tipo de cambio {(mode == ExchangeRateService.ModeAuto ? "automático (tiempo real)" : "manual")}" +
                (model.EurToBobRate.HasValue ? $" · valor manual 1 EUR = Bs. {model.EurToBobRate:0.00}" : "") +
                $" · semanas mínimas para trabajar = {model.MinWeeksForWorkPermission}");
            await _context.SaveChangesAsync();

            TempData["Success"] = "Configuración guardada. La calculadora y el perfil ya usan los nuevos valores.";
            return RedirectToAction(nameof(Settings));
        }

        // GET: /Admin/Users  → lista de usuarios (solo lectura).
        [RequireRecentVerification]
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
        [RequireRecentVerification]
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
            Auditor.Add(_context, User, Auditor.Users, $"{(user.IsActive ? "Reactivó" : "Desactivó")} la cuenta de {user.FullName} ({user.Email})");
            await _context.SaveChangesAsync();

            TempData["Success"] = user.IsActive
                ? $"La cuenta de {user.FullName} fue reactivada."
                : $"La cuenta de {user.FullName} fue desactivada: ya no podrá iniciar sesión.";
            return RedirectToAction(nameof(Users));
        }

        // ==================== Asesores ====================

        // GET: /Admin/CreateAdvisor  → el Admin crea las cuentas de los asesores (el registro público solo crea estudiantes).
        [RequireRecentVerification]
        public IActionResult CreateAdvisor()
        {
            return View(new CreateAdvisorViewModel());
        }

        // POST: /Admin/CreateAdvisor
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireRecentVerification]
        public async Task<IActionResult> CreateAdvisor(CreateAdvisorViewModel model)
        {
            string email = model.Email.Trim().ToLowerInvariant();
            if (ModelState.IsValid && await _context.Users.AnyAsync(u => u.Email == email))
                ModelState.AddModelError(nameof(model.Email), "Ya existe una cuenta con este correo.");

            if (!ModelState.IsValid)
                return View(model);

            var advisorRol = await _context.Rols.FirstAsync(r => r.RolName == DbSeeder.RoleAdvisor);
            var advisor = new User
            {
                FullName = model.FullName.Trim(),
                Email = email,
                RolId = advisorRol.RolId,   // el rol lo pone el servidor, nunca el formulario
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            advisor.PasswordHash = _hasher.HashPassword(advisor, model.Password);
            _context.Users.Add(advisor);
            Auditor.Add(_context, User, Auditor.Users, $"Creó la cuenta de asesor de {advisor.FullName} ({advisor.Email})");
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Cuenta de asesor creada para {advisor.FullName}. Ya puede iniciar sesión con {advisor.Email}.";
            return RedirectToAction(nameof(Users));
        }

        // ==================== Auditoría ====================

        // GET: /Admin/Audit?category=Chat&role=Advisor&q=pasaporte&days=7&page=1
        public async Task<IActionResult> Audit(string? category, string? role, string? q, int days = 7, int page = 1)
        {
            var query = FilterAudit(category, role, q, days);
            int total = await query.CountAsync();
            page = Math.Max(1, page);

            var model = new AuditPageViewModel
            {
                Category = category,
                Role = role,
                Search = q,
                Days = days,
                Page = page,
                TotalItems = total,
                TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)AuditPageSize)),
                Items = await query
                    .OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.AuditLogId)
                    .Skip((page - 1) * AuditPageSize)
                    .Take(AuditPageSize)
                    .ToListAsync(),
                // Resumen por área (LINQ group by, como los reportes de la guía de clase)
                ByCategory = await query
                    .GroupBy(a => a.Category)
                    .Select(g => new AuditCategoryCount { Category = g.Key, Count = g.Count() })
                    .OrderByDescending(c => c.Count)
                    .ToListAsync()
            };
            return View(model);
        }

        // GET: /Admin/AuditCsv?...  → descarga los mismos registros filtrados en CSV (se abre con Excel).
        [RequireRecentVerification]
        public async Task<IActionResult> AuditCsv(string? category, string? role, string? q, int days = 7)
        {
            var items = await FilterAudit(category, role, q, days)
                .OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.AuditLogId)
                .Take(5000)
                .ToListAsync();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Fecha;Usuario;Rol;Área;Acción");
            foreach (var a in items)
                sb.AppendLine($"{a.CreatedAt:dd/MM/yyyy HH:mm:ss};{Csv(a.UserName)};{Csv(a.Role)};{Csv(a.Category)};{Csv(a.Action)}");

            // BOM UTF-8 al inicio para que Excel muestre bien las tildes.
            byte[] bytes = System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            await Auditor.LogAsync(_context, User, Auditor.Users, $"Exportó la auditoría a CSV ({items.Count} registros)");
            return File(bytes, "text/csv", $"auditoria_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        private IQueryable<AuditLog> FilterAudit(string? category, string? role, string? q, int days)
        {
            var query = _context.AuditLogs.AsNoTracking().AsQueryable();
            if (days > 0) query = query.Where(a => a.CreatedAt >= DateTime.Now.AddDays(-days));
            if (!string.IsNullOrWhiteSpace(category)) query = query.Where(a => a.Category == category);
            if (!string.IsNullOrWhiteSpace(role)) query = query.Where(a => a.Role == role);
            // ILike = búsqueda SIN distinguir mayúsculas en PostgreSQL ("fallido" encuentra "Fallido").
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(a => EF.Functions.ILike(a.Action, $"%{q}%") || EF.Functions.ILike(a.UserName, $"%{q}%"));
            return query;
        }

        // Evita que un ";" o un salto de línea rompan las columnas del CSV.
        private static string Csv(string text) => "\"" + text.Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ") + "\"";

        // Cotización en vivo para mostrarla en la página de Configuración (aunque el modo sea manual).
        private async Task<SettingsViewModel> FillLiveAsync(SettingsViewModel model)
        {
            model.Live = await _fx.GetLiveAsync();
            return model;
        }

        // Crea o actualiza un AppSetting (se guarda con el próximo SaveChangesAsync).
        private async Task SaveSettingAsync(string key, string value)
        {
            var setting = await _context.AppSettings.FirstOrDefaultAsync(s => s.Key == key);
            if (setting == null)
            {
                setting = new AppSetting { Key = key };
                _context.AppSettings.Add(setting);
            }
            if (setting.Value != value)
            {
                setting.Value = value;
                setting.UpdatedAt = DateTime.Now;
            }
        }

        // Tipo de cambio que usa el sistema ahora (tiempo real o manual, con respaldo).
        private async Task<decimal?> GetRateAsync() => (await _fx.GetAsync(_context))?.EurToBob;
    }
}
