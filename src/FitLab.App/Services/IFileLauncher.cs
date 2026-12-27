namespace FitLab.App.Services;

public interface IFileLauncher
{
    /// <summary>Opens a file in whatever program Windows uses for its type.</summary>
    void Open(string path);
}
