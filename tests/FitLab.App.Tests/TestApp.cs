using FitLab.App.Services;
using FitLab.App.Tests.Fakes;
using FitLab.App.ViewModels;
using FitLab.Core.Audio;
using FitLab.Core.Device;
using FitLab.Core.Prescription;

namespace FitLab.App.Tests;

/// <summary>All view models wired together as in the real app, with fakes at the edges.</summary>
internal sealed class TestApp
{
    public TestApp()
    {
        Workspace = new FittingWorkspace([new NalRFormula(), new HalfGainFormula()]);
        Link.Conditions = new LinkConditions(TimeSpan.Zero, TimeSpan.Zero, DropRate: 0, CorruptionRate: 0);
        var device = new RetryingHearingDevice(
            new SimulatedHearingDevice(Link, TimeSpan.FromMilliseconds(200)),
            new RetryPolicy(MaxAttempts: 3, TimeSpan.FromMilliseconds(1)));

        Main = new MainViewModel(
            Workspace,
            Status,
            new InMemorySessionStore(),
            Reports,
            Dialogs,
            Launcher,
            new PatientViewModel(Workspace),
            new PrescriptionViewModel(Workspace, Status),
            new HearingAidViewModel(Workspace, Status),
            new ListeningViewModel(Workspace, Status, Dialogs, Files, Player, Timer, new ListeningRenderer()),
            new DeviceViewModel(Workspace, device, Link));
    }

    public FittingWorkspace Workspace { get; }

    public MainViewModel Main { get; }

    public StatusReporter Status { get; } = new();

    public FakeDialogService Dialogs { get; } = new();

    public FakeFileLauncher Launcher { get; } = new();

    public FakeReportExporter Reports { get; } = new();

    public FakeAudioFileReader Files { get; } = new();

    public FakeAudioPlayer Player { get; } = new();

    public FakeUiTimer Timer { get; } = new();

    public SimulatedRadioLink Link { get; } = new(new SimulatedFirmware(), new Random(1));
}
