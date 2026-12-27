namespace FitLab.App.ViewModels;

/// <summary>One line in the device page's communication log.</summary>
public sealed record DeviceLogEntry(DateTime Time, string Message, bool IsWarning);
