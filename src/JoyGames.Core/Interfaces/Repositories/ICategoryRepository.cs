using JoyGames.Core.Common;
using JoyGames.Core.Entities;

namespace JoyGames.Core.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<OperationResult> AddAsync(Category category);
    }
}
