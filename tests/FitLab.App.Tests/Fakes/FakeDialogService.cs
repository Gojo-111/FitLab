using FitLab.App.Services;

namespace FitLab.App.Tests.Fakes;

internal sealed class FakeDialogService : IDialogService
{
    /// <summary>The path every picker returns. Null means the user cancels.</summary>
    public string? Path { get; set; }

    public bool AllowDiscard { get; set; }

    public int DiscardPrompts { get; private set; }

    public string? PickSessionToOpen() => Path;

    public string? PickSessionToSave(string suggestedName) => Path;

    public string? PickReportToSave(string suggestedName) => Path;

    public string? PickRecordingToOpen() => Path;

    public bool ConfirmDiscardChanges()
    {
        DiscardPrompts++;
        return AllowDiscard;
    }
}
