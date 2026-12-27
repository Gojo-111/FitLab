using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitLab.App.Services;
using FitLab.Core;
using FitLab.Core.Reports;
using FitLab.Core.Sessions;

namespace FitLab.App.ViewModels;

/// <summary>The window: its pages, and the file commands that act on the whole session.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly FittingWorkspace _workspace;
    private readonly ISessionStore _sessions;
    private readonly IReportExporter _reports;
    private readonly IDialogService _dialogs;
    private readonly IFileLauncher _launcher;

    public MainViewModel(
        FittingWorkspace workspace,
        StatusReporter status,
        ISessionStore sessions,
        IReportExporter reports,
        IDialogService dialogs,
        IFileLauncher launcher,
        PatientViewModel patient,
        PrescriptionViewModel prescription,
        HearingAidViewModel hearingAid,
        ListeningViewModel listening,
        DeviceViewModel device)
    {
        _workspace = workspace;
        _sessions = sessions;
        _reports = reports;
        _dialogs = dialogs;
        _launcher = launcher;
        Status = status;
        Patient = patient;
        Prescription = prescription;
        HearingAid = hearingAid;
        Listening = listening;
        Device = device;
        _workspace.PropertyChanged += (_, _) => OnPropertyChanged(nameof(Title));
    }

    public StatusReporter Status { get; }

    public PatientViewModel Patient { get; }

    public PrescriptionViewModel Prescription { get; }

    public HearingAidViewModel HearingAid { get; }

    public ListeningViewModel Listening { get; }

    public DeviceViewModel Device { get; }

    public string DisclaimerText => Disclaimer.Text;

    public string Title
    {
        get
        {
            var name = _workspace.FilePath is { } path ? Path.GetFileName(path) : "New session";
            return $"{name}{(_workspace.IsDirty ? "*" : "")} - FitLab";
        }
    }

    [ObservableProperty]
    public partial int SelectedPage { get; set; }

    /// <summary>True when there is nothing to lose, or the user agrees to lose it.</summary>
    public bool ConfirmLeaveSession() => !_workspace.IsDirty || _dialogs.ConfirmDiscardChanges();

    [RelayCommand]
    private void ShowPage(int page) => SelectedPage = page;

    [RelayCommand]
    private void NewSession()
    {
        if (ConfirmLeaveSession())
        {
            _workspace.Reset();
            SelectedPage = 0;
            Status.Info("New session started.");
        }
    }

    [RelayCommand]
    private async Task OpenSessionAsync(CancellationToken cancellationToken)
    {
        if (!ConfirmLeaveSession() || _dialogs.PickSessionToOpen() is not { } path)
        {
            return;
        }

        try
        {
            _workspace.Replace(await _sessions.LoadAsync(path, cancellationToken), path);
            Status.Info($"Opened {Path.GetFileName(path)}.");
        }
        catch (SessionStoreException exception)
        {
            Status.Error(exception.Message);
        }
    }

    [RelayCommand]
    private Task SaveSessionAsync(CancellationToken cancellationToken) =>
        SaveToAsync(_workspace.FilePath ?? PickSavePath(), cancellationToken);

    [RelayCommand]
    private Task SaveSessionAsAsync(CancellationToken cancellationToken) =>
        SaveToAsync(PickSavePath(), cancellationToken);

    [RelayCommand]
    private async Task ExportReportAsync(CancellationToken cancellationToken)
    {
        if (_dialogs.PickReportToSave($"{SuggestedFileName} report") is not { } path)
        {
            return;
        }

        var report = new FittingReport(
            _workspace.Patient,
            _workspace.Audiogram,
            _workspace.Formula,
            _workspace.Settings,
            DateOnly.FromDateTime(DateTime.Now));
        try
        {
            await _reports.ExportAsync(path, report, cancellationToken);
            Status.Info($"Report saved to {path}.");
            _launcher.Open(path);
        }
        catch (ReportExportException exception)
        {
            Status.Error(exception.Message);
        }
    }

    private string SuggestedFileName
    {
        get
        {
            var name = string.Concat(_workspace.Patient.Name.Split(Path.GetInvalidFileNameChars())).Trim();
            return name.Length > 0 ? name : "Fitting";
        }
    }

    private string? PickSavePath() => _dialogs.PickSessionToSave(SuggestedFileName);

    private async Task SaveToAsync(string? path, CancellationToken cancellationToken)
    {
        if (path is null)
        {
            return;
        }

        var session = _workspace.Session;
        try
        {
            await _sessions.SaveAsync(path, session, cancellationToken);
            _workspace.MarkSaved(session, path);
            Status.Info($"Saved {Path.GetFileName(path)}.");
        }
        catch (SessionStoreException exception)
        {
            Status.Error(exception.Message);
        }
    }
}
