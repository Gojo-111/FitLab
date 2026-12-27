using FitLab.Audio;
using FitLab.Core.Audio;

namespace FitLab.App.Tests.Audio;

public class ClipSampleProviderTests
{
    private readonly ClipSampleProvider _provider = new();

    [Fact]
    public void Interleaves_channels_and_stops_at_the_end()
    {
        _provider.SetClip(new AudioClip([1, 2, 3], [-1, -2, -3]));
        var buffer = new float[10];

        Assert.Equal(6, _provider.Read(buffer));
        Assert.Equal([1, -1, 2, -2, 3, -3], buffer[..6]);
        Assert.Equal(0, _provider.Read(buffer));
    }

    [Fact]
    public void Switching_to_another_version_of_the_clip_fades_without_moving()
    {
        _provider.SetClip(Constant(1));
        _provider.Position = 100;
        _provider.SetClip(Constant(0));
        var buffer = new float[2 * ClipSampleProvider.CrossfadeLength];

        _provider.Read(buffer);

        Assert.Equal(100 + ClipSampleProvider.CrossfadeLength, _provider.Position);
        Assert.InRange(buffer[0], 0.99f, 1);
        Assert.Equal(0.5, buffer[ClipSampleProvider.CrossfadeLength], tolerance: 0.01);
        Assert.Equal(0, buffer[^1]);
    }

    [Fact]
    public void A_different_recording_starts_from_the_beginning()
    {
        _provider.SetClip(Constant(1));
        _provider.Position = 100;

        _provider.SetClip(new AudioClip([0.5f], [0.5f]));

        Assert.Equal(0, _provider.Position);
    }

    [Fact]
    public void Position_stays_inside_the_clip()
    {
        _provider.SetClip(Constant(1));

        _provider.Position = int.MaxValue;
        Assert.Equal(AudioClip.SampleRate, _provider.Position);

        _provider.Position = -5;
        Assert.Equal(0, _provider.Position);
    }

    private static AudioClip Constant(float value)
    {
        float[] samples = [.. Enumerable.Repeat(value, AudioClip.SampleRate)];
        return new AudioClip(samples, samples);
    }
}
