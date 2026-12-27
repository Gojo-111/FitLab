using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;
using FitLab.Core.Prescription;

namespace FitLab.Core.Reports;

/// <summary>The contents of a fitting report.</summary>
public sealed record FittingReport(
    Patient Patient,
    Audiogram Audiogram,
    IPrescriptionFormula Formula,
    HearingAidSettings Settings,
    DateOnly Date);
