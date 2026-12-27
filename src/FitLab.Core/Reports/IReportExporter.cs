namespace FitLab.Core.Reports;

public interface IReportExporter
{
    /// <exception cref="ReportExportException">The file could not be written.</exception>
    Task ExportAsync(string path, FittingReport report, CancellationToken cancellationToken = default);
}
