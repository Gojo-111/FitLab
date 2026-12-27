using FitLab.Core.Audio;

namespace FitLab.App.Tests.Fakes;

internal sealed class FakeAudioFileReader : IAudioFileReader
{
    /// <summary>Null makes every read fail.</summary>
    public AudioClip? Clip { get; set; }

    public Task<AudioClip> ReadAsync(string path, CancellationToken cancellationToken = default) =>
        Clip is null ? throw new AudioFileException("Bad file.") : Task.FromResult(Clip);
}
