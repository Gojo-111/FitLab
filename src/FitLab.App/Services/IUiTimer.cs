namespace FitLab.App.Services;

/// <summary>Ticks on the UI thread while running.</summary>
public interface IUiTimer
{
    event EventHandler? Tick;

    void Start();

    void Stop();
}
