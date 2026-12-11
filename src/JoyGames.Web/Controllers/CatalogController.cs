using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JoyGames.Web.Controllers
{
    public class CatalogController : Controller
    {
        [HttpGet]
        public IActionResult Index([FromQuery] CatalogFilterViewModel filter)
        {
            var viewModel = new CatalogViewModel
            {
                Filter = filter,
                Games = SampleCatalogProvider.SearchCards(filter),
                Categories = SampleCatalogProvider.GetCategories(filter.CategoryId),
                Companies = SampleCatalogProvider.GetCompanies(filter.CompanyId),
                SortOptions = BuildSortOptions(filter.SortBy)
            };

            var isAjax = string.Equals(
                Request.Headers["X-Requested-With"],
                "XMLHttpRequest",
                StringComparison.OrdinalIgnoreCase);

            if (isAjax)
            {
                return PartialView("_CatalogResults", viewModel);
            }

            return View(viewModel);
        }

        private static IReadOnlyList<SelectListItem> BuildSortOptions(string selectedSort)
        {
            return
            [
                new SelectListItem("Más recientes", "recent", selectedSort == "recent"),
            new SelectListItem("Título (A - Z)", "title_asc", selectedSort == "title_asc"),
            new SelectListItem("Título (Z - A)", "title_desc", selectedSort == "title_desc"),
            new SelectListItem("Más vendidos", "popular", selectedSort == "popular")
            ];
        }
    }
}
