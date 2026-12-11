using System.ComponentModel.DataAnnotations;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class ContactFormViewModel
    {
        [Required(ErrorMessage = "El correo de contacto no debe ir vacío.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El mensaje de contacto no debe ir vacío.")]
        [StringLength(1000, ErrorMessage = "El mensaje no puede superar los 1000 caracteres.")]
        public string Message { get; set; } = string.Empty;
    }
}
