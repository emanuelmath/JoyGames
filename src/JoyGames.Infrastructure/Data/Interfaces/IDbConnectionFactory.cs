using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace JoyGames.Infrastructure.Data.Interfaces
{
    public interface IDbConnectionFactory
    {
        Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
    }
}
