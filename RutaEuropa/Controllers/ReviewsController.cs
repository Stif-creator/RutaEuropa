using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Filters;
using RutaEuropa.Models.Enums;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // Revisión de documentos: el asesor (rol Advisor) ve lo que subieron los estudiantes
    // y lo APRUEBA (cuenta como requisito cumplido) o lo RECHAZA con un mensaje.
    [Authorize(Roles = "Advisor")]
    [RequireRecentVerification] // cambios críticos: huella en los últimos 30 minutos
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly DocumentStorage _storage;

        public ReviewsController(AppDbContext context, DocumentStorage storage)
        {
            _context = context;
            _storage = storage;
        }

        // GET: /Reviews?status=pending|rejected|approved|all
        public async Task<IActionResult> Index(string status = "pending")
        {
            var query = _context.UserRequirementProgress
                .AsNoTracking()
                .Include(p => p.User)
                .Include(p => p.Requirement)
                .Where(p => p.StoredFileName != null);

            query = status switch
            {
                "rejected" => query.Where(p => p.Status == ReviewStatus.Rejected),
                "approved" => query.Where(p => p.Status == ReviewStatus.Approved),
                "all" => query,
                _ => query.Where(p => p.Status == ReviewStatus.Submitted)
            };

            // Los más antiguos primero: así se atiende por orden de llegada.
            var items = await query.OrderBy(p => p.UploadedAt).ToListAsync();

            ViewBag.Status = status is "rejected" or "approved" or "all" ? status : "pending";
            ViewBag.PendingCount = await _context.UserRequirementProgress.CountAsync(p => p.Status == ReviewStatus.Submitted);
            return View(items);
        }

        // GET: /Reviews/ViewFile?userId=3&requirementId=1  → abre el documento para revisarlo.
        public async Task<IActionResult> ViewFile(int userId, int requirementId)
        {
            var progress = await _context.UserRequirementProgress.FindAsync(userId, requirementId);
            // El archivo puede estar en Supabase Storage (nube) o en el disco; DocumentStorage lo resuelve.
            byte[]? bytes = progress == null ? null : await _storage.ReadAsync(userId, progress.StoredFileName);
            if (progress == null || bytes == null)
                return NotFound();

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return File(bytes, progress.ContentType ?? "application/octet-stream");
        }

        // POST: /Reviews/Approve  → el requisito pasa a CUMPLIDO.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int userId, int requirementId, string? note)
        {
            var progress = await _context.UserRequirementProgress
                .Include(p => p.Requirement)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.RequirementId == requirementId);
            if (progress == null || progress.Status != ReviewStatus.Submitted)
            {
                TempData["Warning"] = "Ese documento ya no está pendiente de revisión.";
                return RedirectToAction(nameof(Index));
            }

            progress.Status = ReviewStatus.Approved;
            progress.IsCompleted = true;
            progress.CompletedAt = DateTime.Now;
            progress.ReviewedAt = DateTime.Now;
            progress.ReviewerName = User.Identity!.Name;
            progress.ReviewNote = string.IsNullOrWhiteSpace(note) ? null : Trim(note);
            Auditor.Add(_context, User, Auditor.Documents, $"Aprobó el documento de \"{progress.Requirement!.Title}\" del estudiante #{userId}");
            Notifier.Add(_context, userId, $"✔ El asesor aprobó tu documento de \"{progress.Requirement!.Title}\".",
                $"/Checklist#req-{requirementId}", Notifier.KindApproved);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Documento aprobado: \"{progress.Requirement!.Title}\".";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Reviews/Reject  → el estudiante ve el mensaje y puede volver a subir el archivo.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int userId, int requirementId, string? note)
        {
            if (string.IsNullOrWhiteSpace(note) || note.Trim().Length < 5)
            {
                TempData["Warning"] = "Para rechazar un documento escribe un mensaje (mínimo 5 caracteres) que explique qué debe corregir el estudiante.";
                return RedirectToAction(nameof(Index));
            }

            var progress = await _context.UserRequirementProgress
                .Include(p => p.Requirement)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.RequirementId == requirementId);
            if (progress == null || progress.Status != ReviewStatus.Submitted)
            {
                TempData["Warning"] = "Ese documento ya no está pendiente de revisión.";
                return RedirectToAction(nameof(Index));
            }

            progress.Status = ReviewStatus.Rejected;
            progress.IsCompleted = false;
            progress.CompletedAt = null;
            progress.ReviewedAt = DateTime.Now;
            progress.ReviewerName = User.Identity!.Name;
            progress.ReviewNote = Trim(note);
            Auditor.Add(_context, User, Auditor.Documents, $"Rechazó el documento de \"{progress.Requirement!.Title}\" del estudiante #{userId}: {progress.ReviewNote}");
            Notifier.Add(_context, userId, $"El asesor rechazó tu documento de \"{progress.Requirement!.Title}\": {progress.ReviewNote}",
                $"/Checklist#req-{requirementId}", Notifier.KindRejected);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Documento rechazado: \"{progress.Requirement!.Title}\". El estudiante verá tu mensaje.";
            return RedirectToAction(nameof(Index));
        }

        private static string Trim(string text)
        {
            text = text.Trim();
            return text.Length <= 500 ? text : text[..500];
        }
    }
}
