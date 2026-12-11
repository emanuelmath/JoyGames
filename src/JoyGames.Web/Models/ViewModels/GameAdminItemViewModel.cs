namespace JoyGames.Web.Models.ViewModels
{
    public sealed class GameAdminItemViewModel
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string CategoryName { get; init; } = string.Empty;
        public string CompanyName { get; init; } = string.Empty;
        public DateTime ReleaseDate { get; init; }
        public long SoldCopies { get; init; }
        public string? ImageUrl { get; init; }
    }
}
