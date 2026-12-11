using System.ComponentModel.DataAnnotations;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class CategoryFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría no puede ir vacío.")]
        [StringLength(80, ErrorMessage = "El nombre no puede superar los 80 caracteres.")]
        public string Name { get; set; } = string.Empty;
    }
}
