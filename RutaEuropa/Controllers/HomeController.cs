using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RutaEuropa.Models;

namespace RutaEuropa.Controllers;

// Páginas públicas: portada, aviso legal y páginas de error. No lleva [Authorize].
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // Error 500 (excepción no controlada). Solo se usa fuera de Development.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Páginas amigables para 404, 400, 403… (ver UseStatusCodePagesWithReExecute en Program.cs).
    // Se llama "Status" y no "StatusCode" porque Controller ya tiene un método StatusCode().
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Status(int code)
    {
        ViewBag.Code = code;
        return View();
    }
}
