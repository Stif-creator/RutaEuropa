using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;

namespace RutaEuropa.ViewComponents
{
    // Campanita de la barra superior. Un ViewComponent es como un "mini controlador + mini vista"
    // que se puede poner en el layout: así la campanita aparece en todas las páginas con sus datos,
    // sin repetir la consulta en cada controlador. Se usa con: @await Component.InvokeAsync("NotificationBell")
    public class NotificationBellViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public NotificationBellViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var idClaim = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out int userId))
                return Content(string.Empty);

            ViewBag.Unread = await _context.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
            var latest = await _context.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderBy(n => n.IsRead)                 // primero las no leídas
                .ThenByDescending(n => n.CreatedAt)
                .Take(5)
                .ToListAsync();

            return View(latest); // Views/Shared/Components/NotificationBell/Default.cshtml
        }
    }
}
