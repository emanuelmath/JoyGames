namespace JoyGames.Web.Models.ViewModels
{
    public sealed class CategoryItemViewModel
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public int GameCount { get; init; }
    }
}
