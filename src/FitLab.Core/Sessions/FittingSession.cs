using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;

namespace FitLab.Core.Sessions;

/// <summary>Everything worth saving about one patient's fitting.</summary>
public sealed record FittingSession(
    Patient Patient, Audiogram Audiogram, string FormulaId, HearingAidSettings Settings);
