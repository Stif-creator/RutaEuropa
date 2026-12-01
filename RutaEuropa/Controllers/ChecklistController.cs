using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // "Mi plan de viaje": checklist de requisitos según el perfil del estudiante.
    [Authorize]
    public class ChecklistController : Controller
    {
        private readonly AppDbContext _context;

        public ChecklistController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Checklist?tab=pre|post
        public async Task<IActionResult> Index(string tab = "pre")
        {
            var snapshot = await ChecklistSnapshot.LoadAsync(_context, CurrentUserId);
            ViewBag.Tab = tab == "post" ? "post" : "pre";
            return View(snapshot);
        }

        // POST: /Checklist/Toggle  → marca o desmarca un requisito como completado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int requirementId, bool completed, string tab = "pre")
        {
            int userId = CurrentUserId;

            // Solo se puede marcar un requisito que le APLICA a este usuario (activo y según su perfil).
            var snapshot = await ChecklistSnapshot.LoadAsync(_context, userId);
            if (!snapshot.Applicable.Any(r => r.RequirementId == requirementId))
                return NotFound();

            // Clave compuesta (UserId, RequirementId): como máximo un registro por usuario y requisito.
            var progress = await _context.UserRequirementProgress.FindAsync(userId, requirementId);
            if (progress == null)
            {
                progress = new UserRequirementProgress { UserId = userId, RequirementId = requirementId };
                _context.UserRequirementProgress.Add(progress);
            }

            progress.IsCompleted = completed;
            progress.CompletedAt = completed ? DateTime.Now : null;
            await _context.SaveChangesAsync();

            // Volvemos a la misma pestaña y al mismo requisito (#req-5) para no perder el lugar.
            return Redirect(Url.Action(nameof(Index), new { tab }) + $"#req-{requirementId}");
        }
    }
}
