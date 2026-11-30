using JoyGames.Core.Interfaces.Services;

namespace JoyGames.Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        public async Task DeleteAsync(string fileName, string folder, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<string> SaveAsync(Stream fileStream, string fileName, string folder, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
