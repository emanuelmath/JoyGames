using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JoyGames.Web.Controllers;

[Authorize(Roles = "Admin,Operator,Supervisor")]
public class CategoriesController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var categories = SampleCatalogProvider.GetAllCategories();
        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save([FromBody] CategoryFormViewModel? model)
    {
        if (model is null || !ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Revisa el nombre de la categoría.";

            return BadRequest(new { message = firstError });
        }

        var (success, statusCode, message, item) = SampleCatalogProvider.SaveCategory(model);
        if (!success)
        {
            return StatusCode(statusCode, new { message });
        }

        return Ok(new { message, item, isNew = model.Id <= 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete([FromBody] DeleteIntRequest? request)
    {
        if (request is null || request.Id <= 0)
        {
            return BadRequest(new { message = "Identificador de categoría no válido." });
        }

        var (success, statusCode, message) = SampleCatalogProvider.DeleteCategory(request.Id);
        if (!success)
        {
            return StatusCode(statusCode, new { message });
        }

        return Ok(new { message });
    }

    public sealed record DeleteIntRequest(int Id);
}