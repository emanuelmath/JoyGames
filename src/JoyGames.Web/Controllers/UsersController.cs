using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyGames.Web.Controllers
{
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
                TempData["ToastError"] = "El rol o estado seleccionado no es válido.";
                return RedirectToAction(nameof(Index));
            }

            var updated = SampleCatalogProvider.UpdateUserAccess(model);
            TempData[updated ? "ToastSuccess" : "ToastError"] = updated
                ? "Permisos y estado del usuario actualizados."
                : "No se encontró el usuario indicado.";

            return RedirectToAction(nameof(Index));
        }
    }
}
