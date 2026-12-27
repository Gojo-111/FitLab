namespace FitLab.Core.Dsp;

/// <summary>Sixth-octave frequencies from about 100 Hz to 10 kHz, used for every plotted curve.</summary>
public static class FrequencyGrid
{
    public const int PointsPerOctave = 6;

    public static IReadOnlyList<double> Hz { get; } =
        [.. Enumerable.Range(-20, 41).Select(step => 1000 * Math.Pow(2, step / (double)PointsPerOctave))];
}
