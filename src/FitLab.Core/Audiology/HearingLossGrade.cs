namespace FitLab.Core.Audiology;

/// <summary>Describes a hearing loss from its pure-tone average, using the common clinical categories.</summary>
public static class HearingLossGrade
{
    /// <summary>Mean threshold at 500, 1000 and 2000 Hz.</summary>
    public static double PureToneAverage(EarAudiogram audiogram) =>
        (audiogram.ThresholdAt(500) + audiogram.ThresholdAt(1000) + audiogram.ThresholdAt(2000)) / 3.0;

    public static string Describe(double pureToneAverage) => pureToneAverage switch
    {
        <= 25 => "Normal",
        <= 40 => "Mild",
        <= 55 => "Moderate",
        <= 70 => "Moderately severe",
        <= 90 => "Severe",
        _ => "Profound",
    };
}
