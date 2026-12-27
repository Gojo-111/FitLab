namespace FitLab.App.Tests.ViewModels;

public class MainViewModelTests
{
    private readonly TestApp _app = new();

    [Fact]
    public async Task Saving_clears_the_unsaved_marker_and_opening_restores_the_session()
    {
        _app.Dialogs.Path = "one.fitlab.json";
        _app.Main.Patient.Name = "Test Patient";
        Assert.Equal("New session* - FitLab", _app.Main.Title);

        await _app.Main.SaveSessionCommand.ExecuteAsync(null);
        Assert.Equal("one.fitlab.json - FitLab", _app.Main.Title);

        _app.Main.NewSessionCommand.Execute(null);
        Assert.Equal("", _app.Main.Patient.Name);

        await _app.Main.OpenSessionCommand.ExecuteAsync(null);
        Assert.Equal("Test Patient", _app.Main.Patient.Name);
        Assert.False(_app.Workspace.IsDirty);
        Assert.Equal(0, _app.Dialogs.DiscardPrompts);
    }

    [Fact]
    public void Unsaved_work_is_kept_when_the_user_says_no()
    {
        _app.Main.Patient.Name = "Test Patient";

        _app.Main.NewSessionCommand.Execute(null);

        Assert.Equal(1, _app.Dialogs.DiscardPrompts);
        Assert.Equal("Test Patient", _app.Main.Patient.Name);
        Assert.False(_app.Main.ConfirmLeaveSession());
    }

    [Fact]
    public async Task Cancelling_the_save_dialog_changes_nothing()
    {
        _app.Main.Patient.Name = "Test Patient";

        await _app.Main.SaveSessionCommand.ExecuteAsync(null);

        Assert.True(_app.Workspace.IsDirty);
    }

    [Fact]
    public async Task A_file_that_cannot_be_opened_is_reported()
    {
        _app.Dialogs.Path = "missing.fitlab.json";

        await _app.Main.OpenSessionCommand.ExecuteAsync(null);

        Assert.True(_app.Status.IsError);
        Assert.Equal("Not found.", _app.Status.Message);
    }

    [Fact]
    public async Task Exporting_writes_the_current_fitting_and_opens_it()
    {
        _app.Dialogs.Path = "report.html";
        _app.Main.Patient.Name = "Test Patient";

        await _app.Main.ExportReportCommand.ExecuteAsync(null);

        Assert.Equal("Test Patient", _app.Reports.Exported!.Patient.Name);
        Assert.Equal("report.html", _app.Launcher.OpenedPath);
    }
}
