using FitLab.Audio;
using FitLab.Core.Audio;
using NAudio.Wave;

namespace FitLab.App.Tests.Audio;

public sealed class WavFileReaderTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("fitlab-tests").FullName;
    private readonly WavFileReader _reader = new();

    private string WavPath => Path.Combine(_folder, "test.wav");

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public async Task Stereo_channels_stay_separate()
    {
        WriteTone(new WaveFormat(48000, 16, 2), leftAmplitude: 0.5f, rightAmplitude: 0.05f);

        var clip = await _reader.ReadAsync(WavPath, TestContext.Current.CancellationToken);

        Assert.Equal(1, clip.Duration.TotalSeconds, tolerance: 0.001);
        Assert.Equal(0.5, clip.Left.Max(), tolerance: 0.001);
        Assert.Equal(0.05, clip.Right.Max(), tolerance: 0.001);
    }

    [Fact]
    public async Task Mono_goes_to_both_ears_and_is_resampled()
    {
        WriteTone(new WaveFormat(16000, 16, 1), leftAmplitude: 0.5f, rightAmplitude: 0);

        var clip = await _reader.ReadAsync(WavPath, TestContext.Current.CancellationToken);

        Assert.Equal(clip.Left, clip.Right);
        Assert.Equal(1, clip.Duration.TotalSeconds, tolerance: 0.01);
        Assert.Equal(0.5, clip.Left[10_000..30_000].Max(), tolerance: 0.01);
    }

    [Fact]
    public async Task Files_that_are_not_wav_are_reported_clearly()
    {
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(WavPath, "this is not audio at all, just some text", token);

        await Assert.ThrowsAsync<AudioFileException>(() => _reader.ReadAsync(WavPath, token));
        await Assert.ThrowsAsync<AudioFileException>(() => _reader.ReadAsync(WavPath + ".missing", token));
    }

    [Fact]
    public async Task Empty_and_overlong_recordings_are_rejected()
    {
        var token = TestContext.Current.CancellationToken;
        WriteTone(new WaveFormat(8000, 16, 1), 0.1f, 0.1f, seconds: 0);
        await Assert.ThrowsAsync<AudioFileException>(() => _reader.ReadAsync(WavPath, token));

        WriteTone(new WaveFormat(8000, 16, 1), 0.1f, 0.1f, seconds: 121);
        await Assert.ThrowsAsync<AudioFileException>(() => _reader.ReadAsync(WavPath, token));
    }

    private void WriteTone(WaveFormat format, float leftAmplitude, float rightAmplitude, int seconds = 1)
    {
        using var writer = new WaveFileWriter(WavPath, format);
        for (var i = 0; i < seconds * format.SampleRate; i++)
        {
            var sample = (float)Math.Sin(2 * Math.PI * 1000 * i / format.SampleRate);
            writer.WriteSample(sample * leftAmplitude);
            if (format.Channels == 2)
            {
                writer.WriteSample(sample * rightAmplitude);
            }
        }
    }
}
