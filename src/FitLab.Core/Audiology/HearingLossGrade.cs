namespace FitLab.Core.Audiology;

/// <summary>Describes a hearing loss from its pure-tone average, using the common clinical categories.</summary>
public static class HearingLossGrade
{
    private const int NormalLimitDbHl = 25;
    private const int LowestHighFrequencyHz = 2000;

    /// <summary>Mean threshold at 500, 1000 and 2000 Hz.</summary>
    public static double PureToneAverage(EarAudiogram audiogram) =>
        (audiogram.ThresholdAt(500) + audiogram.ThresholdAt(1000) + audiogram.ThresholdAt(2000)) / 3.0;

    public static string Describe(EarAudiogram audiogram) => PureToneAverage(audiogram) switch
    {
        <= NormalLimitDbHl => DescribeNormalAverage(audiogram),
        <= 40 => "Mild",
        <= 55 => "Moderate",
        <= 70 => "Moderately severe",
        <= 90 => "Severe",
        _ => "Profound",
    };

    /// <summary>A normal average can hide a loss at frequencies the average leaves out or smooths over.</summary>
    private static string DescribeNormalAverage(EarAudiogram audiogram)
    {
        var affected = AudiometricFrequencies.Hz.Where(hz => audiogram.ThresholdAt(hz) > NormalLimitDbHl).ToArray();
        if (affected.Length == 0)
        {
            return "Normal";
        }

        return affected.All(hz => hz >= LowestHighFrequencyHz)
            ? "High-frequency loss"
            : "Loss at some frequencies";
    }
}
