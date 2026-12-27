namespace FitLab.Core.Audiology;

public sealed record Patient(string Name, DateOnly? DateOfBirth, string Notes)
{
    public static Patient Empty { get; } = new("", null, "");
}
