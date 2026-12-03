using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RutaEuropa.Data;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // "Mi plan de viaje y documentos": checklist de requisitos según el perfil del estudiante.
    // Cada requisito se cumple SUBIENDO el documento que lo prueba (PDF, JPG o PNG).
    // Queda "En revisión" hasta que el asesor (Admin) lo aprueba o lo rechaza con un mensaje.
    [Authorize(Roles = "Student")] // pantallas del estudiante: el asesor y el Admin tienen las suyas
    public class ChecklistController : Controller
    {
        private readonly AppDbContext _context;
        private readonly DocumentStorage _storage;

        public ChecklistController(AppDbContext context, DocumentStorage storage)
        {
            _context = context;
            _storage = storage;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Checklist?tab=pre|post
        public async Task<IActionResult> Index(string tab = "pre")
        {
            var snapshot = await ChecklistSnapshot.LoadAsync(_context, CurrentUserId);
            ViewBag.Tab = tab == "post" ? "post" : "pre";
            return View(snapshot);
        }

        // POST: /Checklist/Upload  → sube (o reemplaza) el documento de un requisito.
        // RequestSizeLimit corta la petición si es mucho más grande que el máximo permitido.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
        public async Task<IActionResult> Upload(int requirementId, IFormFile? file, string tab = "pre")
        {
            int userId = CurrentUserId;
            string back = Url.Action(nameof(Index), new { tab }) + $"#req-{requirementId}";

            // Solo se puede subir para un requisito que le APLICA a este usuario.
            var snapshot = await ChecklistSnapshot.LoadAsync(_context, userId);
            var requirement = snapshot.Applicable.FirstOrDefault(r => r.RequirementId == requirementId);
            if (requirement == null)
                return NotFound();

            // Clave compuesta (UserId, RequirementId): como máximo un registro por usuario y requisito.
            var progress = await _context.UserRequirementProgress.FindAsync(userId, requirementId);
            if (progress?.Status == ReviewStatus.Approved)
            {
                TempData["Warning"] = $"\"{requirement.Title}\" ya fue aprobado por el asesor. Si necesitas cambiar el documento, escríbele desde Contacto.";
                return Redirect(back);
            }

            string? error = _storage.Validate(file);
            if (error != null)
            {
                TempData["Warning"] = $"No se pudo subir el documento de \"{requirement.Title}\": {error}";
                return Redirect(back);
            }

            if (progress == null)
            {
                progress = new UserRequirementProgress { UserId = userId, RequirementId = requirementId };
                _context.UserRequirementProgress.Add(progress);
            }

            // Si reemplaza un archivo anterior (en revisión o rechazado), se borra el viejo del disco.
            string? oldFile = progress.StoredFileName;
            var (storedName, contentType) = await _storage.SaveAsync(userId, file!);

            progress.StoredFileName = storedName;
            progress.ContentType = contentType;
            progress.OriginalFileName = DocumentStorage.CleanDisplayName(file!.FileName);
            progress.FileSizeBytes = file.Length;
            progress.UploadedAt = DateTime.Now;
            progress.Status = ReviewStatus.Submitted;   // queda "En revisión"
            progress.IsCompleted = false;               // todavía NO cuenta como cumplido
            progress.CompletedAt = null;
            progress.ReviewedAt = null;
            progress.ReviewerName = null;
            progress.ReviewNote = null;
            Auditor.Add(_context, User, Auditor.Documents,
                $"{(oldFile == null ? "Subió" : "Reemplazó")} el documento de \"{requirement.Title}\" ({progress.OriginalFileName})");
            Notifier.AddForAdvisors(_context, "Hay documentos nuevos esperando revisión.", "/Reviews", Notifier.KindWarning);

            await _context.SaveChangesAsync();
            await _storage.DeleteAsync(userId, oldFile);

            TempData["Success"] = $"Documento de \"{requirement.Title}\" enviado. Quedó en revisión: el asesor lo aprobará o te dirá qué corregir.";
            return Redirect(back);
        }

        // GET: /Checklist/ViewFile/5  → muestra el documento PROPIO de ese requisito (nunca el de otro usuario).
        public async Task<IActionResult> ViewFile(int id)
        {
            var progress = await _context.UserRequirementProgress.FindAsync(CurrentUserId, id);
            // El archivo puede estar en Supabase Storage (nube) o en el disco; DocumentStorage lo resuelve.
            byte[]? bytes = progress == null ? null : await _storage.ReadAsync(CurrentUserId, progress.StoredFileName);
            if (progress == null || bytes == null)
                return NotFound();

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return File(bytes, progress.ContentType ?? "application/octet-stream");
        }
    }
}
