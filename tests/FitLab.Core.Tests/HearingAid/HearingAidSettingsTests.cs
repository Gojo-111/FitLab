using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;
using FitLab.Core.Prescription;

namespace FitLab.Core.Tests.HearingAid;

public class HearingAidSettingsTests
{
    [Fact]
    public void Values_outside_the_supported_range_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BandSettings { GainDb = 61 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new BandSettings { CompressionRatio = 0.9 });
        Assert.Throws<ArgumentOutOfRangeException>(() => EarSettings.Default.WithMaxOutput(101));
    }

    [Fact]
    public void Applying_targets_sets_gain_in_device_steps_and_keeps_compression()
    {
        var before = EarSettings.Default.WithBand(1, new BandSettings { CompressionRatio = 3 });
        var targets = new GainTargets([0, 11.9, 24, 25.1, 25.65, 27.2, 28.75, 75]);

        var after = before.WithGains(targets);

        Assert.Equal([0, 12, 24, 25, 25.5, 27, 29, 60], after.Bands.Select(band => band.GainDb));
        Assert.Equal(3, after.Bands[1].CompressionRatio);
    }

    [Fact]
    public void Settings_with_the_same_values_are_equal()
    {
        var changed = HearingAidSettings.Default.With(Ear.Left, EarSettings.Default.WithMaxOutput(90));
        var changedAgain = HearingAidSettings.Default.With(Ear.Left, EarSettings.Default.WithMaxOutput(90));

        Assert.Equal(changed, changedAgain);
        Assert.NotEqual(HearingAidSettings.Default, changed);
    }

    [Theory]
    [InlineData(1.24, 1.2)]
    [InlineData(0.2, 1)]
    [InlineData(9, 4)]
    public void Snap_rounds_to_a_step_inside_the_range(double value, double expected) =>
        Assert.Equal(expected, BandSettings.RatioRange.Snap(value));
}
