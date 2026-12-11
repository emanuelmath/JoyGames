namespace JoyGames.Web.Models.ViewModels
{
    public sealed class CompanyItemViewModel
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Country { get; init; } = string.Empty;
        public int GameCount { get; init; }
    }
}
