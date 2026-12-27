using FitLab.Core.Audiology;
using FitLab.Core.Dsp;
using FitLab.Core.HearingAid;

namespace FitLab.Core.Tests.Dsp;

public class HearingAidProcessorTests
{
    private static readonly EarSettings Linear = WithAllBands(new BandSettings { CompressionRatio = 1 });

    [Theory]
    [InlineData(250)]
    [InlineData(1000)]
    [InlineData(5000)]
    public void With_no_gain_and_no_compression_the_sound_is_unchanged(double frequencyHz)
    {
        var output = new HearingAidProcessor(Linear, Signals.SampleRate).Run(Signals.Sine(frequencyHz, 65));

        Assert.Equal(65, Signals.SettledLevel(output), tolerance: 0.01);
    }

    [Fact]
    public void Equal_gain_in_every_band_raises_the_level_by_that_gain()
    {
        var settings = WithAllBands(new BandSettings { GainDb = 20, CompressionRatio = 1 });

        var output = new HearingAidProcessor(settings, Signals.SampleRate).Run(Signals.Sine(1500, 60));

        Assert.Equal(80, Signals.SettledLevel(output), tolerance: 0.01);
    }

    [Fact]
    public void No_sample_ever_exceeds_the_maximum_output()
    {
        var settings = WithAllBands(new BandSettings { GainDb = 60, CompressionRatio = 1 }).WithMaxOutput(90);

        var output = new HearingAidProcessor(settings, Signals.SampleRate).Run(Signals.Sine(1000, 80));

        Assert.True(output.Max(Math.Abs) <= SoundLevel.DbSplToAmplitude(90) + 1e-6);
        Assert.Equal(90, Signals.SettledLevel(output), tolerance: 0.2);
    }

    [Theory]
    [InlineData(500, 50)]
    [InlineData(1000, 65)]
    [InlineData(4000, 80)]
    public void Predicted_gain_matches_the_gain_measured_on_real_audio(double frequencyHz, double inputDbSpl)
    {
        var settings = new EarSettings(
            [
                .. new double[] { 5, 10, 20, 25, 25, 30, 30, 30 }
                    .Select(gain => new BandSettings { GainDb = gain, CompressionRatio = 2 }),
            ],
            maxOutputDbSpl: 100);

        var output = new HearingAidProcessor(settings, Signals.SampleRate).Run(Signals.Sine(frequencyHz, inputDbSpl));

        var predicted = new HearingAidResponse(Signals.SampleRate).GainDbAt(settings, frequencyHz, inputDbSpl);
        Assert.Equal(predicted, Signals.SettledLevel(output) - inputDbSpl, tolerance: 0.3);
    }

    [Fact]
    public void Hearing_loss_attenuates_by_the_threshold()
    {
        var simulator = new HearingLossSimulator(EarAudiogram.Flat(40), Signals.SampleRate);

        Assert.Equal(40, Signals.SettledLevel(simulator.Run(Signals.Sine(1000, 80))), tolerance: 0.01);
    }

    [Fact]
    public void A_high_frequency_loss_removes_high_sounds_and_keeps_low_ones()
    {
        var audiogram = new EarAudiogram([0, 0, 0, 20, 40, 60, 60, 60]);

        var low = new HearingLossSimulator(audiogram, Signals.SampleRate).Run(Signals.Sine(500, 70));
        var high = new HearingLossSimulator(audiogram, Signals.SampleRate).Run(Signals.Sine(6000, 70));

        Assert.Equal(70, Signals.SettledLevel(low), tolerance: 0.1);

        // Bands with less loss leak a little into 6 kHz, so slightly more than 70 - 60 dB gets through.
        Assert.InRange(Signals.SettledLevel(high), 10, 12);
    }

    private static EarSettings WithAllBands(BandSettings band) =>
        new([.. Enumerable.Repeat(band, AudiometricFrequencies.Count)], maxOutputDbSpl: 100);
}
