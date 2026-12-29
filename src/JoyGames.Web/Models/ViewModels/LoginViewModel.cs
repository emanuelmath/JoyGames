using System.ComponentModel.DataAnnotations;

namespace JoyGames.Web.Models.ViewModels;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Ingresa tu usuario o correo electrónico.")]
    [StringLength(150, ErrorMessage = "El identificador no puede superar los 150 caracteres.")]
    public string Identifier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}