using FitLab.Core.HearingAid;

namespace FitLab.Core.Device;

/// <summary>
/// Adds retries with exponential backoff to any <see cref="IHearingDevice"/> (Decorator pattern).
/// Repeating a request is safe because writing the same settings twice has the same result as once.
/// </summary>
public sealed class RetryingHearingDevice(IHearingDevice inner, RetryPolicy policy) : IHearingDevice
{
    /// <summary>Raised on the caller's context when an attempt fails and another will follow.</summary>
    public event EventHandler<AttemptFailedEventArgs>? AttemptFailed;

    public bool IsConnected => inner.IsConnected;

    public Task ConnectAsync(CancellationToken cancellationToken = default) =>
        RetryAsync(inner.ConnectAsync, cancellationToken);

    public Task<HearingAidSettings> ReadSettingsAsync(CancellationToken cancellationToken = default) =>
        RetryAsync(inner.ReadSettingsAsync, cancellationToken);

    public Task WriteSettingsAsync(HearingAidSettings settings, CancellationToken cancellationToken = default) =>
        RetryAsync(token => inner.WriteSettingsAsync(settings, token), cancellationToken);

    public Task DisconnectAsync(CancellationToken cancellationToken = default) =>
        inner.DisconnectAsync(cancellationToken);

    private Task RetryAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken) =>
        RetryAsync(
            async token =>
            {
                await operation(token);
                return true;
            },
            cancellationToken);

    private async Task<T> RetryAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await operation(cancellationToken);
            }
            catch (DeviceCommunicationException exception) when (attempt < policy.MaxAttempts)
            {
                var delay = policy.DelayAfter(attempt);
                AttemptFailed?.Invoke(
                    this, new AttemptFailedEventArgs(attempt, policy.MaxAttempts, exception.Message, delay));
                await Task.Delay(delay, cancellationToken);
            }
        }
    }
}
