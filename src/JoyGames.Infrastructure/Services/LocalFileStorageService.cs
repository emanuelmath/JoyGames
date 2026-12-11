using JoyGames.Core.Interfaces.Services;
using JoyGames.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace JoyGames.Infrastructure.Services
{
    public class LocalFileStorageService(IOptions<StorageOptions> options) : IFileStorageService
    {
        public async Task DeleteAsync(string fileName, string folder, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<string> SaveAsync(Stream fileStream, string fileName, string folder, CancellationToken cancellationToken = default)
        {
            var storage = options.Value;
            if (storage.Extensions.Count <= 0) throw new InvalidOperationException("Faltan las extensiones para archivos permitidos.");

            var isAValidFile = 
                storage.Extensions
                .Any(e => fileName.EndsWith(e, StringComparison.OrdinalIgnoreCase));

            if (!isAValidFile) throw new InvalidOperationException("No es un formato de archivo permitido.");

            string uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
            string directory = Path.Combine(Directory.GetCurrentDirectory(), storage.BasePath, folder);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string fullPath = Path.Combine(directory, uniqueFileName);

            await using var fs = new FileStream(fullPath, FileMode.Create);
            await fileStream.CopyToAsync(fs, cancellationToken);

            return $"/uploads/{folder}/{uniqueFileName}";
        }
    }
}
