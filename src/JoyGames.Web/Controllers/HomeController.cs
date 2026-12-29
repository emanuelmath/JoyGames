using System.Diagnostics;
using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyGames.Web.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var viewModel = new HomeViewModel
        {
            SpotlightGame = SampleCatalogProvider.GetSpotlight(),
            RecentGames = SampleCatalogProvider.GetRecentCards(),
            Categories = SampleCatalogProvider.GetCategories()
        };

        return View(viewModel);
    }

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatus(int code)
    {
        var isAjax = string.Equals(
            Request.Headers["X-Requested-With"],
            "XMLHttpRequest",
            StringComparison.OrdinalIgnoreCase);

        var (title, message) = code switch
        {
            403 => ("Acceso denegado", "No tienes permisos suficientes para realizar esta acción."),
            404 => ("Página no encontrada", "El contenido o videojuego que buscas no existe o fue movido."),
            _ => ("Error en la solicitud", "No se pudo completar la operación solicitada.")
        };

        if (isAjax)
        {
            Response.StatusCode = code;
            return Json(new { statusCode = code, message });
        }

        if (code == 404)
        {
            return View("NotFound");
        }

        if (code == 403)
        {
            return View("~/Views/Account/AccessDenied.cshtml");
        }

        return View("Error", new ErrorViewModel
        {
            StatusCode = code,
            Title = title,
            Message = message,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var isAjax = string.Equals(
            Request.Headers["X-Requested-With"],
            "XMLHttpRequest",
            StringComparison.OrdinalIgnoreCase);

        if (isAjax)
        {
            Response.StatusCode = 500;
            return Json(new { statusCode = 500, message = "Ocurrió un error interno en el servidor." });
        }

        return View(new ErrorViewModel
        {
            StatusCode = 500,
            Title = "Error interno del servidor",
            Message = "Ocurrió un fallo inesperado al procesar tu petición.",
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}