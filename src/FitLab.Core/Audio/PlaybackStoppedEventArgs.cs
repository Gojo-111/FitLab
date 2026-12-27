namespace FitLab.Core.Audio;

public sealed class PlaybackStoppedEventArgs(string? error) : EventArgs
{
    /// <summary>Null when the clip simply reached its end.</summary>
    public string? Error { get; } = error;
}
