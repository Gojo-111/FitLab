using FitLab.Core.Audiology;
using FitLab.Core.Device;
using FitLab.Core.HearingAid;

namespace FitLab.Core.Tests.Device;

public class HearingDeviceTests
{
    private static readonly LinkConditions Instant = new(TimeSpan.Zero, TimeSpan.Zero, DropRate: 0, CorruptionRate: 0);

    private static readonly HearingAidSettings NewSettings =
        HearingAidSettings.Default.With(Ear.Right, EarSettings.Default.WithMaxOutput(80));

    private readonly SimulatedRadioLink _link = new(new SimulatedFirmware(), new Random(1)) { Conditions = Instant };
    private readonly List<AttemptFailedEventArgs> _failures = [];

    [Fact]
    public async Task Written_settings_can_be_read_back_after_reconnecting()
    {
        var token = TestContext.Current.CancellationToken;
        var device = CreateDevice();

        await device.ConnectAsync(token);
        await device.WriteSettingsAsync(NewSettings, token);
        await device.DisconnectAsync(token);
        await device.ConnectAsync(token);

        Assert.Equal(NewSettings, await device.ReadSettingsAsync(token));
        Assert.Empty(_failures);
    }

    [Theory]
    [InlineData(LinkFault.Dropped)]
    [InlineData(LinkFault.Corrupted)]
    public async Task One_bad_packet_is_retried_and_the_write_still_succeeds(LinkFault fault)
    {
        var token = TestContext.Current.CancellationToken;
        var device = CreateDevice();
        await device.ConnectAsync(token);

        _link.InjectFault(fault);
        await device.WriteSettingsAsync(NewSettings, token);

        Assert.Equal(NewSettings, await device.ReadSettingsAsync(token));
        Assert.Equal(1, Assert.Single(_failures).Attempt);
    }

    [Fact]
    public async Task A_dead_link_fails_after_the_last_attempt()
    {
        _link.Conditions = Instant with { DropRate = 1 };
        var device = CreateDevice();

        await Assert.ThrowsAsync<DeviceCommunicationException>(
            () => device.ConnectAsync(TestContext.Current.CancellationToken));

        Assert.False(device.IsConnected);
        Assert.Equal([1, 2], _failures.Select(failure => failure.Attempt));
    }

    [Fact]
    public async Task A_damaged_reply_is_reported_as_a_checksum_failure()
    {
        var device = new SimulatedHearingDevice(new DamagedReplyLink(), TimeSpan.FromSeconds(5));

        var exception = await Assert.ThrowsAsync<PacketException>(
            () => device.ConnectAsync(TestContext.Current.CancellationToken));

        Assert.Equal("Checksum mismatch.", exception.Message);
    }

    [Fact]
    public async Task Cancelling_stops_at_once_without_retrying()
    {
        _link.Conditions = Instant with { DropRate = 1 };
        var device = new RetryingHearingDevice(
            new SimulatedHearingDevice(_link, TimeSpan.FromMinutes(1)), RetryPolicy.Default);
        device.AttemptFailed += (_, failure) => _failures.Add(failure);
        using var cancellation = new CancellationTokenSource();

        var connecting = device.ConnectAsync(cancellation.Token);
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => connecting);
        Assert.Empty(_failures);
    }

    [Fact]
    public async Task Using_the_device_before_connecting_is_an_error() =>
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateDevice().ReadSettingsAsync(TestContext.Current.CancellationToken));

    [Fact]
    public void Backoff_doubles_after_every_failure()
    {
        var policy = new RetryPolicy(4, TimeSpan.FromMilliseconds(250));

        Assert.Equal([250, 500, 1000], Enumerable.Range(1, 3).Select(i => policy.DelayAfter(i).TotalMilliseconds));
    }

    private RetryingHearingDevice CreateDevice()
    {
        var device = new RetryingHearingDevice(
            new SimulatedHearingDevice(_link, TimeSpan.FromMilliseconds(200)),
            new RetryPolicy(MaxAttempts: 3, TimeSpan.FromMilliseconds(1)));
        device.AttemptFailed += (_, failure) => _failures.Add(failure);
        return device;
    }

    private sealed class DamagedReplyLink : IDeviceLink
    {
        public Task<byte[]> ExchangeAsync(byte[] request, CancellationToken cancellationToken)
        {
            request[^1] ^= 0xFF;
            return Task.FromResult(request);
        }
    }
}
