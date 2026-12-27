namespace FitLab.Core.Reports;

public sealed class ReportExportException(string message, Exception? innerException = null)
    : Exception(message, innerException);
