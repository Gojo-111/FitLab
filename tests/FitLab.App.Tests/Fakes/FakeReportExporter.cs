using FitLab.Core.Reports;

namespace FitLab.App.Tests.Fakes;

internal sealed class FakeReportExporter : IReportExporter
{
    public FittingReport? Exported { get; private set; }

    public Task ExportAsync(string path, FittingReport report, CancellationToken cancellationToken = default)
    {
        Exported = report;
        return Task.CompletedTask;
    }
}
