using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JoyGames.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var users = SampleCatalogProvider.GetAllUsers();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateAccess(UserAccessFormViewModel model)
        {
            if (!Enum.IsDefined(model.UserRole) || !Enum.IsDefined(model.UserState))
            {
                TempData["FlashType"] = "error";
                TempData["FlashMessage"] = "El rol o estado seleccionado no es válido.";
                return RedirectToAction(nameof(Index));
            }

            var updated = SampleCatalogProvider.UpdateUserAccess(model);
            TempData["FlashType"] = updated ? "success" : "error";
            TempData["FlashMessage"] = updated
                ? "Permisos y estado del usuario actualizados."
                : "No se encontró el usuario indicado.";

            return RedirectToAction(nameof(Index));
        }
    }
}
