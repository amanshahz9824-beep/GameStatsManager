using System.Text;
using GameStatsManager.Exceptions;

namespace GameStatsManager.Reports;

public sealed class CsvReportExporter
{
    private readonly string _folder;

    public CsvReportExporter(string folder) => _folder = folder;

    public string Export(Report report)
    {
        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", report.Headers.Select(Escape)));
        foreach (var row in report.Rows)
            csv.AppendLine(string.Join(",", row.Select(Escape)));

        try
        {
            Directory.CreateDirectory(_folder);
            string path = Path.Combine(_folder, $"{report.Name}-{DateTime.Now:yyyyMMdd-HHmmss-fff}.csv");
            File.WriteAllText(path, csv.ToString(), Encoding.UTF8);
            return path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataStoreException($"Could not export the report: {ex.Message}", ex);
        }
    }

    public static string Escape(string value)
    {
        // Stop spreadsheet programs treating text such as "=1+1" as a formula.
        if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value;
        return value.IndexOfAny([',', '"', '\r', '\n']) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }
}
