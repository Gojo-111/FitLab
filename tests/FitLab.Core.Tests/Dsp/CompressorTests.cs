using FitLab.Core.Dsp;
using FitLab.Core.HearingAid;

namespace FitLab.Core.Tests.Dsp;

public class CompressorTests
{
    private static readonly BandSettings TwoToOne = new()
    {
        GainDb = 10,
        CompressionThresholdDbSpl = 50,
        CompressionRatio = 2,
        AttackMs = 5,
        ReleaseMs = 100,
    };

    [Theory]
    [InlineData(40, 10)]
    [InlineData(50, 10)]
    [InlineData(70, 0)]
    [InlineData(80, -5)]
    public void Curve_loses_half_a_dB_of_gain_per_dB_above_threshold(double inputDbSpl, double expectedGainDb) =>
        Assert.Equal(expectedGainDb, CompressionCurve.GainDb(TwoToOne, inputDbSpl), tolerance: 1e-9);

    // 20 dB over the threshold at 2:1 leaves 10 dB over it: 50 + 10 + 10 dB gain = 70.
    [Theory]
    [InlineData(40, 50)]
    [InlineData(70, 70)]
    [InlineData(80, 75)]
    public void A_steady_sine_comes_out_at_the_level_the_curve_predicts(double inputDbSpl, double expectedDbSpl) =>
        Assert.Equal(expectedDbSpl, Signals.SettledLevel(Compress(Signals.Sine(1000, inputDbSpl))), tolerance: 0.2);

    [Fact]
    public void Ratio_of_one_is_linear()
    {
        var output = Compress(Signals.Sine(1000, 85), TwoToOne with { CompressionRatio = 1 });

        Assert.Equal(95, Signals.SettledLevel(output), tolerance: 0.01);
    }

    [Fact]
    public void Attack_covers_63_percent_of_a_step_in_the_set_time()
    {
        var detector = new LevelDetector(attackMs: 10, releaseMs: 100, Signals.SampleRate);
        var level = 0.0;

        for (var i = 0; i < Signals.SampleRate / 100; i++)
        {
            level = detector.Process(1);
        }

        Assert.Equal(1 - 1 / Math.E, level, tolerance: 0.001);
    }

    [Fact]
    public void A_longer_release_holds_the_level_for_longer()
    {
        Assert.True(LevelAfterSilence(releaseMs: 500) > 2 * LevelAfterSilence(releaseMs: 50));

        static double LevelAfterSilence(double releaseMs)
        {
            var detector = new LevelDetector(attackMs: 1, releaseMs, Signals.SampleRate);
            var level = 0.0;
            for (var i = 0; i < Signals.SampleRate / 5; i++)
            {
                level = detector.Process(i < Signals.SampleRate / 10 ? 1 : 0);
            }

            return level;
        }
    }

    private static float[] Compress(float[] input, BandSettings? settings = null)
    {
        var compressor = new Compressor(settings ?? TwoToOne, Signals.SampleRate);
        return [.. input.Select(sample => (float)compressor.Process(sample))];
    }
}
