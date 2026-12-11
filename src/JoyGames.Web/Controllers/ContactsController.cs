using JoyGames.Web.Models.ViewModels;
using JoyGames.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoyGames.Web.Controllers
{
    public class ContactsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var contacts = SampleCatalogProvider.GetAllContacts();
            return View(contacts);
        }

        [HttpGet]
        public IActionResult Send()
        {
            return View(new ContactFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Send(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            SampleCatalogProvider.AddContact(model);
            TempData["ToastSuccess"] = "Tu mensaje fue enviado. Pronto te responderemos.";
            return RedirectToAction(nameof(Send));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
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
