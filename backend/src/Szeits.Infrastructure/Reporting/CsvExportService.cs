using System.Globalization;
using CsvHelper;
using Szeits.Application.Common.Interfaces;

namespace Szeits.Infrastructure.Reporting;

public class CsvExportService : ICsvExportService
{
    public async Task<byte[]> ExportAsync<T>(
        IReadOnlyList<string> columnHeaders,
        IReadOnlyList<T> rows,
        Func<T, IReadOnlyList<object?>> rowSelector,
        CancellationToken cancellationToken = default)
    {
        using var stream = new MemoryStream();
        await using (var writer = new StreamWriter(stream, leaveOpen: true))
        await using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            foreach (var header in columnHeaders) csv.WriteField(header);
            await csv.NextRecordAsync();

            foreach (var row in rows)
            {
                foreach (var value in rowSelector(row)) csv.WriteField(value);
                await csv.NextRecordAsync();
            }
        }

        return stream.ToArray();
    }
}
