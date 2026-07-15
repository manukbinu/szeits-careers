namespace Szeits.Application.Common.Interfaces;

/// <summary>Local-disk implementation lives in Infrastructure, kept behind this abstraction so
/// storage can move to cloud (S3/Azure Blob) later without touching callers. Files are stored
/// outside any web-servable root and streamed back through an authenticated endpoint — never
/// served as static files (see plan Risk: file upload security).</summary>
public interface IFileStorageService
{
    Task<string> SaveAsync(Stream content, string fileName, string containerName, CancellationToken cancellationToken = default);
    Task<Stream> ReadAsync(string storedPath, CancellationToken cancellationToken = default);
    Task DeleteAsync(string storedPath, CancellationToken cancellationToken = default);
}
