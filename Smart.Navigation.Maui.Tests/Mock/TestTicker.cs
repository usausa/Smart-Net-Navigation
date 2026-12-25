namespace Smart.Mock;

using Microsoft.Maui.Animations;

internal sealed class TestTicker : ITicker, IDisposable
{
    private readonly Timer timer;

    public bool IsRunning { get; private set; }

    public bool SystemEnabled => true;

    public int MaxFps { get; set; } = 60;

    public Action? Fire { get; set; }

    public TestTicker()
    {
        timer = new Timer(_ => UiThread.Instance.Dispatch(() => Fire?.Invoke()));
    }

    public void Dispose() => timer.Dispose();

    public void Start()
    {
        IsRunning = true;
        timer.Change(16, 16);
    }

    public void Stop()
    {
        IsRunning = false;
        timer.Change(Timeout.Infinite, Timeout.Infinite);
    }
}
