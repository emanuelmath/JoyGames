using Dapper;
using JoyGames.Core.Common;
using JoyGames.Core.Entities;
using JoyGames.Core.Interfaces.Repositories;
using JoyGames.Infrastructure.Data.Interfaces;
using System.Data;

namespace JoyGames.Infrastructure.Data.Repositories
{
    public class UserRepository(IDbConnectionFactory db) : IUserRepository
    {
        public async Task<OperationResult> AddAsync(User user)
        {
            using var conn = await db.CreateConnectionAsync();
            using var result = await conn.ExecuteReaderAsync("sp_InsertUser", param: user, commandType: CommandType.StoredProcedure);
            

            throw new NotImplementedException();
        }

        public Task<User?> GetByEmailOrUserName(string emailOrUserName)
        {
            throw new NotImplementedException();
        }

        public Task<User?> GetByIdAsync(Guid Id)
        {
            throw new NotImplementedException();
        }

        public Task<OperationResult> UpdateAsync(User user)
        {
            throw new NotImplementedException();
        }
    }
}
