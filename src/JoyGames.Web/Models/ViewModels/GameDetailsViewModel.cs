namespace JoyGames.Web.Models.ViewModels
{
    public sealed class GameDetailsViewModel
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int CategoryId { get; init; }
        public string CategoryName { get; init; } = string.Empty;
        public int CompanyId { get; init; }
        public string CompanyName { get; init; } = string.Empty;
        public DateTime ReleaseDate { get; init; }
        public long SoldCopies { get; init; }
        public string? ImageUrl { get; init; }
        public string? TrailerUrl { get; init; }
        public IReadOnlyList<GameCardViewModel> RelatedGames { get; init; } = [];

        public bool HasValidTrailer =>
            !string.IsNullOrWhiteSpace(TrailerUrl) &&
            TrailerUrl.StartsWith("https://www.youtube.com/embed/", StringComparison.OrdinalIgnoreCase);
    }
}
