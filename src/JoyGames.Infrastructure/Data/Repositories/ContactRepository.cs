using JoyGames.Core.Common;
using JoyGames.Core.Entities;
using JoyGames.Core.Interfaces.Repositories;

namespace JoyGames.Infrastructure.Data.Repositories
{
    public class ContactRepository : IContactRepository
    {
        public Task<OperationResult> AddAsync(Contact contact)
        {
            throw new NotImplementedException();
        }
    }
}
