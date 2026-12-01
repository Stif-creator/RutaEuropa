using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RutaEuropa.Controllers
{
    // "Mis documentos" se unió con "Mi plan de viaje" (mejoras del equipo, bloque 2):
    // ahora cada requisito tiene su documento. Esta ruta se conserva solo para que los
    // enlaces o favoritos antiguos (/Documents) lleven a la pantalla nueva.
    [Authorize(Roles = "Student")] // pantallas del estudiante: el asesor y el Admin tienen las suyas
    public class DocumentsController : Controller
    {
        public IActionResult Index()
        {
            TempData["Success"] = "Tus documentos ahora están dentro de \"Plan de viaje y documentos\": sube cada uno en su requisito.";
            return RedirectToAction("Index", "Checklist");
        }
    }
}
