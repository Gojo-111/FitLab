using FitLab.Core.Audio;

namespace FitLab.App.Tests.Fakes;

internal sealed class FakeAudioPlayer : IAudioPlayer
{
    public event EventHandler<PlaybackStoppedEventArgs>? Stopped;

    public AudioClip? Clip { get; private set; }

    public bool HasDevice { get; set; } = true;

    public bool IsPlaying { get; private set; }

    public int Position { get; set; }

    public void SetClip(AudioClip clip) => Clip = clip;

    public void Play()
    {
        if (!HasDevice)
        {
            throw new AudioDeviceException("No device.");
        }

        IsPlaying = true;
    }

    public void Pause() => IsPlaying = false;

    public void ReachEnd()
    {
        IsPlaying = false;
        Stopped?.Invoke(this, new PlaybackStoppedEventArgs(error: null));
    }

    public void Dispose()
    {
    }
}
