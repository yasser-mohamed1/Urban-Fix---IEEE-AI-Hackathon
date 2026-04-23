using Microsoft.AspNetCore.Http;

namespace UrbanFix.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(IFormFile file, string subFolder, CancellationToken cancellationToken = default);
    Task DeleteFileAsync(string filePath, CancellationToken cancellationToken = default);
    bool IsValidImage(IFormFile file);
}
