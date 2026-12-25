namespace Smart.Mock;

using Microsoft.Maui.Controls;

using Smart.Navigation;

public abstract class InputView : ContentView
{
    public Entry First { get; } = new() { Handler = new TestHandler() };

    public Entry Second { get; } = new() { Handler = new TestHandler() };

    protected InputView()
    {
        Content = new StackLayout { Children = { First, Second } };
        Handler = new TestHandler();
    }
}

[Group("Menu")]
public sealed class MenuView : InputView;

[Group("Detail")]
public sealed class DetailView : InputView;

public sealed class DisposableView : ContentView, IDisposable
{
    public bool IsDisposed { get; private set; }

    public void Dispose() => IsDisposed = true;
}

public sealed class DisposableModel : IDisposable
{
    public bool IsDisposed { get; private set; }

    public void Dispose() => IsDisposed = true;
}
