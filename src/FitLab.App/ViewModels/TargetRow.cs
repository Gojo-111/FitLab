namespace FitLab.App.ViewModels;

/// <summary>Target gain at one frequency, for display.</summary>
public sealed record TargetRow(int FrequencyHz, double RightGainDb, double LeftGainDb);
