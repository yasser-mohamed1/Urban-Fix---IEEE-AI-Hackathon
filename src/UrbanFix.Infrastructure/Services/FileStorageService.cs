using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UrbanFix.Application.Interfaces;
using UrbanFix.Infrastructure.Options;

namespace UrbanFix.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly FileStorageOptions _options;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<FileStorageService> _logger;

    public FileStorageService(
        IOptions<FileStorageOptions> options,
        IWebHostEnvironment env,
        ILogger<FileStorageService> logger)
    {
        _options = options.Value;
        _env = env;
        _logger = logger;
    }

    public async Task<string> SaveFileAsync(IFormFile file, string subFolder, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException("File is empty.");

        if (file.Length > _options.MaxFileSizeBytes)
            throw new ArgumentException($"File exceeds maximum size of {_options.MaxFileSizeBytes / (1024 * 1024)} MB.");

        if (!IsValidImage(file))
            throw new ArgumentException("Invalid file type. Allowed: " + string.Join(", ", _options.AllowedImageExtensions));

        var uploadsPath = Path.Combine(_env.WebRootPath, _options.UploadPath, subFolder);
        Directory.CreateDirectory(uploadsPath);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsPath, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        var relativePath = $"/{_options.UploadPath}/{subFolder}/{fileName}";
        _logger.LogInformation("File saved: {Path}", relativePath);

        return relativePath;
    }

    public Task DeleteFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return Task.CompletedTask;

        var fullPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("File deleted: {Path}", filePath);
        }

        return Task.CompletedTask;
    }

    public bool IsValidImage(IFormFile file)
    {
        if (file is null || file.Length == 0) return false;
        if (file.Length > _options.MaxFileSizeBytes) return false;

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return _options.AllowedImageExtensions.Contains(extension);
    }
}
