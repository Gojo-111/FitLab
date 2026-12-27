namespace FitLab.Core.Reports;

public sealed class HtmlReportExporter : IReportExporter
{
    public async Task ExportAsync(string path, FittingReport report, CancellationToken cancellationToken = default)
    {
        try
        {
            await File.WriteAllTextAsync(path, HtmlReportWriter.Write(report), cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ReportExportException($"Could not save the report: {exception.Message}", exception);
        }
    }
}
