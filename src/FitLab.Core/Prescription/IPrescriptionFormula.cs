using FitLab.Core.Audiology;

namespace FitLab.Core.Prescription;

/// <summary>
/// Turns one ear's audiogram into target insertion gain. Register another implementation
/// in the DI container and it appears in the app without changes to existing code.
/// </summary>
public interface IPrescriptionFormula
{
    /// <summary>Stable identifier written to session files.</summary>
    string Id { get; }

    string DisplayName { get; }

    string Description { get; }

    GainTargets Calculate(EarAudiogram audiogram);
}
