using JoyGames.Core.Common;
using JoyGames.Core.Entities;
using JoyGames.Core.Interfaces.Repositories;

namespace JoyGames.Infrastructure.Data.Repositories
{
    public class GameRepository : IGameRepository
    {
        Task<OperationResult> IGameRepository.AddAsync(Game game)
        {
            throw new NotImplementedException();
        }

        Task<OperationResult> IGameRepository.UpdateAsync(Game game)
        {
            throw new NotImplementedException();
        }
    }
}
