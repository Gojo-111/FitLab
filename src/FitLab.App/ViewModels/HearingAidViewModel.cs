using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitLab.App.Services;
using FitLab.Core.Audio;
using FitLab.Core.Audiology;
using FitLab.Core.Dsp;
using FitLab.Core.HearingAid;

namespace FitLab.App.ViewModels;

/// <summary>Fine-tuning of the hearing aid, one ear at a time.</summary>
public sealed partial class HearingAidViewModel : ObservableObject
{
    private static readonly (string Label, SeriesKind Kind, double LevelDbSpl)[] InputLevels =
    [
        ("Soft, 50 dB SPL", SeriesKind.SoftInput, 50),
        ("Normal, 65 dB SPL", SeriesKind.NormalInput, 65),
        ("Loud, 80 dB SPL", SeriesKind.LoudInput, 80),
    ];

    private readonly FittingWorkspace _workspace;
    private readonly StatusReporter _status;
    private readonly HearingAidResponse _response = new(AudioClip.SampleRate);

    public HearingAidViewModel(FittingWorkspace workspace, StatusReporter status)
    {
        _workspace = workspace;
        _status = status;
        _workspace.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(FittingWorkspace.Settings)
                or nameof(FittingWorkspace.Audiogram)
                or nameof(FittingWorkspace.Formula))
            {
                Refresh();
            }
        };

        Bands = [.. AudiometricFrequencies.Hz.Select(CreateBand)];
        Refresh();
    }

    public IReadOnlyList<BandViewModel> Bands { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRightSelected), nameof(IsLeftSelected))]
    public partial Ear SelectedEar { get; set; } = Ear.Right;

    public bool IsRightSelected
    {
        get => SelectedEar == Ear.Right;
        set => SelectedEar = value ? Ear.Right : Ear.Left;
    }

    public bool IsLeftSelected
    {
        get => SelectedEar == Ear.Left;
        set => SelectedEar = value ? Ear.Left : Ear.Right;
    }

    public double MaxOutputDbSpl
    {
        get => CurrentEar.MaxOutputDbSpl;
        set => CurrentEar = CurrentEar.WithMaxOutput(EarSettings.MaxOutputRange.Snap(value));
    }

    [ObservableProperty]
    public partial IReadOnlyList<ChartSeries> ResponseSeries { get; private set; } = [];

    private EarSettings CurrentEar
    {
        get => _workspace.Settings[SelectedEar];
        set => _workspace.Settings = _workspace.Settings.With(SelectedEar, value);
    }

    partial void OnSelectedEarChanged(Ear value) => Refresh();

    [RelayCommand]
    private void CopyToOtherEar()
    {
        var other = SelectedEar == Ear.Right ? Ear.Left : Ear.Right;
        _workspace.Settings = _workspace.Settings.With(other, CurrentEar);
        _status.Info($"{SelectedEar} settings copied to the {other.ToString().ToLowerInvariant()} ear.");
    }

    private BandViewModel CreateBand(int frequencyHz, int index)
    {
        var band = new BandViewModel(frequencyHz);
        band.Edited += (_, settings) => CurrentEar = CurrentEar.WithBand(index, settings);
        return band;
    }

    private void Refresh()
    {
        var targets = _workspace.Formula.Calculate(_workspace.Audiogram[SelectedEar]).GainsDb;
        for (var i = 0; i < Bands.Count; i++)
        {
            Bands[i].Show(CurrentEar.Bands[i], targets[i]);
        }

        ResponseSeries =
        [
            new ChartSeries("Target", SeriesKind.Target, [.. AudiometricFrequencies.Hz.Select(hz => (double)hz)], targets),
            .. InputLevels.Select(input => new ChartSeries(
                input.Label, input.Kind, FrequencyGrid.Hz, _response.GainCurve(CurrentEar, input.LevelDbSpl))),
        ];
        OnPropertyChanged(nameof(MaxOutputDbSpl));
    }
}
