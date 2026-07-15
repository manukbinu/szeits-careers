namespace Szeits.Infrastructure.Files;

public class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    /// <summary>Absolute path outside any web-servable root — files are never served as static
    /// files (see plan Risk: file upload security), only streamed via an authenticated endpoint.</summary>
    public string RootPath { get; set; } = null!;
}
