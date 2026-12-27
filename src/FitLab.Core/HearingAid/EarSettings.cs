using System.Collections.Immutable;
using FitLab.Core.Audiology;
using FitLab.Core.Prescription;

namespace FitLab.Core.HearingAid;

/// <summary>Everything programmed into the hearing aid on one ear.</summary>
public sealed record EarSettings
{
    public static ParameterRange MaxOutputRange { get; } = new(70, 100, 1);

    public EarSettings(ImmutableArray<BandSettings> bands, double maxOutputDbSpl)
    {
        if (bands.IsDefault || bands.Length != AudiometricFrequencies.Count)
        {
            throw new ArgumentException($"Expected {AudiometricFrequencies.Count} bands.", nameof(bands));
        }

        Bands = bands;
        MaxOutputDbSpl = MaxOutputRange.Require(maxOutputDbSpl, nameof(maxOutputDbSpl));
    }

    public static EarSettings Default { get; } =
        new([.. Enumerable.Repeat(new BandSettings(), AudiometricFrequencies.Count)], maxOutputDbSpl: 95);

    public ImmutableArray<BandSettings> Bands { get; }

    /// <summary>Maximum power output (MPO): the level the limiter never lets the output exceed.</summary>
    public double MaxOutputDbSpl { get; }

    public EarSettings WithBand(int index, BandSettings band) => new(Bands.SetItem(index, band), MaxOutputDbSpl);

    public EarSettings WithMaxOutput(double maxOutputDbSpl) => new(Bands, maxOutputDbSpl);

    /// <summary>Sets every band's gain to its target and leaves the compression settings alone.</summary>
    public EarSettings WithGains(GainTargets targets) =>
        new(
            [.. Bands.Zip(targets.GainsDb, (band, gain) => band with { GainDb = BandSettings.GainRange.Snap(gain) })],
            MaxOutputDbSpl);

    // ImmutableArray compares by reference, so the generated record equality would be wrong here.
    public bool Equals(EarSettings? other) =>
        other is not null && MaxOutputDbSpl.Equals(other.MaxOutputDbSpl) && Bands.SequenceEqual(other.Bands);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(MaxOutputDbSpl);
        foreach (var band in Bands)
        {
            hash.Add(band);
        }

        return hash.ToHashCode();
    }
}
