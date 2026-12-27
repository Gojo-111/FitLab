using FitLab.Core.Audio;
using FitLab.Core.Audiology;
using FitLab.Core.Dsp;
using FitLab.Core.HearingAid;
using FitLab.Core.Prescription;
using FitLab.Core.Tests.Dsp;

namespace FitLab.Core.Tests.Audio;

public class ListeningTests
{
    private static readonly EarAudiogram SlopingLoss = new([20, 25, 35, 50, 60, 65, 70, 70]);

    [Fact]
    public void AtLevel_sets_the_average_level_and_keeps_the_balance()
    {
        var clip = new AudioClip(Signals.Sine(1000, 90), Signals.Sine(1000, 80)).AtLevel(65);

        Assert.Equal(65, clip.LevelDbSpl, tolerance: 0.01);
        Assert.Equal(55, Signals.SettledLevel(clip.Right), tolerance: 0.01);
    }

    [Fact]
    public async Task Each_ear_uses_its_own_audiogram()
    {
        var audiogram = new Audiogram(Right: EarAudiogram.Flat(50), Left: EarAudiogram.Flat(10));
        var tone = Signals.Sine(1000, 70);

        var clips = await new ListeningRenderer().RenderAsync(
            new AudioClip(tone, tone), audiogram, HearingAidSettings.Default, TestContext.Current.CancellationToken);

        Assert.Equal(60, Signals.SettledLevel(clips.Unaided.Left), tolerance: 0.1);
        Assert.Equal(20, Signals.SettledLevel(clips.Unaided.Right), tolerance: 0.1);
    }

    [Fact]
    public async Task A_prescribed_hearing_aid_brings_back_the_consonants_the_patient_was_missing()
    {
        var ear = EarSettings.Default.WithGains(new NalRFormula().Calculate(SlopingLoss));

        var clips = await new ListeningRenderer().RenderAsync(
            DemoSignal.Create().AtLevel(65),
            new Audiogram(SlopingLoss, SlopingLoss),
            new HearingAidSettings(ear, ear),
            TestContext.Current.CancellationToken);

        Assert.True(ConsonantLevel(clips.Unaided) < ConsonantLevel(clips.Original) - 60);
        Assert.True(ConsonantLevel(clips.Aided) > ConsonantLevel(clips.Unaided) + 15);

        // The demo signal opens with an "s" sound, whose energy lies above 4 kHz.
        static double ConsonantLevel(AudioClip clip)
        {
            var spectrum = new SpectrumAnalyzer(AudioClip.SampleRate).Analyze(clip.Left, start: 1000);
            return spectrum.Where((_, i) => FrequencyGrid.Hz[i] > 5000).Max();
        }
    }

    [Fact]
    public async Task Rendering_can_be_cancelled()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new ListeningRenderer().RenderAsync(
            DemoSignal.Create(), Audiogram.NormalHearing, HearingAidSettings.Default, cancellation.Token));
    }

    [Fact]
    public void Demo_signal_stays_below_full_scale_at_every_offered_level()
    {
        var clip = DemoSignal.Create().AtLevel(80);

        Assert.True(clip.Left.Max(Math.Abs) < 1);
    }
}
