using System.Numerics;
using FitLab.Core.Dsp;

namespace FitLab.Core.Tests.Dsp;

public class SpectrumTests
{
    [Fact]
    public void Fft_of_an_impulse_is_flat()
    {
        var data = new Complex[8];
        data[0] = 1;

        FastFourierTransform.Forward(data);

        Assert.All(data, bin => Assert.Equal(1, bin.Magnitude, tolerance: 1e-12));
    }

    [Fact]
    public void Fft_matches_a_direct_fourier_sum()
    {
        double[] signal = [1, 2, -1, 3, 0, -2, 4, 1];
        var data = Array.ConvertAll(signal, value => new Complex(value, 0));

        FastFourierTransform.Forward(data);

        for (var k = 0; k < signal.Length; k++)
        {
            var expected = signal
                .Select((value, n) => value * Complex.FromPolarCoordinates(1, -2 * Math.PI * k * n / signal.Length))
                .Aggregate(Complex.Add);
            Assert.Equal(0, (expected - data[k]).Magnitude, tolerance: 1e-12);
        }
    }

    [Fact]
    public void Fft_length_must_be_a_power_of_two() =>
        Assert.Throws<ArgumentException>(() => FastFourierTransform.Forward(new Complex[12]));

    [Fact]
    public void A_sine_shows_up_at_its_own_frequency_and_level()
    {
        var spectrum = new SpectrumAnalyzer(Signals.SampleRate).Analyze(Signals.Sine(1000, 80), start: 1000);

        var peak = Enumerable.Range(0, spectrum.Count).MaxBy(i => spectrum[i]);
        Assert.Equal(1000, FrequencyGrid.Hz[peak], tolerance: 0.001);
        Assert.Equal(80, spectrum[peak], tolerance: 0.1);
    }

    [Fact]
    public void Reading_past_the_end_counts_as_silence()
    {
        var spectrum = new SpectrumAnalyzer(Signals.SampleRate).Analyze(Signals.Sine(1000, 80, 0.1), start: 100_000);

        Assert.All(spectrum, level => Assert.True(level < 0));
    }
}
