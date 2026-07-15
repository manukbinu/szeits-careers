namespace Szeits.Application.Common.Interfaces;

public interface IPdfExportService
{
    Task<byte[]> ExportAsync<T>(string title, IReadOnlyList<string> columnHeaders, IReadOnlyList<T> rows, Func<T, IReadOnlyList<string>> rowSelector, CancellationToken cancellationToken = default);
}

public interface IExcelExportService
{
    Task<byte[]> ExportAsync<T>(string sheetName, IReadOnlyList<string> columnHeaders, IReadOnlyList<T> rows, Func<T, IReadOnlyList<object?>> rowSelector, CancellationToken cancellationToken = default);
}

public interface ICsvExportService
{
    Task<byte[]> ExportAsync<T>(IReadOnlyList<string> columnHeaders, IReadOnlyList<T> rows, Func<T, IReadOnlyList<object?>> rowSelector, CancellationToken cancellationToken = default);
}
