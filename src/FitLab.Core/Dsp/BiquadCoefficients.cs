using System.Numerics;

namespace FitLab.Core.Dsp;

/// <summary>
/// Second-order filter coefficients, normalised so a0 = 1.
/// Formulas: Robert Bristow-Johnson, "Cookbook formulae for audio EQ biquad filter coefficients".
/// </summary>
public readonly record struct BiquadCoefficients(double B0, double B1, double B2, double A1, double A2)
{
    public static BiquadCoefficients LowPass(double sampleRate, double frequencyHz, double q)
    {
        var (cos, alpha) = Prewarp(sampleRate, frequencyHz, q);
        return Normalise((1 - cos) / 2, 1 - cos, (1 - cos) / 2, 1 + alpha, -2 * cos, 1 - alpha);
    }

    public static BiquadCoefficients HighPass(double sampleRate, double frequencyHz, double q)
    {
        var (cos, alpha) = Prewarp(sampleRate, frequencyHz, q);
        return Normalise((1 + cos) / 2, -(1 + cos), (1 + cos) / 2, 1 + alpha, -2 * cos, 1 - alpha);
    }

    /// <summary>Band-pass with 0 dB gain at the centre frequency.</summary>
    public static BiquadCoefficients BandPass(double sampleRate, double frequencyHz, double q)
    {
        var (cos, alpha) = Prewarp(sampleRate, frequencyHz, q);
        return Normalise(alpha, 0, -alpha, 1 + alpha, -2 * cos, 1 - alpha);
    }

    /// <summary>Passes every frequency at the same level and only shifts phase.</summary>
    public static BiquadCoefficients AllPass(double sampleRate, double frequencyHz, double q)
    {
        var (cos, alpha) = Prewarp(sampleRate, frequencyHz, q);
        return Normalise(1 - alpha, -2 * cos, 1 + alpha, 1 + alpha, -2 * cos, 1 - alpha);
    }

    /// <summary>The filter's complex gain for a sine at the given frequency.</summary>
    public Complex ResponseAt(double frequencyHz, double sampleRate)
    {
        var z1 = Complex.FromPolarCoordinates(1, -2 * Math.PI * frequencyHz / sampleRate);
        var z2 = z1 * z1;
        return (B0 + B1 * z1 + B2 * z2) / (1 + A1 * z1 + A2 * z2);
    }

    private static (double Cos, double Alpha) Prewarp(double sampleRate, double frequencyHz, double q)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(q);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(frequencyHz);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(frequencyHz, sampleRate / 2);

        var omega = 2 * Math.PI * frequencyHz / sampleRate;
        return (Math.Cos(omega), Math.Sin(omega) / (2 * q));
    }

    private static BiquadCoefficients Normalise(double b0, double b1, double b2, double a0, double a1, double a2) =>
        new(b0 / a0, b1 / a0, b2 / a0, a1 / a0, a2 / a0);
}
