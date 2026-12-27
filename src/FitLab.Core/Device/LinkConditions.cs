namespace FitLab.Core.Device;

/// <summary>How badly the simulated radio link behaves. Rates are probabilities per packet, from 0 to 1.</summary>
public sealed record LinkConditions(TimeSpan MinLatency, TimeSpan MaxLatency, double DropRate, double CorruptionRate)
{
    public static LinkConditions Good { get; } =
        new(TimeSpan.FromMilliseconds(40), TimeSpan.FromMilliseconds(150), DropRate: 0, CorruptionRate: 0);
}
