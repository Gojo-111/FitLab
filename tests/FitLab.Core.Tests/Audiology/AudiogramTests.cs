using FitLab.Core.Audiology;

namespace FitLab.Core.Tests.Audiology;

public class AudiogramTests
{
    [Fact]
    public void ThresholdAt_returns_the_value_for_that_frequency()
    {
        var audiogram = new EarAudiogram([10, 15, 20, 35, 45, 55, 60, 65]);

        Assert.Equal(35, audiogram.ThresholdAt(2000));
        Assert.Throws<ArgumentOutOfRangeException>(() => audiogram.ThresholdAt(1500));
    }

    [Theory]
    [InlineData(-11)]
    [InlineData(121)]
    public void Thresholds_outside_the_audiometer_range_are_rejected(int threshold) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => EarAudiogram.Flat(threshold));

    [Fact]
    public void A_missing_frequency_is_rejected() =>
        Assert.Throws<ArgumentException>(() => new EarAudiogram([10, 20, 30]));

    [Fact]
    public void Audiograms_with_the_same_thresholds_are_equal()
    {
        var first = new Audiogram(EarAudiogram.Flat(20), EarAudiogram.Flat(30));
        var second = new Audiogram(EarAudiogram.Flat(20), EarAudiogram.Flat(30));

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, second.With(Ear.Left, EarAudiogram.Flat(35)));
    }

    [Theory]
    [InlineData(25, "Normal")]
    [InlineData(26, "Mild")]
    [InlineData(55, "Moderate")]
    [InlineData(70, "Moderately severe")]
    [InlineData(90, "Severe")]
    [InlineData(91, "Profound")]
    public void Hearing_loss_is_graded_by_pure_tone_average(int threshold, string expected) =>
        Assert.Equal(expected, HearingLossGrade.Describe(EarAudiogram.Flat(threshold)));

    [Fact]
    public void A_high_frequency_loss_is_not_called_normal_when_the_average_is() =>
        Assert.Equal(
            "High-frequency loss",
            HearingLossGrade.Describe(new EarAudiogram([10, 15, 20, 30, 35, 40, 45, 50])));

    [Fact]
    public void A_low_frequency_loss_is_not_called_normal_when_the_average_is() =>
        Assert.Equal(
            "Loss at some frequencies",
            HearingLossGrade.Describe(new EarAudiogram([40, 35, 10, 10, 10, 10, 10, 10])));

    [Fact]
    public void Pure_tone_average_uses_500_1000_and_2000_Hz() =>
        Assert.Equal(40, HearingLossGrade.PureToneAverage(new EarAudiogram([0, 30, 40, 50, 100, 100, 100, 100])));
}
