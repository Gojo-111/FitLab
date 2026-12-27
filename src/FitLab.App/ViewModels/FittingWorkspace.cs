using CommunityToolkit.Mvvm.ComponentModel;
using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;
using FitLab.Core.Prescription;
using FitLab.Core.Sessions;

namespace FitLab.App.ViewModels;

/// <summary>
/// The fitting being worked on. Every page's view model reads and writes this one object,
/// so a change on one page reaches the others through <see cref="ObservableObject.PropertyChanged"/>.
/// </summary>
public sealed partial class FittingWorkspace : ObservableObject
{
    private FittingSession _lastSaved;

    public FittingWorkspace(IEnumerable<IPrescriptionFormula> formulas)
    {
        Formulas = [.. formulas];
        Formula = Formulas[0];
        Patient = Patient.Empty;
        Audiogram = Audiogram.NormalHearing;
        Settings = HearingAidSettings.Default;
        _lastSaved = Session;
    }

    public IReadOnlyList<IPrescriptionFormula> Formulas { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDirty))]
    public partial Patient Patient { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDirty))]
    public partial Audiogram Audiogram { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDirty))]
    public partial IPrescriptionFormula Formula { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDirty))]
    public partial HearingAidSettings Settings { get; set; }

    /// <summary>Where the session was last saved or opened. Null for a new session.</summary>
    [ObservableProperty]
    public partial string? FilePath { get; private set; }

    public bool IsDirty => Session != _lastSaved;

    public FittingSession Session => new(Patient, Audiogram, Formula.Id, Settings);

    public void Reset() =>
        Replace(
            new FittingSession(Patient.Empty, Audiogram.NormalHearing, Formulas[0].Id, HearingAidSettings.Default),
            filePath: null);

    /// <exception cref="SessionStoreException">The session uses a formula this version does not have.</exception>
    public void Replace(FittingSession session, string? filePath)
    {
        Formula = Formulas.FirstOrDefault(formula => formula.Id == session.FormulaId)
            ?? throw new SessionStoreException($"Unknown prescription formula \"{session.FormulaId}\".");
        Patient = session.Patient;
        Audiogram = session.Audiogram;
        Settings = session.Settings;
        MarkSaved(session, filePath);
    }

    /// <summary>Takes the saved session explicitly, because the user may have edited again during the save.</summary>
    public void MarkSaved(FittingSession session, string? filePath)
    {
        _lastSaved = session;
        FilePath = filePath;
        OnPropertyChanged(nameof(IsDirty));
    }
}
