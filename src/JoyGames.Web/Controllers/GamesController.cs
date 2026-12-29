using JoyGames.Core.Enums;
using JoyGames.Core.Interfaces.Repositories;
using JoyGames.Web.Mappings;
using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JoyGames.Web.Controllers;

[Authorize(Roles = "Admin,Operator,Supervisor")]
public class GamesController(ICoverStorageService coverStorage, IGameRepository gameRepo) : Controller
{
    private readonly ICoverStorageService _coverStorage = coverStorage;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var games = await gameRepo.GetAllAsync(); //SampleCatalogProvider.GetAllGamesForAdmin();
        var gameItems = games.Select(g => g.ToGameAdminItemViewModel()).ToList();

        return View(gameItems);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Details(Guid id)
    {
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        var viewModel = await gameRepo.GetByIdAsync(id);  //SampleCatalogProvider.GetDetails(id);
        if (viewModel is null)
        {
            return NotFound();
        }

        return View(viewModel.ToGameDetailsViewModel());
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
    public async Task<IActionResult> Create(GameFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = BuildCategoryOptions((int)model.CategoryId);
            model.Companies = SampleCatalogProvider.GetCompanies(model.CompanyId);
            return View(model);
        }

        var resolvedImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
        if (model.CoverFile is not null)
        {
            try
            {
                if (SampleCatalogProvider.ExistsGameTitleForCompany(model.Title, model.CompanyId))
                {
                    ModelState.AddModelError(nameof(model.Title), "Ya existe un videojuego con ese título para la compañía seleccionada.");
                    model.Categories = BuildCategoryOptions((int)model.CategoryId);
                    model.Companies = SampleCatalogProvider.GetCompanies(model.CompanyId);
                    return View(model);
                }
                resolvedImageUrl = await _coverStorage.SaveCoverAsync(model.CoverFile, cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.CoverFile), ex.Message);
                model.Categories = BuildCategoryOptions((int)model.CategoryId);
                model.Companies = SampleCatalogProvider.GetCompanies(model.CompanyId);
                return View(model);
            }
        }

        SampleCatalogProvider.AddGame(model, resolvedImageUrl);
        TempData["FlashType"] = "success";
        TempData["FlashMessage"] = "Videojuego registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        var viewModel = /*await gameRepo.GetByIdAsync(id);*/ 
            SampleCatalogProvider.GetGameForEdit(id);
        //viewModel = viewModel.to

        if (viewModel is null)
        {
            return NotFound();
        }

        viewModel.Categories = BuildCategoryOptions((int)viewModel.CategoryId);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, GameFormViewModel model, CancellationToken cancellationToken)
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

        if (SampleCatalogProvider.ExistsGameTitleForCompany(model.Title, model.CompanyId, model.Id))
        {
            ModelState.AddModelError(nameof(model.Title), "Ya existe otro videojuego con ese título para la compañía seleccionada.");
            model.Categories = BuildCategoryOptions((int)model.CategoryId);
            model.Companies = SampleCatalogProvider.GetCompanies(model.CompanyId);
            return View(model);
        }

        var resolvedImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
        if (model.CoverFile is not null)
        {
            try
            {
                await _coverStorage.DeleteCoverAsync(resolvedImageUrl, cancellationToken);
                resolvedImageUrl = await _coverStorage.SaveCoverAsync(model.CoverFile, cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.CoverFile), ex.Message);
                model.Categories = BuildCategoryOptions((int)model.CategoryId);
                model.Companies = SampleCatalogProvider.GetCompanies(model.CompanyId);
                return View(model);
            }
        }

        var updated = SampleCatalogProvider.UpdateGame(model, resolvedImageUrl);
        if (!updated)
        {
            return NotFound();
        }

        TempData["FlashType"] = "success";
        TempData["FlashMessage"] = "Videojuego actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromBody] DeleteGuidRequest? request, CancellationToken cancellationToken)
    {
        if (request is null || request.Id == Guid.Empty)
        {
            return BadRequest(new { message = "Identificador de videojuego no válido." });
        }

        var existing = SampleCatalogProvider.GetDetails(request.Id);
        if (existing is null)
        {
            return NotFound(new { message = "El videojuego solicitado no existe." });
        }

        var deleted = SampleCatalogProvider.DeleteGame(request.Id);
        if (!deleted)
        {
            return NotFound(new { message = "El videojuego solicitado no existe." });
        }

        await _coverStorage.DeleteCoverAsync(existing.ImageUrl, cancellationToken);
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