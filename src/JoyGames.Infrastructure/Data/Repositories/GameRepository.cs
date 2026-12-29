using Dapper;
using JoyGames.Core.Common;
using JoyGames.Core.DTOs.Games;
using JoyGames.Core.Entities;
using JoyGames.Core.Interfaces.Repositories;
using JoyGames.Infrastructure.Data.Interfaces;
using System.Data;

namespace JoyGames.Infrastructure.Data.Repositories
{
    public class GameRepository(IDbConnectionFactory db) : IGameRepository
    {
        public async Task<OperationResult> AddAsync(Game game)
        {
            string sp = "sp_InsertGame";
            using var conn = await db.CreateConnectionAsync();
            var gameParams = new DynamicParameters(new
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                CategoryId = (int)game.CategoryId,
                CompanyId = (int)game.CompanyId,
                ReleaseDate = game.ReleaseDate,
                SoldCopies = game.SoldCopies,
                ImageUrl = game.ImageUrl,
                TrailerUrl = game.TrailerUrl
            });
            var resp = await conn
                .QueryFirstOrDefaultAsync<OperationResult>(sp, gameParams, commandType: CommandType.StoredProcedure);

            return resp;
        }

        public async Task<IReadOnlyList<GameSummaryDto>> GetAllAsync()
        {
            using var conn = await db.CreateConnectionAsync();
            string sp = "SELECT * FROM vw_GamesDetail;";
            var resp = await conn.QueryAsync<GameSummaryDto>(sp, commandType: CommandType.Text);
            return [..resp];
        }

        public async Task<GameSummaryDto?> GetByIdAsync(Guid Id)
        {
            using var conn = await db.CreateConnectionAsync();
            string sp = "SELECT * FROM vw_GamesDetail WHERE Id = @Id;";
            var idAsParam = new DynamicParameters();
            idAsParam.Add("@Id", Id);
            var resp = await conn.QueryFirstOrDefaultAsync<GameSummaryDto?>(sp, param: idAsParam, commandType: CommandType.Text);
            return resp;
        }

        public async Task<OperationResult> UpdateAsync(Game game)
        {
            string sp = "sp_UpdateGame";
            using var conn = await db.CreateConnectionAsync();
            var gameParams = new DynamicParameters(new
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                CategoryId = (int)game.CategoryId,
                CompanyId = (int)game.CompanyId,
                ReleaseDate = game.ReleaseDate,
                SoldCopies = game.SoldCopies,
                ImageUrl = game.ImageUrl,
                TrailerUrl = game.TrailerUrl
            });
            var resp = await conn
                .QueryFirstOrDefaultAsync<OperationResult>(sp, gameParams, commandType: CommandType.StoredProcedure);

            return resp;
        }
    }
}
