using System.Security.Claims;
using System.Text;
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
        private readonly WebAuthnService _webAuthn;
        private readonly PasswordHasher<User> _hasher = new();

        public AccessController(AppDbContext context, WebAuthnService webAuthn)
        {
            _context = context;
            _webAuthn = webAuthn;
        }

        // ---------------- LOGIN ----------------

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToHomeByRole();

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Access/LoginEmail  → PASO 1 (como Teams): el usuario solo escribe su correo.
        // Si esa cuenta tiene huella registrada, el paso 2 ofrece "Usar mi huella" y, debajo, "Usar mi contraseña".
        // Si no tiene huella (o el correo no existe), el paso 2 pide la contraseña: un correo inexistente se ve
        // igual que una cuenta sin huella, así no se revela quién está registrado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginEmail(string? email, string? returnUrl)
        {
            var model = new LoginViewModel { Email = email?.Trim() ?? "", ReturnUrl = returnUrl };
            if (string.IsNullOrWhiteSpace(model.Email) || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Escribe un correo válido.");
                return View("Login", model);
            }

            string normalized = model.Email.ToLowerInvariant();
            model.HasPasskey = await _context.UserCredentials
                .AnyAsync(c => c.User!.Email == normalized && c.User.IsActive);
            model.Step = "method";
            ModelState.Clear();
            return View("Login", model);
        }

        // POST: /Access/Login  → PASO 2 con contraseña.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            model.Step = "method";   // si hay error, se vuelve a mostrar el paso 2 con el correo ya escrito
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
                model.HasPasskey = user != null && user.IsActive && await _context.UserCredentials.AnyAsync(c => c.UserId == user.UserId);
                return View(model);
            }

            await SignInAsync(user!);
            await Auditor.LogAsync(_context, user!.UserId, user.FullName, user.Rol!.RolName, Auditor.Access, "Inició sesión");

            // Como Teams: si entró con contraseña y aún no tiene huella, se le invita a activarla (puede decir "ahora no").
            if (!await _context.UserCredentials.AnyAsync(c => c.UserId == user.UserId))
                TempData["OfferPasskey"] = "1";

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
        // ---------------- LOGIN CON HUELLA (WebAuthn / passkey) ----------------

        public class BiometricOptionsRequest { public string? Email { get; set; } }

        // POST: /Access/BiometricOptions  → desafío para que el navegador pida la huella.
        // Si el usuario escribió su correo, se ofrecen sus llaves; si no, el dispositivo muestra las que tenga
        // guardadas para este sitio. La respuesta es igual exista o no el correo (no revela quién está registrado).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BiometricOptions([FromBody] BiometricOptionsRequest? body)
        {
            var ids = new List<byte[]>();
            string email = body?.Email?.Trim().ToLowerInvariant() ?? "";
            if (email.Length > 0)
            {
                ids = await _context.UserCredentials.AsNoTracking()
                    .Where(c => c.User!.Email == email && c.User.IsActive)
                    .Select(c => c.CredentialId).ToListAsync();
            }

            return Json(new
            {
                challenge = _webAuthn.NewChallenge("login", null),
                rpId = Request.Host.Host,
                timeout = 180000,   // 3 minutos: escanear el QR con el celular toma más tiempo
                userVerification = "required",
                allowCredentials = ids.Select(id => new { type = "public-key", id = Base64Url.Encode(id) })
            });
        }

        // POST: /Access/BiometricLogin  → comprueba la firma del dispositivo y crea la sesión.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BiometricLogin([FromBody] AssertionRequest request)
        {
            const string generic = "No se pudo iniciar sesión con la huella. Usa tu contraseña o registra tu dispositivo en Seguridad.";
            byte[] credentialId;
            try { credentialId = Base64Url.Decode(request.Id); }
            catch (FormatException) { return Json(new { ok = false, message = generic }); }

            var credential = await _context.UserCredentials
                .Include(c => c.User).ThenInclude(u => u!.Rol)
                .FirstOrDefaultAsync(c => c.CredentialId == credentialId);

            // Si el dispositivo dice a quién pertenece la llave (userHandle), debe coincidir.
            bool handleOk = credential != null && (string.IsNullOrEmpty(request.UserHandle)
                || Encoding.UTF8.GetString(Base64Url.Decode(request.UserHandle)) == credential.UserId.ToString());

            if (credential == null || !handleOk || !credential.User!.IsActive)
            {
                await Auditor.LogAsync(_context, credential?.UserId, credential?.User?.Email ?? "(desconocido)", credential?.User?.Rol?.RolName ?? "—",
                    Auditor.Access, "Inicio de sesión con huella fallido (llave desconocida o cuenta desactivada)");
                return Json(new { ok = false, message = generic });
            }

            var result = _webAuthn.VerifyAssertion(request, credential, "login", null, $"{Request.Scheme}://{Request.Host}", Request.Host.Host);
            if (!result.Ok)
            {
                await Auditor.LogAsync(_context, credential.UserId, credential.User.FullName, credential.User.Rol!.RolName,
                    Auditor.Access, $"Inicio de sesión con huella fallido: {result.Error}");
                return Json(new { ok = false, message = generic });
            }

            credential.SignCount = result.NewSignCount;
            credential.LastUsedAt = DateTime.Now;
            Auditor.Add(_context, credential.UserId, credential.User.FullName, credential.User.Rol!.RolName,
                Auditor.Access, $"Inició sesión con huella ({credential.DeviceName})");
            await _context.SaveChangesAsync();

            // Entrar con huella cuenta también como verificación: empieza la ventana de 30 minutos.
            await SignInAsync(credential.User, biometric: true);

            string home = credential.User.Rol.RolName switch
            {
                DbSeeder.RoleAdmin => Url.Action("Index", "Admin")!,
                DbSeeder.RoleAdvisor => Url.Action("Index", "Advisor")!,
                _ => Url.Action("Index", "Dashboard")!
            };
            return Json(new { ok = true, redirect = home });
        }

        private async Task SignInAsync(User user, bool biometric = false)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()), // id real del usuario
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Rol!.RolName)                 // "Admin", "Advisor" o "Student"
            };
            if (biometric)
            {
                claims.Add(new Claim(StepUp.ClaimType, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()));
                claims.Add(new Claim(StepUp.MethodClaimType, "biometric"));
            }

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
