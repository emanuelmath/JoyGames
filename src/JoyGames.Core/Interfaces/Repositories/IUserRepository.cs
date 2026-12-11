using JoyGames.Core.Common;
using JoyGames.Core.Entities;

namespace JoyGames.Core.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<OperationResult> AddAsync(User user);
        Task<OperationResult> UpdateAsync(User user);
        Task<User?> GetByIdAsync(Guid Id);
        Task<User?> GetByEmailOrUserName(string emailOrUserName);
    }
}
