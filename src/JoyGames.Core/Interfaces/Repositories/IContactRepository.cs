using JoyGames.Core.Common;
using JoyGames.Core.Entities;

namespace JoyGames.Core.Interfaces.Repositories
{
    public interface IContactRepository
    {
        Task<OperationResult> AddAsync(Contact contact);
    }
}
