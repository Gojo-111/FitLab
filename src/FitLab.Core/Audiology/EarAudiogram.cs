using System.Collections.Immutable;

namespace FitLab.Core.Audiology;

/// <summary>Hearing thresholds in dB HL for one ear, in <see cref="AudiometricFrequencies"/> order.</summary>
public sealed record EarAudiogram
{
    public const int MinThresholdDbHl = -10;
    public const int MaxThresholdDbHl = 120;

    public EarAudiogram(ImmutableArray<int> thresholds)
    {
        if (thresholds.IsDefault || thresholds.Length != AudiometricFrequencies.Count)
        {
            throw new ArgumentException($"Expected {AudiometricFrequencies.Count} thresholds.", nameof(thresholds));
        }

        foreach (var threshold in thresholds)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(threshold, MinThresholdDbHl, nameof(thresholds));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(threshold, MaxThresholdDbHl, nameof(thresholds));
        }

        Thresholds = thresholds;
    }

    public static EarAudiogram Flat(int thresholdDbHl) =>
        new([.. Enumerable.Repeat(thresholdDbHl, AudiometricFrequencies.Count)]);

    public ImmutableArray<int> Thresholds { get; }

    public int ThresholdAt(int frequencyHz) => Thresholds[AudiometricFrequencies.IndexOf(frequencyHz)];

    public EarAudiogram WithThreshold(int index, int thresholdDbHl) => new(Thresholds.SetItem(index, thresholdDbHl));

    // ImmutableArray compares by reference, so the generated record equality would be wrong here.
    public bool Equals(EarAudiogram? other) => other is not null && Thresholds.SequenceEqual(other.Thresholds);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var threshold in Thresholds)
        {
            hash.Add(threshold);
        }

        return hash.ToHashCode();
    }
}
