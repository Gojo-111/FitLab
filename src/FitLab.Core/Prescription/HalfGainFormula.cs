using FitLab.Core.Audiology;

namespace FitLab.Core.Prescription;

/// <summary>The half-gain rule: amplify by half of the hearing loss (Lybarger, 1944).</summary>
public sealed class HalfGainFormula : IPrescriptionFormula
{
    public string Id => "half-gain";

    public string DisplayName => "Half-gain rule";

    public string Description => "Gain is half the threshold at each frequency.";

    public GainTargets Calculate(EarAudiogram audiogram) =>
        new([.. audiogram.Thresholds.Select(threshold => Math.Max(0, threshold / 2.0))]);
}
