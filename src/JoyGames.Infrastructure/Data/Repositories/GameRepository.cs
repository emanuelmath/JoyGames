using JoyGames.Core.Common;
using JoyGames.Core.Entities;
using JoyGames.Core.Interfaces.Repositories;

namespace JoyGames.Infrastructure.Data.Repositories
{
    public class GameRepository : IGameRepository
    {
        public Task<OperationResult> AddAsync(Game game)
        {
            throw new NotImplementedException();
        }

        public Task<OperationResult> UpdateAsync(Game game)
        {
            throw new NotImplementedException();
        }
    }
}
