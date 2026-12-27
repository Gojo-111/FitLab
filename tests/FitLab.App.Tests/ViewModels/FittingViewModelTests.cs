using FitLab.App.ViewModels;
using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;
using FitLab.Core.Prescription;

namespace FitLab.App.Tests.ViewModels;

public class FittingViewModelTests
{
    private readonly TestApp _app = new();

    private PrescriptionViewModel Prescription => _app.Main.Prescription;

    private HearingAidViewModel HearingAid => _app.Main.HearingAid;

    [Fact]
    public void Choosing_a_formula_recalculates_the_targets()
    {
        _app.Workspace.Audiogram = new Audiogram(EarAudiogram.Flat(60), EarAudiogram.Flat(40));
        Assert.Equal(28.6, Prescription.Targets[2].RightGainDb, tolerance: 1e-9);

        Prescription.SelectedFormula = Prescription.Formulas.Single(formula => formula is HalfGainFormula);

        Assert.Equal(30, Prescription.Targets[2].RightGainDb);
        Assert.Equal(20, Prescription.Targets[2].LeftGainDb);
    }

    [Fact]
    public void Applying_the_prescription_moves_the_gain_sliders()
    {
        _app.Workspace.Audiogram = new Audiogram(EarAudiogram.Flat(60), EarAudiogram.Flat(0));

        Prescription.ApplyCommand.Execute(null);

        Assert.Equal(28.5, HearingAid.Bands[2].GainDb);
        HearingAid.SelectedEar = Ear.Left;
        Assert.Equal(1, HearingAid.Bands[2].GainDb);
    }

    [Fact]
    public void Moving_a_slider_changes_only_that_band_of_the_selected_ear()
    {
        HearingAid.IsLeftSelected = true;

        HearingAid.Bands[4].GainDb = 12.3;

        Assert.Equal(12.5, _app.Workspace.Settings.Left.Bands[4].GainDb);
        Assert.Equal(EarSettings.Default, _app.Workspace.Settings.Right);
        Assert.Equal(EarSettings.Default.Bands[3], _app.Workspace.Settings.Left.Bands[3]);
    }

    [Fact]
    public void Changing_gain_redraws_the_response()
    {
        var before = HearingAid.ResponseSeries[1].Values.Max();

        HearingAid.Bands[4].GainDb = 30;

        Assert.True(HearingAid.ResponseSeries[1].Values.Max() > before + 20);
    }

    [Fact]
    public void Copying_makes_both_ears_the_same()
    {
        HearingAid.Bands[0].CompressionRatio = 3;
        HearingAid.MaxOutputDbSpl = 85;

        HearingAid.CopyToOtherEarCommand.Execute(null);

        Assert.Equal(_app.Workspace.Settings.Right, _app.Workspace.Settings.Left);
        Assert.Equal(85, _app.Workspace.Settings.Left.MaxOutputDbSpl);
    }
}
