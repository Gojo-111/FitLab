using CommunityToolkit.Mvvm.ComponentModel;

namespace FitLab.App.Services;

/// <summary>The one-line message at the bottom of the window. Any view model can post to it.</summary>
public sealed partial class StatusReporter : ObservableObject
{
    [ObservableProperty]
    public partial string Message { get; private set; } = "Ready";

    [ObservableProperty]
    public partial bool IsError { get; private set; }

    public void Info(string message) => Show(message, isError: false);

    public void Error(string message) => Show(message, isError: true);

    private void Show(string message, bool isError)
    {
        IsError = isError;
        Message = message;
    }
}
