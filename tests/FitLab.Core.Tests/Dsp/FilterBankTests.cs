using System.Numerics;
using FitLab.Core.Audiology;
using FitLab.Core.Dsp;

namespace FitLab.Core.Tests.Dsp;

public class FilterBankTests
{
    [Fact]
    public void Bands_add_back_up_to_the_original_level_at_every_frequency()
    {
        var bank = new FilterBank(Signals.SampleRate);

        Assert.All(FrequencyGrid.Hz, frequency =>
        {
            var sum = Enumerable.Range(0, FilterBank.BandCount)
                .Aggregate(Complex.Zero, (total, band) => total + bank.BandResponseAt(band, frequency));
            Assert.Equal(1, sum.Magnitude, tolerance: 1e-6);
        });
    }

    [Fact]
    public void Each_test_frequency_is_loudest_in_its_own_band()
    {
        var bank = new FilterBank(Signals.SampleRate);

        for (var expected = 0; expected < FilterBank.BandCount; expected++)
        {
            var frequency = AudiometricFrequencies.Hz[expected];
            var loudest = Enumerable.Range(0, FilterBank.BandCount)
                .MaxBy(band => bank.BandResponseAt(band, frequency).Magnitude);
            Assert.Equal(expected, loudest);
        }
    }

    [Fact]
    public void Crossover_point_is_6_dB_down()
    {
        var bank = new FilterBank(Signals.SampleRate);

        var response = bank.BandResponseAt(0, FilterBank.CrossoverFrequencies[0]).Magnitude;

        Assert.Equal(0.5, response, tolerance: 1e-6);
    }

    [Fact]
    public void Splitting_a_sine_matches_the_predicted_band_response()
    {
        const int band = 2;
        var bank = new FilterBank(Signals.SampleRate);
        var bands = new double[FilterBank.BandCount];

        var output = Signals.Sine(1000, 80).Select(sample =>
        {
            bank.Split(sample, bands);
            return (float)bands[band];
        }).ToArray();

        var predicted = 80 + 20 * Math.Log10(bank.BandResponseAt(band, 1000).Magnitude);
        Assert.Equal(predicted, Signals.SettledLevel(output), tolerance: 0.01);
    }
}
