namespace FitLab.Core.Dsp;

/// <summary>
/// Converts between digital sample amplitude and simulated sound pressure level.
/// FitLab defines a full-scale sine (amplitude 1.0) as 100 dB SPL.
/// </summary>
public static class SoundLevel
{
    public const double FullScaleDbSpl = 100;

    /// <summary>Floor for level measurements, at -80 dB SPL. Keeps logarithms finite.</summary>
    public const double SilenceAmplitude = 1e-9;

    public static double DbToRatio(double db) => Math.Pow(10, db / 20);

    public static double DbSplToAmplitude(double dbSpl) => DbToRatio(dbSpl - FullScaleDbSpl);

    public static double AmplitudeToDbSpl(double amplitude) =>
        FullScaleDbSpl + 20 * Math.Log10(Math.Max(amplitude, SilenceAmplitude));

    /// <summary>Level of the sine wave that carries the same power as the given mean square.</summary>
    public static double MeanSquareToDbSpl(double meanSquare) => AmplitudeToDbSpl(Math.Sqrt(2 * meanSquare));
}
