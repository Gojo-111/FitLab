using FitLab.Core.HearingAid;

namespace FitLab.Core.Dsp;

/// <summary>The steady-state input/output rule of one compression band.</summary>
public static class CompressionCurve
{
    /// <summary>
    /// Full gain up to the threshold. Above it, the output grows by 1/ratio dB per input dB.
    /// </summary>
    public static double GainDb(BandSettings band, double inputDbSpl)
    {
        var excess = Math.Max(0, inputDbSpl - band.CompressionThresholdDbSpl);
        return band.GainDb - excess * (1 - 1 / band.CompressionRatio);
    }
}
