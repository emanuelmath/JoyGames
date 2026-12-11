using Microsoft.AspNetCore.Mvc.Rendering;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class HomeViewModel
    {
        public SpotlightGameViewModel? SpotlightGame { get; init; }
        public IReadOnlyList<GameCardViewModel> RecentGames { get; init; } = [];
        public IReadOnlyList<SelectListItem> Categories { get; init; } = [];
    }
}
