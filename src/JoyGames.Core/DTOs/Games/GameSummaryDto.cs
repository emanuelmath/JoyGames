using System;
using System.Collections.Generic;
using System.Text;

namespace JoyGames.Core.DTOs.Games
{
    public sealed record GameSummaryDto(Guid Id, string Title, string Description,
        int CategoryId, string CategoryName, int CompanyId, string CompanyName, 
        DateTime ReleaseDate, long SoldCopies, string? ImageUrl, string? TrailerUrl,
        DateTime CreatedAt);
}
