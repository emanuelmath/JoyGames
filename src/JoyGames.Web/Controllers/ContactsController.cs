using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JoyGames.Web.Controllers
{
    public class ContactsController : Controller
    {
        [HttpGet]
        [Authorize(Roles = "Admin,Operator,Supervisor,Technician")]
        public IActionResult Index()
        {
            var contacts = SampleCatalogProvider.GetAllContacts();
            return View(contacts);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Send()
        {
            return View(new ContactFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public IActionResult Send(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            SampleCatalogProvider.AddContact(model);
            TempData["FlashType"] = "success";
            TempData["FlashMessage"] = "Tu mensaje fue enviado. Pronto te responderemos.";
            return RedirectToAction(nameof(Send));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Operator,Supervisor,Technician")]
        public IActionResult MarkAnswered([FromBody] MarkContactRequest request)
        {
            if (request is null || request.Id == Guid.Empty)
            {
                return BadRequest(new { message = "Identificador de mensaje no válido." });
            }

            var updated = SampleCatalogProvider.MarkContactAnswered(request.Id);
            if (!updated)
            {
                return NotFound(new { message = "El mensaje no existe." });
            }

            return Ok(new { message = "Mensaje marcado como respondido." });
        }

        public sealed record MarkContactRequest(Guid Id);
    }
}
