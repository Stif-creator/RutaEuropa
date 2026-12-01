using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;

namespace RutaEuropa.Controllers
{
    // Avisos de la campanita. Cada usuario solo ve y marca SUS avisos (UserId del claim).
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly AppDbContext _context;

        public NotificationsController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Notifications  → todos mis avisos, los más nuevos primero.
        public async Task<IActionResult> Index()
        {
            var items = await _context.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == CurrentUserId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(100)
                .ToListAsync();
            return View(items);
        }

        // GET: /Notifications/Open/5  → marca el aviso como leído y lleva a su página.
        public async Task<IActionResult> Open(int id)
        {
            var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.NotificationId == id && n.UserId == CurrentUserId);
            if (notification == null)
                return NotFound();

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }

            // Solo direcciones locales (evita que un aviso mande a otro sitio).
            return !string.IsNullOrEmpty(notification.Url) && Url.IsLocalUrl(notification.Url)
                ? Redirect(notification.Url)
                : RedirectToAction(nameof(Index));
        }

        // POST: /Notifications/MarkAllRead
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            await _context.Notifications
                .Where(n => n.UserId == CurrentUserId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

            TempData["Success"] = "Todos los avisos quedaron como leídos.";
            return RedirectToAction(nameof(Index));
        }
    }
}
