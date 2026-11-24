using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RutaEuropa.Controllers
{
    // Solo el rol Admin. Un Student que entra aquí es enviado a /Access/Denied.
    // Por ahora es una página mínima; el panel completo se construye en el Sprint 4.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
