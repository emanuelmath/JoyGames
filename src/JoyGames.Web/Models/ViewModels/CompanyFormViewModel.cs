using System.ComponentModel.DataAnnotations;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class CompanyFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la empresa no debe ser vacío.")]
        [StringLength(100, ErrorMessage = "El nombre de la empresa no puede superar los 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del país no debe ir vacío.")]
        [StringLength(80, ErrorMessage = "El país no puede superar los 80 caracteres.")]
        public string Country { get; set; } = string.Empty;
    }
}
