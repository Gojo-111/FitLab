using System.Windows;
using Microsoft.Win32;

namespace FitLab.App.Services;

public sealed class DialogService : IDialogService
{
    private const string SessionFilter = "FitLab session (*.fitlab.json)|*.fitlab.json";
    private const string ReportFilter = "Web page (*.html)|*.html";
    private const string RecordingFilter = "WAV audio (*.wav)|*.wav";

    public string? PickSessionToOpen() => Pick(new OpenFileDialog { Filter = SessionFilter });

    public string? PickSessionToSave(string suggestedName) =>
        Pick(new SaveFileDialog { Filter = SessionFilter, FileName = suggestedName });

    public string? PickReportToSave(string suggestedName) =>
        Pick(new SaveFileDialog { Filter = ReportFilter, FileName = suggestedName });

    public string? PickRecordingToOpen() => Pick(new OpenFileDialog { Filter = RecordingFilter });

    public bool ConfirmDiscardChanges() =>
        MessageBox.Show(
            "This session has unsaved changes. Discard them?",
            "FitLab",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No) == MessageBoxResult.Yes;

    private static string? Pick(FileDialog dialog) => dialog.ShowDialog() == true ? dialog.FileName : null;
}
