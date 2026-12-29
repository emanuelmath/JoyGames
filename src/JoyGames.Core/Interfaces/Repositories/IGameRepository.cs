using JoyGames.Core.Common;
using JoyGames.Core.DTOs.Games;
using JoyGames.Core.Entities;

namespace JoyGames.Core.Interfaces.Repositories
{
    public interface IGameRepository
    {
        Task<OperationResult> AddAsync(Game game);
        Task<OperationResult> UpdateAsync(Game game);
        Task<IReadOnlyList<GameSummaryDto>> GetAllAsync();
        Task<GameSummaryDto?> GetByIdAsync(Guid Id);
    }
}
