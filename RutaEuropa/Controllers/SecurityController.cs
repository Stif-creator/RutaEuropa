using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // Seguridad de la cuenta: registrar la huella (llave de acceso / passkey) y la verificación de
    // 30 minutos que piden las funciones críticas del Admin y del Asesor.
    [Authorize]
    public class SecurityController : Controller
    {
        private readonly AppDbContext _context;
        private readonly WebAuthnService _webAuthn;
        private readonly PasswordHasher<User> _hasher = new();

        public SecurityController(AppDbContext context, WebAuthnService webAuthn)
        {
            _context = context;
            _webAuthn = webAuthn;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private string Origin => $"{Request.Scheme}://{Request.Host}";
        private string RpId => Request.Host.Host;   // "localhost" en desarrollo

        // ==================== Mis llaves ====================

        // GET: /Security  → mis dispositivos con huella registrada.
        public async Task<IActionResult> Index()
        {
            var credentials = await _context.UserCredentials.AsNoTracking()
                .Where(c => c.UserId == CurrentUserId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return View(credentials);
        }

        // POST: /Security/RegisterOptions  → el desafío y los datos que necesita el navegador para crear la llave.
        [HttpPost]
        [ValidateAntiForgeryToken]
        // mode = "device" → la huella / Windows Hello de ESTA computadora; "phone" → el navegador muestra un
        // código QR, lo escaneas con el celular y la llave se guarda en el celular (en tu cuenta de Google o de Apple).
        public async Task<IActionResult> RegisterOptions(string? mode)
        {
            bool phone = mode == "phone";
            var user = await _context.Users.AsNoTracking().FirstAsync(u => u.UserId == CurrentUserId);
            var existing = await _context.UserCredentials.AsNoTracking()
                .Where(c => c.UserId == CurrentUserId).Select(c => c.CredentialId).ToListAsync();

            return Json(new
            {
                challenge = _webAuthn.NewChallenge("register", CurrentUserId),
                rp = new { name = "Ruta Europa", id = RpId },
                user = new { id = Base64Url.Encode(Encoding.UTF8.GetBytes(user.UserId.ToString())), name = user.Email, displayName = user.FullName },
                pubKeyCredParams = new[] { new { type = "public-key", alg = WebAuthnService.Es256 }, new { type = "public-key", alg = WebAuthnService.Rs256 } },
                timeout = 180000,   // 3 minutos: escanear el QR con el celular toma más tiempo
                attestation = "none",
                // "required": el dispositivo DEBE verificar al usuario (huella, rostro o PIN), no basta con tocar.
                // "platform" = lector integrado de esta PC; "cross-platform" = otro dispositivo (celular por QR o llave USB).
                authenticatorSelection = new
                {
                    authenticatorAttachment = phone ? "cross-platform" : "platform",
                    residentKey = "preferred",
                    userVerification = "required"
                },
                // Sugerencia para el navegador: con "hybrid" muestra directamente el QR para el celular.
                hints = phone ? new[] { "hybrid" } : new[] { "client-device" },
                // No registrar dos veces la misma llave.
                excludeCredentials = existing.Select(id => new { type = "public-key", id = Base64Url.Encode(id) })
            });
        }

        // POST: /Security/RegisterComplete  → guarda la llave PÚBLICA si todo es válido.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterComplete([FromBody] RegistrationRequest request)
        {
            var result = _webAuthn.VerifyRegistration(request, CurrentUserId, Origin, RpId);
            if (!result.Ok)
            {
                await Auditor.LogAsync(_context, User, Auditor.Access, $"Registro de huella rechazado: {result.Error}");
                return Json(new { ok = false, message = result.Error });
            }
            if (await _context.UserCredentials.AnyAsync(c => c.CredentialId == result.CredentialId))
                return Json(new { ok = false, message = "Este dispositivo ya está registrado." });

            string name = string.IsNullOrWhiteSpace(request.DeviceName) ? "Mi dispositivo" : request.DeviceName.Trim();
            _context.UserCredentials.Add(new UserCredential
            {
                UserId = CurrentUserId,
                CredentialId = result.CredentialId!,
                PublicKey = result.PublicKey!,
                Algorithm = result.Algorithm,
                SignCount = result.SignCount,
                DeviceName = name.Length <= 100 ? name : name[..100],
                CreatedAt = DateTime.Now
            });
            Auditor.Add(_context, User, Auditor.Access, $"Registró una huella / llave de acceso ({name})");
            await _context.SaveChangesAsync();

            // Registrar la huella cuenta como verificación: empieza su ventana de 30 minutos.
            await StepUp.MarkVerifiedAsync(HttpContext, "biometric");
            return Json(new { ok = true, message = "¡Listo! Tu huella quedó registrada en este dispositivo." });
        }

        // POST: /Security/Delete/5  → quita una llave (solo las propias).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var credential = await _context.UserCredentials.FirstOrDefaultAsync(c => c.UserCredentialId == id && c.UserId == CurrentUserId);
            if (credential == null) return NotFound();

            _context.UserCredentials.Remove(credential);
            Auditor.Add(_context, User, Auditor.Access, $"Quitó la huella / llave de acceso \"{credential.DeviceName}\"");
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Se quitó el dispositivo \"{credential.DeviceName}\".";
            return RedirectToAction(nameof(Index));
        }

        // ==================== Verificación de 30 minutos ====================

        // GET: /Security/Verify?returnUrl=/Courses  → pide la huella (o la contraseña si aún no registró ninguna).
        public async Task<IActionResult> Verify(string? returnUrl)
        {
            ViewBag.ReturnUrl = SafeReturnUrl(returnUrl);
            ViewBag.HasCredentials = await _context.UserCredentials.AnyAsync(c => c.UserId == CurrentUserId);
            StepUp.IsFresh(User, out var remaining);
            ViewBag.Remaining = remaining;
            return View();
        }

        // POST: /Security/VerifyOptions  → desafío solo con las llaves de ESTE usuario.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOptions()
        {
            var ids = await _context.UserCredentials.AsNoTracking()
                .Where(c => c.UserId == CurrentUserId).Select(c => c.CredentialId).ToListAsync();
            return Json(new
            {
                challenge = _webAuthn.NewChallenge("verify", CurrentUserId),
                rpId = RpId,
                timeout = 180000,   // 3 minutos: escanear el QR con el celular toma más tiempo
                userVerification = "required",
                allowCredentials = ids.Select(id => new { type = "public-key", id = Base64Url.Encode(id) })
            });
        }

        // POST: /Security/VerifyComplete?returnUrl=...  → si la firma es válida, empieza la ventana de 30 minutos.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyComplete([FromBody] AssertionRequest request, string? returnUrl)
        {
            byte[] credentialId;
            try { credentialId = Base64Url.Decode(request.Id); }
            catch (FormatException) { return Json(new { ok = false, message = "Datos del dispositivo no válidos." }); }

            var credential = await _context.UserCredentials
                .FirstOrDefaultAsync(c => c.CredentialId == credentialId && c.UserId == CurrentUserId);
            if (credential == null)
                return Json(new { ok = false, message = "Ese dispositivo no está registrado en tu cuenta." });

            var result = _webAuthn.VerifyAssertion(request, credential, "verify", CurrentUserId, Origin, RpId);
            if (!result.Ok)
            {
                await Auditor.LogAsync(_context, User, Auditor.Access, $"Verificación biométrica fallida: {result.Error}");
                return Json(new { ok = false, message = result.Error });
            }

            credential.SignCount = result.NewSignCount;
            credential.LastUsedAt = DateTime.Now;
            Auditor.Add(_context, User, Auditor.Access, $"Verificó su identidad con huella ({credential.DeviceName}): 30 minutos para cambios");
            await _context.SaveChangesAsync();

            await StepUp.MarkVerifiedAsync(HttpContext, "biometric");
            return Json(new { ok = true, redirect = SafeReturnUrl(returnUrl) });
        }

        // POST: /Security/VerifyPassword  → respaldo SOLO si el usuario todavía no registró ninguna huella.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyPassword(string? password, string? returnUrl)
        {
            if (await _context.UserCredentials.AnyAsync(c => c.UserId == CurrentUserId))
            {
                TempData["Warning"] = "Tu cuenta tiene una huella registrada: debes verificar con ella.";
                return RedirectToAction(nameof(Verify), new { returnUrl });
            }

            var user = await _context.Users.FirstAsync(u => u.UserId == CurrentUserId);
            bool ok = !string.IsNullOrEmpty(password)
                && _hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
            if (!ok)
            {
                await Auditor.LogAsync(_context, User, Auditor.Access, "Verificación con contraseña fallida");
                TempData["Warning"] = "La contraseña no es correcta.";
                return RedirectToAction(nameof(Verify), new { returnUrl });
            }

            await Auditor.LogAsync(_context, User, Auditor.Access, "Verificó su identidad con contraseña (sin huella registrada): 30 minutos para cambios");
            await StepUp.MarkVerifiedAsync(HttpContext, "password");
            TempData["Success"] = "Identidad confirmada por 30 minutos. Te recomendamos registrar tu huella en Seguridad.";
            return LocalRedirect(SafeReturnUrl(returnUrl));
        }

        // Solo direcciones locales (evita redirigir a otro sitio).
        private string SafeReturnUrl(string? returnUrl) =>
            !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
    }
}
