namespace FitLab.Core.Dsp;

/// <summary>Runs one biquad over a stream of samples (transposed direct form II).</summary>
public sealed class BiquadFilter(BiquadCoefficients coefficients)
{
    private double _state1;
    private double _state2;

    public BiquadCoefficients Coefficients { get; } = coefficients;

    public double Process(double input)
    {
        var output = Coefficients.B0 * input + _state1;
        _state1 = FlushTiny(Coefficients.B1 * input - Coefficients.A1 * output + _state2);
        _state2 = FlushTiny(Coefficients.B2 * input - Coefficients.A2 * output);
        return output;
    }

    // During silence the state would otherwise shrink into denormal numbers, which CPUs process very slowly.
    private static double FlushTiny(double value) => Math.Abs(value) < 1e-20 ? 0 : value;
}
