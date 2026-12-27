namespace FitLab.Core.Device;

public sealed class AttemptFailedEventArgs(int attempt, int maxAttempts, string reason, TimeSpan retryDelay) : EventArgs
{
    public int Attempt { get; } = attempt;

    public int MaxAttempts { get; } = maxAttempts;

    public string Reason { get; } = reason;

    /// <summary>How long the device waits before the next attempt.</summary>
    public TimeSpan RetryDelay { get; } = retryDelay;
}
