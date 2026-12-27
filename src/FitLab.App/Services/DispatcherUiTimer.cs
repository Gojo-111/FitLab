using System.Windows.Threading;

namespace FitLab.App.Services;

public sealed class DispatcherUiTimer : IUiTimer
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(80) };

    public event EventHandler? Tick
    {
        add => _timer.Tick += value;
        remove => _timer.Tick -= value;
    }

    public void Start() => _timer.Start();

    public void Stop() => _timer.Stop();
}
