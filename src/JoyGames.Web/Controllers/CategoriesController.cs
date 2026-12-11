using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyGames.Web.Controllers
{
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
        public IActionResult Save(CategoryFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Revisa el nombre de la categoría.";

                TempData["ToastError"] = firstError;
                return RedirectToAction(nameof(Index));
            }

            SampleCatalogProvider.SaveCategory(model);
            TempData["ToastSuccess"] = model.Id > 0
                ? "Categoría actualizada correctamente."
                : "Categoría registrada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromBody] DeleteIntRequest request)
        {
            if (request is null || request.Id <= 0)
            {
                return BadRequest(new { message = "Identificador de categoría no válido." });
            }

            var deleted = SampleCatalogProvider.DeleteCategory(request.Id);
            if (!deleted)
            {
                return NotFound(new { message = "La categoría no existe." });
            }

            return Ok(new { message = "Categoría eliminada correctamente." });
        }

        public sealed record DeleteIntRequest(int Id);
    }
}
