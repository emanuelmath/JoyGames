namespace JoyGames.Web.Models.ViewModels
{
    public sealed class GameCardViewModel
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string? ImageUrl { get; init; }
        public string CategoryName { get; init; } = string.Empty;
        public string CompanyName { get; init; } = string.Empty;
        public DateTime ReleaseDate { get; init; }
        public long SoldCopies { get; init; }
    }
}
