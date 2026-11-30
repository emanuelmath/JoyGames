using System;
using System.Collections.Generic;
using System.Text;

namespace JoyGames.Core.Interfaces.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(Stream fileStream, string fileName, string folder, CancellationToken cancellationToken = default);
        Task DeleteAsync(string fileName, string folder, CancellationToken cancellationToken = default);
    }
}
