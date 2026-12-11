using JoyGames.Core.Common;
using JoyGames.Core.Entities;
using JoyGames.Core.Interfaces.Repositories;

namespace JoyGames.Infrastructure.Data.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        public Task<OperationResult> AddAsync(Company company)
        {
            throw new NotImplementedException();
        }
    }
}
