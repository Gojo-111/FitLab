using FitLab.App.Services;

namespace FitLab.App.Tests.Fakes;

internal sealed class FakeFileLauncher : IFileLauncher
{
    public string? OpenedPath { get; private set; }

    public void Open(string path) => OpenedPath = path;
}
