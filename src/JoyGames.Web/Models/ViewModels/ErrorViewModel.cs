namespace JoyGames.Web.Models.ViewModels;

public sealed class ErrorViewModel
{
    public int StatusCode { get; init; } = 500;
    public string Title { get; init; } = "Error inesperado";
    public string Message { get; init; } = "Ocurrió un problema al procesar tu solicitud.";
    public string? RequestId { get; init; }
    public bool ShowRequestId => !string.IsNullOrWhiteSpace(RequestId);
}