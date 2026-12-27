using FitLab.Core.Audio;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace FitLab.Audio;

/// <summary>Reads PCM and float WAV files, mono or stereo, at any sample rate.</summary>
public sealed class WavFileReader : IAudioFileReader
{
    public static TimeSpan MaxDuration { get; } = TimeSpan.FromMinutes(2);

    private const int MinSampleRate = 8_000;

    public Task<AudioClip> ReadAsync(string path, CancellationToken cancellationToken = default) =>
        Task.Run(() => Read(path, cancellationToken), cancellationToken);

    private static AudioClip Read(string path, CancellationToken cancellationToken)
    {
        try
        {
            using var reader = new WaveFileReader(path);
            Validate(reader);
            return ReadClip(reader, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new AudioFileException($"Could not open the recording: {exception.Message}", exception);
        }
        catch (Exception exception) when (exception is FormatException or InvalidDataException
            or ArgumentException or InvalidOperationException or NotSupportedException)
        {
            throw new AudioFileException("This is not a supported WAV file. Use uncompressed PCM or float.", exception);
        }
    }

    private static void Validate(WaveFileReader reader)
    {
        if (reader.WaveFormat.Channels is not (1 or 2))
        {
            throw new AudioFileException("Only mono and stereo recordings are supported.");
        }

        if (reader.WaveFormat.SampleRate < MinSampleRate)
        {
            throw new AudioFileException($"The sample rate must be at least {MinSampleRate} Hz.");
        }

        if (reader.TotalTime > MaxDuration)
        {
            throw new AudioFileException($"Recordings can be at most {MaxDuration.TotalMinutes:0} minutes long.");
        }
    }

    private static AudioClip ReadClip(WaveFileReader reader, CancellationToken cancellationToken)
    {
        var source = reader.ToSampleProvider();
        var channels = source.WaveFormat.Channels;
        if (source.WaveFormat.SampleRate != AudioClip.SampleRate)
        {
            source = new WdlResamplingSampleProvider(source, AudioClip.SampleRate);
        }

        var left = new List<float>();
        var right = new List<float>();
        var buffer = new float[AudioClip.SampleRate * channels];
        int count;
        while ((count = source.Read(buffer)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            for (var i = 0; i + channels <= count; i += channels)
            {
                left.Add(buffer[i]);
                right.Add(buffer[i + channels - 1]);
            }
        }

        return left.Count > 0
            ? new AudioClip([.. left], [.. right])
            : throw new AudioFileException("The recording is empty.");
    }
}
