using FitLab.Core.Dsp;

namespace FitLab.Core.Audio;

/// <summary>
/// Synthesises a speech-like signal so the app can be tried without a recording. It alternates noisy
/// "s" sounds above 4 kHz with buzzy vowels, because high-frequency consonants are what most
/// hearing losses hide first.
/// </summary>
public static class DemoSignal
{
    private const int SampleRate = AudioClip.SampleRate;
    private const double ConsonantSeconds = 0.14;
    private const double VowelSeconds = 0.24;
    private const double GapSeconds = 0.10;
    private const double FadeSeconds = 0.02;
    private const double ConsonantAmplitude = 0.12;
    private const int Repeats = 3;

    // First three formant frequencies of "ah", "ee", "oo" and "eh" (Peterson and Barney, 1952, male averages).
    private static readonly double[][] Vowels =
        [[730, 1090, 2440], [270, 2290, 3010], [300, 870, 2240], [530, 1840, 2480]];

    public static AudioClip Create()
    {
        var random = new Random(1);
        var samples = new List<float>();
        foreach (var formants in Enumerable.Repeat(Vowels, Repeats).SelectMany(vowels => vowels))
        {
            samples.AddRange(Consonant(random));
            samples.AddRange(Vowel(formants));
            samples.AddRange(new float[(int)(GapSeconds * SampleRate)]);
        }

        float[] channel = [.. samples];
        return new AudioClip(channel, channel);
    }

    private static float[] Consonant(Random random)
    {
        var filter = new BiquadFilter(BiquadCoefficients.HighPass(SampleRate, 4500, 0.707));
        return Synthesise(ConsonantSeconds, _ => ConsonantAmplitude * filter.Process(random.NextDouble() * 2 - 1));
    }

    private static float[] Vowel(double[] formants)
    {
        const double startPitchHz = 130;
        const double pitchDropHzPerSecond = 80;

        var filters = formants.Select(hz => new BiquadFilter(BiquadCoefficients.BandPass(SampleRate, hz, 8))).ToArray();
        var phase = 0.0;
        return Synthesise(VowelSeconds, seconds =>
        {
            phase = (phase + (startPitchHz - pitchDropHzPerSecond * seconds) / SampleRate) % 1;
            var sawtooth = 2 * phase - 1;
            return filters.Sum(filter => filter.Process(sawtooth));
        });
    }

    private static float[] Synthesise(double durationSeconds, Func<double, double> sampleAt)
    {
        var output = new float[(int)(durationSeconds * SampleRate)];
        for (var i = 0; i < output.Length; i++)
        {
            var seconds = (double)i / SampleRate;
            var fade = Math.Clamp(Math.Min(seconds, durationSeconds - seconds) / FadeSeconds, 0, 1);
            output[i] = (float)(fade * sampleAt(seconds));
        }

        return output;
    }
}
