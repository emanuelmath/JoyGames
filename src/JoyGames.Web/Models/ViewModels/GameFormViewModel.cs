using JoyGames.Core.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class GameFormViewModel : IValidatableObject
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "El título del juego no debe ir vacío.")]
        [StringLength(150, ErrorMessage = "El título no puede superar los 150 caracteres.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción del juego no debe ir vacía.")]
        [StringLength(2000, ErrorMessage = "La descripción no puede superar los 2000 caracteres.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecciona una categoría válida.")]
        public CategoryEnum CategoryId { get; set; } = CategoryEnum.Platforms;

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una compañía desarrolladora válida.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "La fecha de lanzamiento es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; } = DateTime.Today;

        [Range(0, long.MaxValue, ErrorMessage = "Las copias vendidas no deben ser menores a 0.")]
        public long SoldCopies { get; set; }

        public IFormFile? CoverFile { get; set; }

        [StringLength(500, ErrorMessage = "La URL de portada es demasiado larga.")]
        public string? ImageUrl { get; set; }

        [StringLength(500, ErrorMessage = "La URL del tráiler es demasiado larga.")]
        public string? TrailerUrl { get; set; }

        public IReadOnlyList<SelectListItem> Categories { get; set; } = [];
        public IReadOnlyList<SelectListItem> Companies { get; set; } = [];

        public bool IsEditMode => Id.HasValue && Id.Value != Guid.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!Enum.IsDefined(CategoryId))
            {
                yield return new ValidationResult(
                    "El identificador de la categoría debe ser válido.",
                    [nameof(CategoryId)]);
            }

            if (!string.IsNullOrWhiteSpace(TrailerUrl) &&
                !TrailerUrl.Trim().StartsWith("https://www.youtube.com/embed/", StringComparison.OrdinalIgnoreCase))
            {
                yield return new ValidationResult(
                    "La URL del tráiler debe comenzar con https://www.youtube.com/embed/.",
                    [nameof(TrailerUrl)]);
            }
        }
    }
}