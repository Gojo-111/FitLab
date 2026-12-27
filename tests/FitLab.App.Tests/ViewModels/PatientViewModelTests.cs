using FitLab.App.ViewModels;
using FitLab.Core.Audiology;

namespace FitLab.App.Tests.ViewModels;

public class PatientViewModelTests
{
    private readonly TestApp _app = new();

    private PatientViewModel Patient => _app.Main.Patient;

    [Fact]
    public void Editing_a_threshold_updates_the_audiogram()
    {
        Patient.Rows[2].Right = 45;

        Assert.Equal(45, _app.Workspace.Audiogram.Right.ThresholdAt(1000));
        Assert.Equal(0, _app.Workspace.Audiogram.Left.ThresholdAt(1000));
        Assert.Equal(45, Patient.AudiogramSeries[0].Values[2]);
    }

    [Fact]
    public void An_out_of_range_threshold_shows_an_error_and_is_not_stored()
    {
        Patient.Rows[0].Left = 500;

        Assert.True(Patient.Rows[0].HasErrors);
        Assert.Equal(0, _app.Workspace.Audiogram.Left.ThresholdAt(250));

        Patient.Rows[0].Left = 50;

        Assert.False(Patient.Rows[0].HasErrors);
        Assert.Equal(50, _app.Workspace.Audiogram.Left.ThresholdAt(250));
    }

    [Fact]
    public void An_example_fills_every_row()
    {
        var example = Patient.Examples[0];

        Patient.UseExampleCommand.Execute(example);

        Assert.Equal(example.Audiogram, _app.Workspace.Audiogram);
        Assert.Equal(example.Audiogram.Right.Thresholds, Patient.Rows.Select(row => row.Right));
        Assert.Equal(example.Audiogram.Left.Thresholds, Patient.Rows.Select(row => row.Left));
    }

    [Fact]
    public void Patient_details_are_stored_in_the_session()
    {
        Patient.Name = "Test Patient";
        Patient.DateOfBirth = new DateTime(1950, 2, 3);
        Patient.Notes = "Note";

        Assert.Equal(new Patient("Test Patient", new DateOnly(1950, 2, 3), "Note"), _app.Workspace.Session.Patient);
    }
}
