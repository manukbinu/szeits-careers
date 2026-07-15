using Microsoft.Extensions.Options;
using Szeits.Application.Common.Interfaces;

namespace Szeits.Infrastructure.Files;

/// <summary>Stores files on local disk outside any web-servable root. Kept behind
/// IFileStorageService so this can move to cloud storage (S3/Azure Blob) later without
/// touching any caller.</summary>
public class LocalDiskFileStorageService(IOptions<FileStorageSettings> options) : IFileStorageService
{
    private readonly string _rootPath = options.Value.RootPath;

    public async Task<string> SaveAsync(Stream content, string fileName, string containerName, CancellationToken cancellationToken = default)
    {
        var containerPath = Path.Combine(_rootPath, containerName);
        Directory.CreateDirectory(containerPath);

        var safeFileName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";
        var fullPath = Path.Combine(containerPath, safeFileName);

        await using var fileStream = File.Create(fullPath);
        await content.CopyToAsync(fileStream, cancellationToken);

        return Path.Combine(containerName, safeFileName);
    }

    public Task<Stream> ReadAsync(string storedPath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_rootPath, storedPath);
        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storedPath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_rootPath, storedPath);
        if (File.Exists(fullPath)) File.Delete(fullPath);
        return Task.CompletedTask;
    }
}
