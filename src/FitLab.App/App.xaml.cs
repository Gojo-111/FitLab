using System.Windows;
using System.Windows.Threading;
using FitLab.App.Services;
using FitLab.App.ViewModels;
using FitLab.App.Views;
using FitLab.Audio;
using FitLab.Core.Audio;
using FitLab.Core.Device;
using FitLab.Core.Prescription;
using FitLab.Core.Reports;
using FitLab.Core.Sessions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FitLab.App;

/// <summary>Starts the app and decides which class implements each interface.</summary>
public partial class App : Application
{
    private static readonly TimeSpan DeviceReplyTimeout = TimeSpan.FromMilliseconds(800);

    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        var builder = Host.CreateApplicationBuilder();
        AddCore(builder.Services);
        AddApp(builder.Services);
        _host = builder.Build();
        _host.Services.GetRequiredService<MainWindow>().Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }

    private static void AddCore(IServiceCollection services)
    {
        // The app lists formulas in this order. The first one is the default.
        services.AddSingleton<IPrescriptionFormula, NalRFormula>();
        services.AddSingleton<IPrescriptionFormula, HalfGainFormula>();

        services.AddSingleton<ISessionStore, JsonSessionStore>();
        services.AddSingleton<IReportExporter, HtmlReportExporter>();
        services.AddSingleton<ListeningRenderer>();
        services.AddSingleton<IAudioFileReader, WavFileReader>();
        services.AddSingleton<IAudioPlayer, WasapiAudioPlayer>();

        services.AddSingleton(new SimulatedRadioLink(new SimulatedFirmware(), new Random()));
        services.AddSingleton(provider => new RetryingHearingDevice(
            new SimulatedHearingDevice(provider.GetRequiredService<SimulatedRadioLink>(), DeviceReplyTimeout),
            RetryPolicy.Default));
    }

    private static void AddApp(IServiceCollection services)
    {
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IFileLauncher, FileLauncher>();
        services.AddSingleton<IUiTimer, DispatcherUiTimer>();
        services.AddSingleton<StatusReporter>();

        services.AddSingleton<FittingWorkspace>();
        services.AddSingleton<PatientViewModel>();
        services.AddSingleton<PrescriptionViewModel>();
        services.AddSingleton<HearingAidViewModel>();
        services.AddSingleton<ListeningViewModel>();
        services.AddSingleton<DeviceViewModel>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show(
            $"Something went wrong: {e.Exception.Message}\n\nSave your work and restart FitLab.",
            "FitLab",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
    }
}
