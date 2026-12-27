using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitLab.App.Services;
using FitLab.Core.Audio;
using FitLab.Core.Dsp;

namespace FitLab.App.ViewModels;

/// <summary>Plays a recording as each kind of listener hears it, and shows its live spectrum.</summary>
public sealed partial class ListeningViewModel : ObservableObject
{
    /// <summary>How long settings must stay unchanged before rendering, so dragging a slider renders once.</summary>
    private static readonly TimeSpan RenderDelay = TimeSpan.FromMilliseconds(150);

    private readonly FittingWorkspace _workspace;
    private readonly StatusReporter _status;
    private readonly IDialogService _dialogs;
    private readonly IAudioFileReader _fileReader;
    private readonly IAudioPlayer _player;
    private readonly IUiTimer _timer;
    private readonly ListeningRenderer _renderer;
    private readonly SpectrumAnalyzer _spectrum = new(AudioClip.SampleRate);

    private AudioClip? _recording;
    private ListeningClips? _clips;
    private CancellationTokenSource _renderCancellation = new();

    public ListeningViewModel(
        FittingWorkspace workspace,
        StatusReporter status,
        IDialogService dialogs,
        IAudioFileReader fileReader,
        IAudioPlayer player,
        IUiTimer timer,
        ListeningRenderer renderer)
    {
        _workspace = workspace;
        _status = status;
        _dialogs = dialogs;
        _fileReader = fileReader;
        _player = player;
        _timer = timer;
        _renderer = renderer;

        _player.Stopped += OnPlayerStopped;
        _timer.Tick += (_, _) => RefreshPosition();
        _workspace.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(FittingWorkspace.Settings) or nameof(FittingWorkspace.Audiogram))
            {
                StartRendering();
            }
        };
    }

    /// <summary>The render in progress, or the last one. Lets tests wait for it.</summary>
    public Task Rendering { get; private set; } = Task.CompletedTask;

    [ObservableProperty]
    public partial string RecordingName { get; private set; } = "No recording loaded";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PlayPauseCommand), nameof(RewindCommand))]
    public partial bool IsReady { get; private set; }

    [ObservableProperty]
    public partial bool IsRendering { get; private set; }

    [ObservableProperty]
    public partial bool IsPlaying { get; private set; }

    [ObservableProperty]
    public partial ListeningMode Mode { get; set; } = ListeningMode.Original;

    /// <summary>How loud the recording is in the room, before the hearing aid.</summary>
    [ObservableProperty]
    public partial double InputLevelDbSpl { get; set; } = 65;

    [ObservableProperty]
    public partial IReadOnlyList<ChartSeries> SpectrumSeries { get; private set; } = [];

    public double DurationSeconds => _clips?.Original.Duration.TotalSeconds ?? 0;

    public double PositionSeconds
    {
        get => (double)_player.Position / AudioClip.SampleRate;
        set
        {
            _player.Position = (int)(value * AudioClip.SampleRate);
            RefreshPosition();
        }
    }

    partial void OnModeChanged(ListeningMode value)
    {
        if (_clips is not null)
        {
            _player.SetClip(_clips[value]);
            RefreshPosition();
        }
    }

    partial void OnInputLevelDbSplChanged(double value) => StartRendering();

    [RelayCommand]
    private async Task OpenRecordingAsync(CancellationToken cancellationToken)
    {
        if (_dialogs.PickRecordingToOpen() is not { } path)
        {
            return;
        }

        try
        {
            UseRecording(await _fileReader.ReadAsync(path, cancellationToken), Path.GetFileName(path));
        }
        catch (AudioFileException exception)
        {
            _status.Error(exception.Message);
        }
    }

    [RelayCommand]
    private void UseDemoSignal() => UseRecording(DemoSignal.Create(), "Built-in demo signal (synthetic speech sounds)");

    [RelayCommand(CanExecute = nameof(IsReady))]
    private void PlayPause()
    {
        if (IsPlaying)
        {
            _player.Pause();
            SetPlaying(false);
            return;
        }

        try
        {
            _player.Play();
            SetPlaying(true);
        }
        catch (AudioDeviceException exception)
        {
            _status.Error(exception.Message);
        }
    }

    [RelayCommand(CanExecute = nameof(IsReady))]
    private void Rewind() => PositionSeconds = 0;

    private void UseRecording(AudioClip recording, string name)
    {
        if (IsPlaying)
        {
            PlayPause();
        }

        _recording = recording;
        RecordingName = name;
        IsReady = false;
        StartRendering();
    }

    private void StartRendering()
    {
        _renderCancellation.Cancel();
        _renderCancellation = new CancellationTokenSource();
        Rendering = RenderAsync(_renderCancellation.Token);
    }

    private async Task RenderAsync(CancellationToken cancellationToken)
    {
        if (_recording is not { } recording)
        {
            return;
        }

        IsRendering = true;
        try
        {
            await Task.Delay(RenderDelay, cancellationToken);
            var clips = await _renderer.RenderAsync(
                recording.AtLevel(InputLevelDbSpl), _workspace.Audiogram, _workspace.Settings, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            ShowClips(clips);
            IsRendering = false;
        }
        catch (OperationCanceledException)
        {
            // A newer render has replaced this one and now owns IsRendering.
        }
    }

    private void ShowClips(ListeningClips clips)
    {
        _clips = clips;
        _player.SetClip(clips[Mode]);
        IsReady = true;
        OnPropertyChanged(nameof(DurationSeconds));
        RefreshPosition();
    }

    private void OnPlayerStopped(object? sender, PlaybackStoppedEventArgs e)
    {
        SetPlaying(false);
        _player.Position = 0;
        RefreshPosition();
        if (e.Error is not null)
        {
            _status.Error($"Playback stopped: {e.Error}");
        }
    }

    private void SetPlaying(bool isPlaying)
    {
        IsPlaying = isPlaying;
        if (isPlaying)
        {
            _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }

    private void RefreshPosition()
    {
        OnPropertyChanged(nameof(PositionSeconds));
        if (_clips is null)
        {
            return;
        }

        // Louder ear only: one curve per sound keeps the live plot readable.
        SpectrumSeries =
        [
            CreateSpectrum("Original", SeriesKind.ReferenceSpectrum, _clips.Original),
            CreateSpectrum("Playing now", SeriesKind.CurrentSpectrum, _clips[Mode]),
        ];
    }

    private ChartSeries CreateSpectrum(string label, SeriesKind kind, AudioClip clip)
    {
        var left = _spectrum.Analyze(clip.Left, _player.Position);
        var right = _spectrum.Analyze(clip.Right, _player.Position);
        return new ChartSeries(label, kind, FrequencyGrid.Hz, [.. left.Zip(right, Math.Max)]);
    }
}
