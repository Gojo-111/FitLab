using System.Diagnostics;

namespace FitLab.App.Services;

public sealed class FileLauncher : IFileLauncher
{
    public void Open(string path) => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true })?.Dispose();
}
