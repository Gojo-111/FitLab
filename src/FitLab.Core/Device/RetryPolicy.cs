namespace FitLab.Core.Device;

/// <summary>How often to try, and how long to wait in between. The wait doubles after every failure.</summary>
public sealed record RetryPolicy(int MaxAttempts, TimeSpan InitialDelay)
{
    public static RetryPolicy Default { get; } = new(MaxAttempts: 4, TimeSpan.FromMilliseconds(250));

    /// <summary>The wait after the given failed attempt, counting from 1.</summary>
    public TimeSpan DelayAfter(int failedAttempt) => InitialDelay * Math.Pow(2, failedAttempt - 1);
}
