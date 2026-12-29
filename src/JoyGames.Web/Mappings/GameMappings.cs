using JoyGames.Core.DTOs.Games;
using JoyGames.Web.Models.ViewModels;

namespace JoyGames.Web.Mappings
{
    public static class GameMappings
    {
        public static GameAdminItemViewModel ToGameAdminItemViewModel(this GameSummaryDto game)
        {
            return new GameAdminItemViewModel()
            {
                Id = game.Id,
                Title = game.Title,
                CategoryName = game.CategoryName,
                CompanyName = game.CompanyName,
                ReleaseDate = game.ReleaseDate,
                SoldCopies = game.SoldCopies,
                ImageUrl = game.ImageUrl
            };
        }

        public static GameDetailsViewModel ToGameDetailsViewModel(this GameSummaryDto game)
        {
            return new GameDetailsViewModel()
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                CategoryId = game.CategoryId,
                CategoryName = game.CategoryName,
                CompanyId = game.CompanyId,
                CompanyName = game.CompanyName,
                ReleaseDate = game.ReleaseDate,
                SoldCopies = game.SoldCopies,
                ImageUrl = game.ImageUrl,
                TrailerUrl = game.TrailerUrl,
                RelatedGames = []
            };
        }
    }
}
