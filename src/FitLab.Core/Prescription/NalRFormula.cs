using System.Collections.Immutable;
using FitLab.Core.Audiology;

namespace FitLab.Core.Prescription;

/// <summary>
/// NAL-R linear prescription.
/// Source: Byrne, D. and Dillon, H. (1986). "The National Acoustic Laboratories' (NAL) new procedure
/// for selecting the gain and frequency response of a hearing aid." Ear and Hearing 7(4), 257-265.
/// <code>
/// X     = 0.05 * (HTL500 + HTL1000 + HTL2000)
/// IG(f) = X + 0.31 * HTL(f) + k(f)
/// </code>
/// </summary>
public sealed class NalRFormula : IPrescriptionFormula
{
    private const double ThreeFrequencySumFactor = 0.05;
    private const double ThresholdFactor = 0.31;

    // The published table ends at 6 kHz. FitLab reuses the 6 kHz constant at 8 kHz.
    private static readonly ImmutableArray<(int FrequencyHz, double K)> Constants =
    [
        (250, -17),
        (500, -8),
        (1000, 1),
        (2000, -1),
        (3000, -2),
        (4000, -2),
        (6000, -2),
        (8000, -2),
    ];

    public string Id => "nal-r";

    public string DisplayName => "NAL-R";

    public string Description =>
        "Byrne & Dillon (1986). Aims to make all speech frequencies equally loud. 8 kHz is an extrapolation.";

    public GainTargets Calculate(EarAudiogram audiogram)
    {
        var x = ThreeFrequencySumFactor
            * (audiogram.ThresholdAt(500) + audiogram.ThresholdAt(1000) + audiogram.ThresholdAt(2000));

        return new GainTargets(
        [
            .. Constants.Select(constant =>
                Math.Max(0, x + ThresholdFactor * audiogram.ThresholdAt(constant.FrequencyHz) + constant.K)),
        ]);
    }
}
