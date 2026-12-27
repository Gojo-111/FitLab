using CommunityToolkit.Mvvm.ComponentModel;
using FitLab.Core.HearingAid;

namespace FitLab.App.ViewModels;

/// <summary>The controls for one frequency band.</summary>
public sealed partial class BandViewModel(int frequencyHz) : ObservableObject
{
    /// <summary>Raised when the user moves a control, but not when <see cref="Show"/> is called.</summary>
    public event EventHandler<BandSettings>? Edited;

    public int FrequencyHz { get; } = frequencyHz;

    [ObservableProperty]
    public partial double TargetGainDb { get; private set; }

    public BandSettings Settings { get; private set; } = new();

    public double GainDb
    {
        get => Settings.GainDb;
        set => Edit(Settings with { GainDb = BandSettings.GainRange.Snap(value) });
    }

    public double CompressionThresholdDbSpl
    {
        get => Settings.CompressionThresholdDbSpl;
        set => Edit(Settings with { CompressionThresholdDbSpl = BandSettings.ThresholdRange.Snap(value) });
    }

    public double CompressionRatio
    {
        get => Settings.CompressionRatio;
        set => Edit(Settings with { CompressionRatio = BandSettings.RatioRange.Snap(value) });
    }

    public double AttackMs
    {
        get => Settings.AttackMs;
        set => Edit(Settings with { AttackMs = BandSettings.AttackRange.Snap(value) });
    }

    public double ReleaseMs
    {
        get => Settings.ReleaseMs;
        set => Edit(Settings with { ReleaseMs = BandSettings.ReleaseRange.Snap(value) });
    }

    public void Show(BandSettings settings, double targetGainDb)
    {
        TargetGainDb = targetGainDb;
        Update(settings);
    }

    private void Edit(BandSettings settings)
    {
        if (Update(settings))
        {
            Edited?.Invoke(this, settings);
        }
    }

    private bool Update(BandSettings settings)
    {
        if (settings == Settings)
        {
            return false;
        }

        Settings = settings;

        // An empty name tells WPF to refresh every binding on this object.
        OnPropertyChanged(string.Empty);
        return true;
    }
}
