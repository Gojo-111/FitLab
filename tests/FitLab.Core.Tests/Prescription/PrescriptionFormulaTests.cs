using FitLab.Core.Audiology;
using FitLab.Core.Prescription;

namespace FitLab.Core.Tests.Prescription;

public class PrescriptionFormulaTests
{
    private static readonly EarAudiogram SlopingLoss = new([30, 40, 50, 60, 65, 70, 75, 80]);

    [Fact]
    public void Half_gain_is_half_of_each_threshold() =>
        AssertGains([15, 20, 25, 30, 32.5, 35, 37.5, 40], new HalfGainFormula().Calculate(SlopingLoss));

    // X = 0.05 * (40 + 50 + 60) = 7.5. At 1 kHz: 7.5 + 0.31 * 50 + 1 = 24.0.
    // At 250 Hz: 7.5 + 0.31 * 30 - 17 = -0.2, which becomes 0.
    [Fact]
    public void Nal_r_matches_hand_calculation_for_a_sloping_loss() =>
        AssertGains([0, 11.9, 24, 25.1, 25.65, 27.2, 28.75, 30.3], new NalRFormula().Calculate(SlopingLoss));

    // X = 0.05 * 180 = 9 and 0.31 * 60 = 18.6, so every gain is 27.6 + k(f).
    [Fact]
    public void Nal_r_matches_hand_calculation_for_a_flat_loss() =>
        AssertGains(
            [10.6, 19.6, 28.6, 26.6, 25.6, 25.6, 25.6, 25.6],
            new NalRFormula().Calculate(EarAudiogram.Flat(60)));

    [Theory]
    [MemberData(nameof(AllFormulas))]
    public void Better_than_normal_hearing_never_gets_negative_gain(IPrescriptionFormula formula) =>
        Assert.All(formula.Calculate(EarAudiogram.Flat(-10)).GainsDb, gain => Assert.Equal(0, gain));

    public static TheoryData<IPrescriptionFormula> AllFormulas => [new HalfGainFormula(), new NalRFormula()];

    private static void AssertGains(double[] expected, GainTargets actual) =>
        Assert.Equal(expected, actual.GainsDb, (a, b) => Math.Abs(a - b) < 1e-9);
}
