using FitLab.Core.Audio;
using NAudio.Wave;

namespace FitLab.Audio;

/// <summary>
/// Feeds a clip to the sound card. The audio thread calls <see cref="Read"/> while the UI thread swaps
/// clips, so all state is guarded by a lock.
/// </summary>
public sealed class ClipSampleProvider : ISampleProvider
{
    /// <summary>10 ms. Long enough to hide the click of switching clips, too short to notice.</summary>
    public const int CrossfadeLength = AudioClip.SampleRate / 100;

    private readonly Lock _lock = new();
    private AudioClip _clip = new([], []);
    private AudioClip? _fadingOut;
    private int _fadePosition;
    private int _position;

    public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(AudioClip.SampleRate, channels: 2);

    public int Position
    {
        get
        {
            lock (_lock)
            {
                return _position;
            }
        }

        set
        {
            lock (_lock)
            {
                _position = Math.Clamp(value, 0, _clip.Length);
            }
        }
    }

    public void SetClip(AudioClip clip)
    {
        lock (_lock)
        {
            var sameRecording = clip.Length == _clip.Length;
            _fadingOut = sameRecording ? _clip : null;
            _fadePosition = 0;
            _position = sameRecording ? _position : 0;
            _clip = clip;
        }
    }

    public int Read(Span<float> buffer)
    {
        lock (_lock)
        {
            var frames = Math.Min(buffer.Length / 2, _clip.Length - _position);
            for (var i = 0; i < frames; i++)
            {
                (buffer[2 * i], buffer[2 * i + 1]) = NextFrame();
            }

            return frames * 2;
        }
    }

    private (float Left, float Right) NextFrame()
    {
        var left = _clip.Left[_position];
        var right = _clip.Right[_position];
        if (_fadingOut is not null)
        {
            var weight = (float)++_fadePosition / CrossfadeLength;
            left = float.Lerp(_fadingOut.Left[_position], left, weight);
            right = float.Lerp(_fadingOut.Right[_position], right, weight);
            if (_fadePosition == CrossfadeLength)
            {
                _fadingOut = null;
            }
        }

        _position++;
        return (left, right);
    }
}
