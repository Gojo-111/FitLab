using System.Diagnostics;

namespace FitLab.Core.Device;

/// <summary>Connects the app to <see cref="SimulatedFirmware"/> over a link that can delay, lose or damage packets.</summary>
public sealed class SimulatedRadioLink(SimulatedFirmware firmware, Random random) : IDeviceLink
{
    private LinkFault _nextFault;

    public LinkConditions Conditions { get; set; } = LinkConditions.Good;

    /// <summary>Forces a fault on the next packet sent, whatever the random rates are.</summary>
    public void InjectFault(LinkFault fault) => _nextFault = fault;

    public async Task<byte[]> ExchangeAsync(byte[] request, CancellationToken cancellationToken)
    {
        if (await TransmitAsync(request, cancellationToken) is { } received
            && firmware.Handle(received) is { } reply
            && await TransmitAsync(reply, cancellationToken) is { } delivered)
        {
            return delivered;
        }

        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        throw new UnreachableException();
    }

    private async Task<byte[]?> TransmitAsync(byte[] packet, CancellationToken cancellationToken)
    {
        var conditions = Conditions;
        await Task.Delay(
            conditions.MinLatency + random.NextDouble() * (conditions.MaxLatency - conditions.MinLatency),
            cancellationToken);

        return PickFault(conditions) switch
        {
            LinkFault.Dropped => null,
            LinkFault.Corrupted => FlipOneBit(packet),
            _ => packet,
        };
    }

    private LinkFault PickFault(LinkConditions conditions)
    {
        if (_nextFault != LinkFault.None)
        {
            var fault = _nextFault;
            _nextFault = LinkFault.None;
            return fault;
        }

        if (random.NextDouble() < conditions.DropRate)
        {
            return LinkFault.Dropped;
        }

        return random.NextDouble() < conditions.CorruptionRate ? LinkFault.Corrupted : LinkFault.None;
    }

    private byte[] FlipOneBit(byte[] packet)
    {
        byte[] damaged = [.. packet];
        damaged[random.Next(damaged.Length)] ^= (byte)(1 << random.Next(8));
        return damaged;
    }
}
