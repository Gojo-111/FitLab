using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitLab.App.Services;
using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;
using FitLab.Core.Prescription;

namespace FitLab.App.ViewModels;

/// <summary>Chooses a formula, shows its targets and copies them into the hearing aid.</summary>
public sealed partial class PrescriptionViewModel : ObservableObject
{
    private readonly FittingWorkspace _workspace;
    private readonly StatusReporter _status;

    public PrescriptionViewModel(FittingWorkspace workspace, StatusReporter status)
    {
        _workspace = workspace;
        _status = status;
        _workspace.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(FittingWorkspace.Audiogram) or nameof(FittingWorkspace.Formula))
            {
                OnPropertyChanged(nameof(SelectedFormula));
                OnPropertyChanged(nameof(Targets));
                OnPropertyChanged(nameof(TargetSeries));
            }
        };
    }

    public IReadOnlyList<IPrescriptionFormula> Formulas => _workspace.Formulas;

    public IPrescriptionFormula SelectedFormula
    {
        get => _workspace.Formula;
        set => _workspace.Formula = value;
    }

    public IReadOnlyList<TargetRow> Targets =>
    [
        .. AudiometricFrequencies.Hz.Select((hz, i) =>
            new TargetRow(hz, TargetsFor(Ear.Right).GainsDb[i], TargetsFor(Ear.Left).GainsDb[i])),
    ];

    public IReadOnlyList<ChartSeries> TargetSeries =>
    [
        CreateSeries("Right target", SeriesKind.RightEar, Ear.Right),
        CreateSeries("Left target", SeriesKind.LeftEar, Ear.Left),
    ];

    [RelayCommand]
    private void Apply()
    {
        var settings = _workspace.Settings;
        _workspace.Settings = new HearingAidSettings(
            settings.Right.WithGains(TargetsFor(Ear.Right)),
            settings.Left.WithGains(TargetsFor(Ear.Left)));
        _status.Info($"{SelectedFormula.DisplayName} targets applied to both hearing aids.");
    }

    private GainTargets TargetsFor(Ear ear) => _workspace.Formula.Calculate(_workspace.Audiogram[ear]);

    private ChartSeries CreateSeries(string label, SeriesKind kind, Ear ear) =>
        new(label, kind, [.. AudiometricFrequencies.Hz.Select(hz => (double)hz)], TargetsFor(ear).GainsDb);
}
