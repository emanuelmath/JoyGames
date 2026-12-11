using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyGames.Web.Controllers
{
    public class CompaniesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var companies = SampleCatalogProvider.GetAllCompanies();
            return View(companies);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(CompanyFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Revisa los datos de la compañía.";

                TempData["ToastError"] = firstError;
                return RedirectToAction(nameof(Index));
            }

            SampleCatalogProvider.SaveCompany(model);
            TempData["ToastSuccess"] = model.Id > 0
                ? "Compañía actualizada correctamente."
                : "Compañía registrada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromBody] DeleteIntRequest request)
        {
            if (request is null || request.Id <= 0)
            {
                return BadRequest(new { message = "Identificador de compañía no válido." });
            }

            var deleted = SampleCatalogProvider.DeleteCompany(request.Id);
            if (!deleted)
            {
                return NotFound(new { message = "La compañía no existe." });
            }

            return Ok(new { message = "Compañía eliminada correctamente." });
        }

        public sealed record DeleteIntRequest(int Id);
    }
}
