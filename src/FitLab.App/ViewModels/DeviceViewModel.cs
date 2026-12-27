using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitLab.Core.Device;
using FitLab.Core.HearingAid;

namespace FitLab.App.ViewModels;

/// <summary>Connects to the simulated hearing aid, programs it, and controls how unreliable its link is.</summary>
public sealed partial class DeviceViewModel : ObservableObject
{
    private readonly FittingWorkspace _workspace;
    private readonly RetryingHearingDevice _device;
    private readonly SimulatedRadioLink _link;
    private CancellationTokenSource? _operation;
    private HearingAidSettings? _programmed;

    public DeviceViewModel(FittingWorkspace workspace, RetryingHearingDevice device, SimulatedRadioLink link)
    {
        _workspace = workspace;
        _device = device;
        _link = link;
        _device.AttemptFailed += (_, e) => Log(
            $"Attempt {e.Attempt} of {e.MaxAttempts} failed: {e.Reason} Retrying in {e.RetryDelay.TotalMilliseconds:0} ms.",
            isWarning: true);
        _workspace.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(FittingWorkspace.Settings))
            {
                OnPropertyChanged(nameof(SyncStatus));
            }
        };
    }

    public ObservableCollection<DeviceLogEntry> LogEntries { get; } = [];

    /// <summary>What the device is doing right now, or null when idle.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConnectionStatus), nameof(IsBusy))]
    [NotifyCanExecuteChangedFor(
        nameof(ConnectCommand),
        nameof(DisconnectCommand),
        nameof(ReadCommand),
        nameof(WriteCommand),
        nameof(CancelCommand))]
    public partial string? Activity { get; private set; }

    public bool IsBusy => Activity is not null;

    public bool IsConnected => _device.IsConnected;

    public string ConnectionStatus => Activity ?? (IsConnected ? "Connected" : "Disconnected");

    public string SyncStatus => _programmed switch
    {
        null => "Not read yet",
        _ when _programmed == _workspace.Settings => "Hearing aids match this fitting",
        _ => "Hearing aids differ from this fitting",
    };

    public double DropPercent
    {
        get => _link.Conditions.DropRate * 100;
        set => ChangeConditions(_link.Conditions with { DropRate = value / 100 });
    }

    public double CorruptionPercent
    {
        get => _link.Conditions.CorruptionRate * 100;
        set => ChangeConditions(_link.Conditions with { CorruptionRate = value / 100 });
    }

    public double MaxLatencyMs
    {
        get => _link.Conditions.MaxLatency.TotalMilliseconds;
        set => ChangeConditions(_link.Conditions with { MaxLatency = TimeSpan.FromMilliseconds(value) });
    }

    private bool CanConnect => !IsBusy && !IsConnected;

    private bool CanUseDevice => !IsBusy && IsConnected;

    [RelayCommand(CanExecute = nameof(CanConnect))]
    private Task ConnectAsync() => RunAsync("Connecting", async token =>
    {
        await _device.ConnectAsync(token);
        Log("Connected.");
    });

    [RelayCommand(CanExecute = nameof(CanUseDevice))]
    private Task DisconnectAsync() => RunAsync("Disconnecting", async token =>
    {
        await _device.DisconnectAsync(token);
        SetProgrammed(null);
        Log("Disconnected.");
    });

    [RelayCommand(CanExecute = nameof(CanUseDevice))]
    private Task ReadAsync() => RunAsync("Reading settings", async token =>
    {
        var settings = await _device.ReadSettingsAsync(token);
        _workspace.Settings = settings;
        SetProgrammed(settings);
        Log("Settings read from the hearing aids into this fitting.");
    });

    [RelayCommand(CanExecute = nameof(CanUseDevice))]
    private Task WriteAsync() => RunAsync("Writing settings", async token =>
    {
        var settings = _workspace.Settings;
        await _device.WriteSettingsAsync(settings, token);
        var stored = await _device.ReadSettingsAsync(token);
        SetProgrammed(stored);
        Log(
            stored == settings
                ? "Settings written, read back and verified."
                : "The hearing aids stored different settings than were sent.",
            isWarning: stored != settings);
    });

    [RelayCommand(CanExecute = nameof(IsBusy))]
    private void Cancel() => _operation?.Cancel();

    [RelayCommand]
    private void InjectFault(LinkFault fault)
    {
        _link.InjectFault(fault);
        Log($"The next packet will be {fault.ToString().ToLowerInvariant()}.");
    }

    private async Task RunAsync(string activity, Func<CancellationToken, Task> operation)
    {
        using var cancellation = new CancellationTokenSource();
        _operation = cancellation;
        Activity = activity;
        Log($"{activity}...");
        try
        {
            await operation(cancellation.Token);
        }
        catch (DeviceCommunicationException exception)
        {
            Log($"{activity} failed: {exception.Message}", isWarning: true);
        }
        catch (OperationCanceledException)
        {
            Log($"{activity} cancelled.", isWarning: true);
        }
        finally
        {
            _operation = null;
            Activity = null;
            OnPropertyChanged(nameof(IsConnected));
        }
    }

    private void ChangeConditions(LinkConditions conditions)
    {
        _link.Conditions = conditions;
        OnPropertyChanged(string.Empty);
    }

    private void SetProgrammed(HearingAidSettings? settings)
    {
        _programmed = settings;
        OnPropertyChanged(nameof(SyncStatus));
    }

    private void Log(string message, bool isWarning = false) =>
        LogEntries.Insert(0, new DeviceLogEntry(DateTime.Now, message, isWarning));
}
