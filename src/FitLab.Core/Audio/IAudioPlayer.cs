namespace FitLab.Core.Audio;

public interface IAudioPlayer : IDisposable
{
    /// <summary>Raised on the thread that started playback, when the clip ends or the device fails.</summary>
    event EventHandler<PlaybackStoppedEventArgs>? Stopped;

    bool IsPlaying { get; }

    /// <summary>Index of the next sample to play.</summary>
    int Position { get; set; }

    /// <summary>
    /// Replaces the audio. If the new clip is as long as the old one, playback carries on from the same place.
    /// </summary>
    void SetClip(AudioClip clip);

    /// <exception cref="AudioDeviceException">No usable output device.</exception>
    void Play();

    void Pause();
}
