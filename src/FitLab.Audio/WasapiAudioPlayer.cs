using System.Runtime.InteropServices;
using FitLab.Core.Audio;
using NAudio.Wave;

namespace FitLab.Audio;

/// <summary>Plays clips on the default Windows output device.</summary>
public sealed class WasapiAudioPlayer : IAudioPlayer
{
    private const int LatencyMs = 100;

    private readonly ClipSampleProvider _source = new();
    private WasapiPlayer? _player;

    public event EventHandler<PlaybackStoppedEventArgs>? Stopped;

    public bool IsPlaying => _player?.PlaybackState == PlaybackState.Playing;

    public int Position
    {
        get => _source.Position;
        set => _source.Position = value;
    }

    public void SetClip(AudioClip clip) => _source.SetClip(clip);

    public void Play()
    {
        try
        {
            _player ??= CreatePlayer();
            _player.Play();
        }
        catch (Exception exception) when (exception is COMException or InvalidOperationException)
        {
            ReleasePlayer();
            throw new AudioDeviceException("No working audio output device was found.", exception);
        }
    }

    public void Pause() => _player?.Pause();

    public void Dispose() => ReleasePlayer();

    private WasapiPlayer CreatePlayer()
    {
        var player = new WasapiPlayerBuilder().WithSharedMode().WithLatency(LatencyMs).Build();
        player.PlaybackStopped += OnPlaybackStopped;
        player.Init(_source.ToWaveProvider());
        return player;
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        ReleasePlayer();
        Stopped?.Invoke(this, new PlaybackStoppedEventArgs(e.Exception?.Message));
    }

    private void ReleasePlayer()
    {
        if (_player is not null)
        {
            _player.PlaybackStopped -= OnPlaybackStopped;
            _player.Dispose();
            _player = null;
        }
    }
}
