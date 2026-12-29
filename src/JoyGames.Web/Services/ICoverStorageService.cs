namespace JoyGames.Web.Services;

public interface ICoverStorageService
{
    Task<string> SaveCoverAsync(IFormFile file, CancellationToken cancellationToken = default);
    Task DeleteCoverAsync(string? imageUrl, CancellationToken cancellationToken = default);
}