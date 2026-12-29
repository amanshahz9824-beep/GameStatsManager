using GameStatsManager.Exceptions;
using GameStatsManager.Interfaces;
using GameStatsManager.Reports;

namespace GameStatsManager.Services;

public sealed class ReportService
{
    private readonly IPlayerRepository _repository;
    private readonly ReportFactory _factory;
    private readonly CsvReportExporter _exporter;
    private readonly IActionLogger _logger;

    public ReportService(IPlayerRepository repository, ReportFactory factory,
        CsvReportExporter exporter, IActionLogger logger)
    {
        _repository = repository;
        _factory = factory;
        _exporter = exporter;
        _logger = logger;
    }

    public Report Generate(ReportType type, int limit = 10)
    {
        if (limit <= 0) throw new ValidationException("Report size must be at least 1.");
        var report = _factory.Create(type).Generate(_repository.GetAll(), limit);
        _logger.Log($"REPORT {report.Name} rows={report.Rows.Count}");
        return report;
    }

    public string Export(Report report)
    {
        string path = _exporter.Export(report);
        _logger.Log($"EXPORT {Path.GetFileName(path)}");
        return path;
    }
}
