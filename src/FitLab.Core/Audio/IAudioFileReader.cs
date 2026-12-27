namespace FitLab.Core.Audio;

public interface IAudioFileReader
{
    /// <exception cref="AudioFileException">The file is missing, damaged, empty, or not a supported format.</exception>
    Task<AudioClip> ReadAsync(string path, CancellationToken cancellationToken = default);
}
