using JoyGames.Core.Common;
using JoyGames.Core.Entities;

namespace JoyGames.Core.Interfaces.Repositories
{
    public interface ICompanyRepository
    {
        Task<OperationResult> AddAsync(Company company);
    }
}
