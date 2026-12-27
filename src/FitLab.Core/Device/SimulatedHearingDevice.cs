using FitLab.Core.HearingAid;

namespace FitLab.Core.Device;

/// <summary>
/// Speaks the packet protocol over a link. Each call makes a single attempt.
/// <see cref="RetryingHearingDevice"/> adds the retries.
/// </summary>
public sealed class SimulatedHearingDevice(IDeviceLink link, TimeSpan replyTimeout) : IHearingDevice
{
    private byte _sequence;

    public bool IsConnected { get; private set; }

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        await SendAsync(DeviceCommand.Hello, [], cancellationToken);
        IsConnected = true;
    }

    public async Task<HearingAidSettings> ReadSettingsAsync(CancellationToken cancellationToken = default)
    {
        RequireConnection();
        return SettingsCodec.Decode(await SendAsync(DeviceCommand.ReadSettings, [], cancellationToken));
    }

    public async Task WriteSettingsAsync(HearingAidSettings settings, CancellationToken cancellationToken = default)
    {
        RequireConnection();
        await SendAsync(DeviceCommand.WriteSettings, SettingsCodec.Encode(settings), cancellationToken);
    }

    public Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        IsConnected = false;
        return Task.CompletedTask;
    }

    private void RequireConnection()
    {
        if (!IsConnected)
        {
            throw new InvalidOperationException("Connect to the device first.");
        }
    }

    private async Task<byte[]> SendAsync(DeviceCommand command, byte[] payload, CancellationToken cancellationToken)
    {
        var request = new Packet(command, ++_sequence, payload);
        var reply = Packet.Decode(await ExchangeWithTimeoutAsync(request.Encode(), cancellationToken));
        if (reply.Command != request.Command || reply.Sequence != request.Sequence)
        {
            throw new PacketException("The reply belongs to a different request.");
        }

        return reply.Payload;
    }

    private async Task<byte[]> ExchangeWithTimeoutAsync(byte[] request, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(replyTimeout);
        try
        {
            return await link.ExchangeAsync(request, timeout.Token);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DeviceCommunicationException("No reply from the device.", exception);
        }
    }
}
