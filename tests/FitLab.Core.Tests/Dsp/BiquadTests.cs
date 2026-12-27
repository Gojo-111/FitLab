using FitLab.Core.Dsp;

namespace FitLab.Core.Tests.Dsp;

public class BiquadTests
{
    private const double ButterworthQ = 0.70710678118654757;

    [Fact]
    public void A_1_kHz_sine_through_a_1_kHz_band_pass_keeps_its_level()
    {
        var filter = new BiquadFilter(BiquadCoefficients.BandPass(Signals.SampleRate, 1000, 1));

        var output = Signals.Sine(1000, 80).Select(sample => (float)filter.Process(sample)).ToArray();

        Assert.Equal(80, Signals.SettledLevel(output), tolerance: 0.01);
    }

    [Theory]
    [InlineData(1000, -3.01)]
    [InlineData(10, 0)]
    public void Low_pass_has_the_expected_gain(double frequencyHz, double expectedDb) =>
        Assert.Equal(
            expectedDb,
            GainDb(BiquadCoefficients.LowPass(Signals.SampleRate, 1000, ButterworthQ), frequencyHz),
            tolerance: 0.01);

    [Theory]
    [InlineData(1000, -3.01)]
    [InlineData(100, -40)]
    public void High_pass_has_the_expected_gain(double frequencyHz, double expectedDb) =>
        Assert.Equal(
            expectedDb,
            GainDb(BiquadCoefficients.HighPass(Signals.SampleRate, 1000, ButterworthQ), frequencyHz),
            tolerance: 0.05);

    [Theory]
    [InlineData(100)]
    [InlineData(1000)]
    [InlineData(15000)]
    public void All_pass_never_changes_the_level(double frequencyHz) =>
        Assert.Equal(
            0,
            GainDb(BiquadCoefficients.AllPass(Signals.SampleRate, 1000, ButterworthQ), frequencyHz),
            tolerance: 1e-9);

    [Fact]
    public void Silence_after_a_sound_decays_to_exactly_zero()
    {
        var filter = new BiquadFilter(BiquadCoefficients.LowPass(Signals.SampleRate, 1000, ButterworthQ));
        var output = filter.Process(1);

        for (var i = 0; i < Signals.SampleRate; i++)
        {
            output = filter.Process(0);
        }

        Assert.Equal(0, output);
    }

    [Fact]
    public void Frequencies_at_or_above_nyquist_are_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BiquadCoefficients.LowPass(48000, 24000, 1));

    private static double GainDb(BiquadCoefficients filter, double frequencyHz) =>
        20 * Math.Log10(filter.ResponseAt(frequencyHz, Signals.SampleRate).Magnitude);
}
