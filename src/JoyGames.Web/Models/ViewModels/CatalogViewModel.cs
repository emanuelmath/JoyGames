using Microsoft.AspNetCore.Mvc.Rendering;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class CatalogViewModel
    {
        public CatalogFilterViewModel Filter { get; init; } = new();
        public IReadOnlyList<GameCardViewModel> Games { get; init; } = [];
        public IReadOnlyList<SelectListItem> Categories { get; init; } = [];
        public IReadOnlyList<SelectListItem> Companies { get; init; } = [];
        public IReadOnlyList<SelectListItem> SortOptions { get; init; } = [];
        public int TotalCount => Games.Count;
    }
}
