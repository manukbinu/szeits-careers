using ClosedXML.Excel;
using Szeits.Application.Common.Interfaces;

namespace Szeits.Infrastructure.Reporting;

public class ExcelExportService : IExcelExportService
{
    public Task<byte[]> ExportAsync<T>(
        string sheetName,
        IReadOnlyList<string> columnHeaders,
        IReadOnlyList<T> rows,
        Func<T, IReadOnlyList<object?>> rowSelector,
        CancellationToken cancellationToken = default)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(sheetName);

        for (var col = 0; col < columnHeaders.Count; col++)
        {
            worksheet.Cell(1, col + 1).Value = columnHeaders[col];
            worksheet.Cell(1, col + 1).Style.Font.Bold = true;
        }

        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var values = rowSelector(rows[rowIndex]);
            for (var col = 0; col < values.Count; col++)
            {
                var cell = worksheet.Cell(rowIndex + 2, col + 1);
                SetCellValue(cell, values[col]);
            }
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return Task.FromResult(stream.ToArray());
    }

    private static void SetCellValue(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null: cell.Value = string.Empty; break;
            case DateTime dt: cell.Value = dt; break;
            case DateOnly d: cell.Value = d.ToDateTime(TimeOnly.MinValue); break;
            case int or long or decimal or double: cell.Value = Convert.ToDouble(value); break;
            case bool b: cell.Value = b; break;
            default: cell.Value = value.ToString(); break;
        }
    }
}
