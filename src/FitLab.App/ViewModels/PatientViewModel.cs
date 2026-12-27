using System.Collections.Immutable;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitLab.Core.Audiology;

namespace FitLab.App.ViewModels;

/// <summary>The patient's details and audiogram.</summary>
public sealed partial class PatientViewModel : ObservableObject
{
    private readonly FittingWorkspace _workspace;
    private bool _isLoadingRows;

    public PatientViewModel(FittingWorkspace workspace)
    {
        _workspace = workspace;
        _workspace.PropertyChanged += (_, e) => OnWorkspaceChanged(e.PropertyName);
        Rows = [.. AudiometricFrequencies.Hz.Select(hz => new ThresholdRowViewModel(hz))];
        foreach (var row in Rows)
        {
            row.Edited += (_, _) => StoreRows();
        }

        LoadRows();
    }

    public IReadOnlyList<ThresholdRowViewModel> Rows { get; }

    public IReadOnlyList<ExampleAudiogram> Examples => ExampleAudiogram.All;

    public string Name
    {
        get => _workspace.Patient.Name;
        set => _workspace.Patient = _workspace.Patient with { Name = value };
    }

    // WPF's DatePicker only understands DateTime.
    public DateTime? DateOfBirth
    {
        get => _workspace.Patient.DateOfBirth?.ToDateTime(TimeOnly.MinValue);
        set => _workspace.Patient = _workspace.Patient with
        {
            DateOfBirth = value is { } date ? DateOnly.FromDateTime(date) : null,
        };
    }

    public string Notes
    {
        get => _workspace.Patient.Notes;
        set => _workspace.Patient = _workspace.Patient with { Notes = value };
    }

    public string RightSummary => Summarise(_workspace.Audiogram.Right);

    public string LeftSummary => Summarise(_workspace.Audiogram.Left);

    public IReadOnlyList<ChartSeries> AudiogramSeries =>
    [
        CreateSeries("Right ear", SeriesKind.RightEar, _workspace.Audiogram.Right),
        CreateSeries("Left ear", SeriesKind.LeftEar, _workspace.Audiogram.Left),
    ];

    [RelayCommand]
    private void UseExample(ExampleAudiogram example) => _workspace.Audiogram = example.Audiogram;

    private static ChartSeries CreateSeries(string label, SeriesKind kind, EarAudiogram audiogram) =>
        new(
            label,
            kind,
            [.. AudiometricFrequencies.Hz.Select(hz => (double)hz)],
            [.. audiogram.Thresholds.Select(threshold => (double)threshold)]);

    private static string Summarise(EarAudiogram audiogram)
    {
        var average = HearingLossGrade.PureToneAverage(audiogram);
        return $"{HearingLossGrade.Describe(audiogram)} (average {average:0} dB HL)";
    }

    private void OnWorkspaceChanged(string? propertyName)
    {
        switch (propertyName)
        {
            case nameof(FittingWorkspace.Patient):
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(DateOfBirth));
                OnPropertyChanged(nameof(Notes));
                break;
            case nameof(FittingWorkspace.Audiogram):
                LoadRows();
                OnPropertyChanged(nameof(AudiogramSeries));
                OnPropertyChanged(nameof(RightSummary));
                OnPropertyChanged(nameof(LeftSummary));
                break;
        }
    }

    private void LoadRows()
    {
        _isLoadingRows = true;
        for (var i = 0; i < Rows.Count; i++)
        {
            Rows[i].Right = _workspace.Audiogram.Right.Thresholds[i];
            Rows[i].Left = _workspace.Audiogram.Left.Thresholds[i];
        }

        _isLoadingRows = false;
    }

    private void StoreRows()
    {
        if (_isLoadingRows || Rows.Any(row => row.HasErrors))
        {
            return;
        }

        _workspace.Audiogram = new Audiogram(
            new EarAudiogram(Rows.Select(row => row.Right).ToImmutableArray()),
            new EarAudiogram(Rows.Select(row => row.Left).ToImmutableArray()));
    }
}
