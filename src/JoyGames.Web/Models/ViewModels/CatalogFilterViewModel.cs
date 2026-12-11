namespace JoyGames.Web.Models.ViewModels
{
    public sealed class CatalogFilterViewModel
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public int? CompanyId { get; set; }
        public string SortBy { get; set; } = "recent";

        public bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(SearchTerm) ||
            CategoryId.HasValue ||
            CompanyId.HasValue;
    }
}
