namespace FitLab.App.Services;

/// <summary>Questions only the user can answer. Every picker returns null when cancelled.</summary>
public interface IDialogService
{
    string? PickSessionToOpen();

    string? PickSessionToSave(string suggestedName);

    string? PickReportToSave(string suggestedName);

    string? PickRecordingToOpen();

    bool ConfirmDiscardChanges();
}
