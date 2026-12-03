using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using RutaEuropa.Services;

namespace RutaEuropa.Filters
{
    // Filtro para las funciones CRÍTICAS del Admin y del Asesor (catálogo, configuración, usuarios,
    // revisión de documentos). Si el usuario no verificó su identidad (huella) en los últimos 30 minutos,
    // lo lleva a /Security/Verify y, al terminar, lo devuelve a donde estaba.
    //
    // Un "filtro" es código que ASP.NET ejecuta ANTES de la acción del controlador. Se usa como un
    // atributo: [RequireRecentVerification] sobre la clase o sobre una acción.
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RequireRecentVerificationAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.User;
            if (!StepUp.AppliesTo(user) || StepUp.IsFresh(user, out _))
                return; // puede seguir

            var request = context.HttpContext.Request;

            // Para volver después de verificar: en un GET, la misma página; en un POST, la página anterior.
            string returnUrl = request.Method == HttpMethods.Get
                ? request.Path + request.QueryString
                : LocalReferer(request) ?? "/";

            var tempData = context.HttpContext.RequestServices
                .GetRequiredService<ITempDataDictionaryFactory>().GetTempData(context.HttpContext);
            tempData["Warning"] = "🔒 Por seguridad, confirma tu identidad con tu huella para hacer cambios (válido por 30 minutos).";

            context.Result = new RedirectToActionResult("Verify", "Security", new { returnUrl });
        }

        private static string? LocalReferer(HttpRequest request)
        {
            if (!Uri.TryCreate(request.Headers.Referer.ToString(), UriKind.Absolute, out var referer)) return null;
            return referer.Host == request.Host.Host ? referer.PathAndQuery : null;
        }
    }
}
