namespace JoyGames.Web.Models.ViewModels
{
    public sealed class EmptyStateViewModel
    {
        public string IconCss { get; init; } = "fa-solid fa-gamepad";
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string? ButtonText { get; init; }
        public string? ControllerName { get; init; }
        public string? ActionName { get; init; }
    }
}
