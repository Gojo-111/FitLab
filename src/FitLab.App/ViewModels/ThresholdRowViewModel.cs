using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using FitLab.Core.Audiology;

namespace FitLab.App.ViewModels;

/// <summary>One row of the threshold table: a frequency and the threshold in each ear.</summary>
public sealed partial class ThresholdRowViewModel(int frequencyHz) : ObservableValidator
{
    private const string RangeMessage = "Enter a whole number from -10 to 120 dB HL.";

    /// <summary>Raised after an edit that leaves the row valid.</summary>
    public event EventHandler? Edited;

    public int FrequencyHz { get; } = frequencyHz;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Range(EarAudiogram.MinThresholdDbHl, EarAudiogram.MaxThresholdDbHl, ErrorMessage = RangeMessage)]
    public partial int Right { get; set; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Range(EarAudiogram.MinThresholdDbHl, EarAudiogram.MaxThresholdDbHl, ErrorMessage = RangeMessage)]
    public partial int Left { get; set; }

    partial void OnRightChanged(int value) => RaiseEdited();

    partial void OnLeftChanged(int value) => RaiseEdited();

    private void RaiseEdited()
    {
        if (!HasErrors)
        {
            Edited?.Invoke(this, EventArgs.Empty);
        }
    }
}
