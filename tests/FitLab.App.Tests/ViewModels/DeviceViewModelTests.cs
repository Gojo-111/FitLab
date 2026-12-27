using FitLab.App.ViewModels;
using FitLab.Core.Device;
using FitLab.Core.HearingAid;

namespace FitLab.App.Tests.ViewModels;

public class DeviceViewModelTests
{
    private readonly TestApp _app = new();

    private DeviceViewModel Device => _app.Main.Device;

    [Fact]
    public async Task Buttons_follow_the_connection_state()
    {
        Assert.True(Device.ConnectCommand.CanExecute(null));
        Assert.False(Device.WriteCommand.CanExecute(null));

        await Device.ConnectCommand.ExecuteAsync(null);

        Assert.Equal("Connected", Device.ConnectionStatus);
        Assert.False(Device.ConnectCommand.CanExecute(null));
        Assert.True(Device.WriteCommand.CanExecute(null));

        await Device.DisconnectCommand.ExecuteAsync(null);

        Assert.Equal("Disconnected", Device.ConnectionStatus);
        Assert.False(Device.ReadCommand.CanExecute(null));
    }

    [Fact]
    public async Task A_dropped_packet_is_logged_and_the_write_is_still_verified()
    {
        _app.Main.HearingAid.Bands[0].GainDb = 20;
        await Device.ConnectCommand.ExecuteAsync(null);

        Device.InjectFaultCommand.Execute(LinkFault.Dropped);
        await Device.WriteCommand.ExecuteAsync(null);

        Assert.Contains(Device.LogEntries, entry => entry.IsWarning && entry.Message.StartsWith("Attempt 1 of 3"));
        Assert.Equal("Settings written, read back and verified.", Device.LogEntries[0].Message);
        Assert.Equal("Hearing aids match this fitting", Device.SyncStatus);
    }

    [Fact]
    public async Task Editing_after_a_write_shows_that_the_device_is_out_of_date()
    {
        await Device.ConnectCommand.ExecuteAsync(null);
        await Device.WriteCommand.ExecuteAsync(null);

        _app.Main.HearingAid.Bands[0].GainDb = 20;

        Assert.Equal("Hearing aids differ from this fitting", Device.SyncStatus);
    }

    [Fact]
    public async Task Reading_replaces_the_settings_in_the_fitting()
    {
        await Device.ConnectCommand.ExecuteAsync(null);
        _app.Main.HearingAid.Bands[0].GainDb = 20;

        await Device.ReadCommand.ExecuteAsync(null);

        Assert.Equal(HearingAidSettings.Default, _app.Workspace.Settings);
        Assert.Equal(0, _app.Main.HearingAid.Bands[0].GainDb);
    }

    [Fact]
    public async Task A_dead_link_ends_disconnected_with_an_explanation()
    {
        Device.DropPercent = 100;

        await Device.ConnectCommand.ExecuteAsync(null);

        Assert.False(Device.IsConnected);
        Assert.False(Device.IsBusy);
        Assert.StartsWith("Connecting failed", Device.LogEntries[0].Message);
    }

    [Fact]
    public async Task A_running_operation_can_be_cancelled()
    {
        Device.DropPercent = 100;
        var connecting = Device.ConnectCommand.ExecuteAsync(null);
        Assert.True(Device.CancelCommand.CanExecute(null));

        Device.CancelCommand.Execute(null);
        await connecting;

        Assert.Equal("Connecting cancelled.", Device.LogEntries[0].Message);
        Assert.True(Device.ConnectCommand.CanExecute(null));
    }
}
