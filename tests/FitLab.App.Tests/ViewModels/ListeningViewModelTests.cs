using FitLab.App.ViewModels;
using FitLab.Core.Audio;
using FitLab.Core.Audiology;

namespace FitLab.App.Tests.ViewModels;

public class ListeningViewModelTests
{
    private readonly TestApp _app = new();

    private ListeningViewModel Listening => _app.Main.Listening;

    [Fact]
    public void Playback_is_unavailable_until_something_is_loaded()
    {
        Assert.False(Listening.PlayPauseCommand.CanExecute(null));
        Assert.False(Listening.RewindCommand.CanExecute(null));
    }

    [Fact]
    public async Task Switching_mode_swaps_the_clip_and_keeps_the_position()
    {
        _app.Workspace.Audiogram = new Audiogram(EarAudiogram.Flat(50), EarAudiogram.Flat(50));
        await LoadDemoAsync();
        var original = _app.Player.Clip!;
        _app.Player.Position = 12_345;

        Listening.Mode = ListeningMode.Unaided;

        Assert.Equal(12_345, _app.Player.Position);
        Assert.Equal(original.LevelDbSpl - 50, _app.Player.Clip!.LevelDbSpl, tolerance: 0.5);
    }

    [Fact]
    public async Task Changing_a_setting_renders_again()
    {
        await LoadDemoAsync();
        Listening.Mode = ListeningMode.Processed;
        var before = _app.Player.Clip!.LevelDbSpl;

        foreach (var band in _app.Main.HearingAid.Bands)
        {
            band.GainDb = 15;
        }

        _app.Main.HearingAid.CopyToOtherEarCommand.Execute(null);
        await Listening.Rendering;

        Assert.False(Listening.IsRendering);
        Assert.True(_app.Player.Clip!.LevelDbSpl > before + 10);
    }

    [Fact]
    public async Task Play_pause_and_end_of_clip_drive_the_timer()
    {
        await LoadDemoAsync();

        Listening.PlayPauseCommand.Execute(null);
        Assert.True(Listening.IsPlaying);
        Assert.True(_app.Timer.IsRunning);

        _app.Player.Position = AudioClip.SampleRate;
        _app.Timer.Fire();
        Assert.Equal(1, Listening.PositionSeconds);

        _app.Player.ReachEnd();
        Assert.False(Listening.IsPlaying);
        Assert.False(_app.Timer.IsRunning);
        Assert.Equal(0, Listening.PositionSeconds);
    }

    [Fact]
    public async Task A_missing_sound_card_is_reported()
    {
        await LoadDemoAsync();
        _app.Player.HasDevice = false;

        Listening.PlayPauseCommand.Execute(null);

        Assert.False(Listening.IsPlaying);
        Assert.True(_app.Status.IsError);
    }

    [Fact]
    public async Task A_bad_file_is_reported_and_leaves_the_page_usable()
    {
        _app.Dialogs.Path = "bad.wav";

        await Listening.OpenRecordingCommand.ExecuteAsync(null);

        Assert.True(_app.Status.IsError);
        Assert.False(Listening.IsReady);
    }

    [Fact]
    public async Task The_room_level_sets_how_loud_the_original_is()
    {
        await LoadDemoAsync();

        Listening.InputLevelDbSpl = 75;
        await Listening.Rendering;

        Assert.Equal(75, _app.Player.Clip!.LevelDbSpl, tolerance: 0.01);
    }

    private async Task LoadDemoAsync()
    {
        Listening.UseDemoSignalCommand.Execute(null);
        await Listening.Rendering;
        Assert.True(Listening.IsReady);
    }
}
