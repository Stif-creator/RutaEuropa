using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Services;
using RutaEuropa.Models;
using RutaEuropa.Models.ViewModels;

namespace RutaEuropa.Controllers
{
    // Registro, inicio y cierre de sesión. Mejora del AccessController de clase:
    // contraseñas con hash, antiforgery en los POST y claims con el UserId real.
    public class AccessController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _hasher = new();

        public AccessController(AppDbContext context)
        {
            _context = context;
        }

        // ---------------- LOGIN ----------------

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToHomeByRole();

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == email);

            // Se verifica el hash. Si el usuario no existe, está inactivo o la contraseña
            // no coincide, el mensaje es el MISMO: así no se revela qué correos están registrados.
            bool valid = user != null
                && user.IsActive
                && _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) != PasswordVerificationResult.Failed;

            if (!valid)
            {
                // Se registra el intento fallido (sin la contraseña) para detectar intentos sospechosos.
                await Auditor.LogAsync(_context, user?.UserId, email, user?.Rol?.RolName ?? "—", Auditor.Access,
                    user != null && !user.IsActive ? "Intento de inicio de sesión de una cuenta desactivada" : "Inicio de sesión fallido (credenciales inválidas)");
                ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
                return View(model);
            }

            await SignInAsync(user!);
            await Auditor.LogAsync(_context, user!.UserId, user.FullName, user.Rol!.RolName, Auditor.Access, "Inició sesión");

            // Solo se vuelve a direcciones locales (evita redirigir a sitios externos).
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToHomeByRole(user!.Rol!.RolName);
        }

        // ---------------- REGISTRO ----------------

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToHomeByRole();

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim().ToLowerInvariant();

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError(nameof(model.Email), "Ya existe una cuenta con este correo.");
                return View(model);
            }

            var studentRol = await _context.Rols.FirstAsync(r => r.RolName == DbSeeder.RoleStudent);

            // Se crean SOLO los campos que decidimos (nada viene "de más" del formulario).
            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = email,
                RolId = studentRol.RolId,           // el registro público siempre crea Student
                CreatedAt = DateTime.Now,
                IsActive = true,
                // Perfil 1–1 con la fecha de nacimiento (ya validada: mayor de 18). El resto se completa en "Mi perfil".
                StudentProfile = new StudentProfile { BirthDate = model.BirthDate }
            };
            user.PasswordHash = _hasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await Auditor.LogAsync(_context, user.UserId, user.FullName, DbSeeder.RoleStudent, Auditor.Access, "Se registró como estudiante");

            TempData["Success"] = "¡Cuenta creada! Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        // ---------------- LOGOUT ----------------

        // Es POST (no un simple enlace) para que otro sitio no pueda cerrar tu sesión con un link.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await Auditor.LogAsync(_context, User, Auditor.Access, "Cerró sesión");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // ---------------- ACCESO DENEGADO ----------------

        [HttpGet]
        public IActionResult Denied()
        {
            return View();
        }

        // ---------------- Ayudantes ----------------

        // Crea la cookie de sesión con los "claims" (datos que el sistema recuerda del usuario).
        private async Task SignInAsync(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()), // id real del usuario
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Rol!.RolName)                 // "Admin", "Advisor" o "Student"
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
        }

        // Cada rol a su pantalla de inicio: Admin → panel general; Advisor → panel del asesor; Student → dashboard.
        private IActionResult RedirectToHomeByRole(string? role = null)
        {
            role ??= User.IsInRole(DbSeeder.RoleAdmin) ? DbSeeder.RoleAdmin
                   : User.IsInRole(DbSeeder.RoleAdvisor) ? DbSeeder.RoleAdvisor
                   : DbSeeder.RoleStudent;

            return role switch
            {
                DbSeeder.RoleAdmin => RedirectToAction("Index", "Admin"),
                DbSeeder.RoleAdvisor => RedirectToAction("Index", "Advisor"),
                _ => RedirectToAction("Index", "Dashboard")
            };
        }
    }
}
