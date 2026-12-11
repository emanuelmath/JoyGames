using JoyGames.Core.Enums;
using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JoyGames.Web.Controllers
{
    public class GamesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var games = SampleCatalogProvider.GetAllGamesForAdmin();
            return View(games);
        }

        [HttpGet]
        public IActionResult Details(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            var viewModel = SampleCatalogProvider.GetDetails(id);
            if (viewModel is null)
            {
                return NotFound();
            }

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var viewModel = new GameFormViewModel
            {
                Categories = BuildCategoryOptions(),
                Companies = SampleCatalogProvider.GetCompanies()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GameFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = BuildCategoryOptions((int)model.CategoryId);
                model.Companies = SampleCatalogProvider.GetCompanies(model.CompanyId);
                return View(model);
            }

            var resolvedImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
            SampleCatalogProvider.AddGame(model, resolvedImageUrl);

            TempData["ToastSuccess"] = "Videojuego registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            var viewModel = SampleCatalogProvider.GetGameForEdit(id);
            if (viewModel is null)
            {
                return NotFound();
            }

            viewModel.Categories = BuildCategoryOptions((int)viewModel.CategoryId);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, GameFormViewModel model)
        {
            if (id == Guid.Empty || id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.Categories = BuildCategoryOptions((int)model.CategoryId);
                model.Companies = SampleCatalogProvider.GetCompanies(model.CompanyId);
                return View(model);
            }

            var resolvedImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
            var updated = SampleCatalogProvider.UpdateGame(model, resolvedImageUrl);
            if (!updated)
            {
                return NotFound();
            }

            TempData["ToastSuccess"] = "Videojuego actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromBody] DeleteGuidRequest request)
        {
            if (request is null || request.Id == Guid.Empty)
            {
                return BadRequest(new { message = "Identificador de videojuego no válido." });
            }

            var deleted = SampleCatalogProvider.DeleteGame(request.Id);
            if (!deleted)
            {
                return NotFound(new { message = "El videojuego solicitado no existe." });
            }

            return Ok(new { message = "Videojuego eliminado correctamente." });
        }

        private static IReadOnlyList<SelectListItem> BuildCategoryOptions(int? selectedId = null)
        {
            return Enum.GetValues<CategoryEnum>()
                .Select(category => new SelectListItem(
                    category == CategoryEnum.Platforms ? "Plataformas" : "Aventuras",
                    ((int)category).ToString(),
                    selectedId == (int)category))
                .ToList();
        }

        public sealed record DeleteGuidRequest(Guid Id);
    }

}
