using JoyGames.Web.Models;
using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace JoyGames.Web.Controllers;

public class HomeController : Controller
{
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

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
