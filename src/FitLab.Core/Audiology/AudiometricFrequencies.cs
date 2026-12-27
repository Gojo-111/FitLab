using System.Collections.Immutable;

namespace FitLab.Core.Audiology;

/// <summary>The eight test frequencies used throughout FitLab, one per hearing aid band.</summary>
public static class AudiometricFrequencies
{
    public static ImmutableArray<int> Hz { get; } = [250, 500, 1000, 2000, 3000, 4000, 6000, 8000];

    public const int Count = 8;

    public static int IndexOf(int frequencyHz)
    {
        var index = Hz.IndexOf(frequencyHz);
        return index >= 0
            ? index
            : throw new ArgumentOutOfRangeException(nameof(frequencyHz), frequencyHz, "Not an audiometric frequency.");
    }
}
