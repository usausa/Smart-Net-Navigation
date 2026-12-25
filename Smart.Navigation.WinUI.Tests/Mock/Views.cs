namespace Smart.Mock;

using Microsoft.UI.Xaml.Controls;

using Smart.Navigation;

public abstract class InputView : UserControl
{
    public TextBox First { get; } = new();

    public TextBox Second { get; } = new();

    protected InputView()
    {
        Content = new StackPanel { Children = { First, Second } };
    }
}

[Group("Menu")]
public sealed class MenuView : InputView;

[Group("Detail")]
public sealed class DetailView : InputView;

public sealed class DisposableView : UserControl, IDisposable
{
    public bool IsDisposed { get; private set; }

    public void Dispose() => IsDisposed = true;
}

public sealed class DisposableModel : IDisposable
{
    public bool IsDisposed { get; private set; }

    public void Dispose() => IsDisposed = true;
}
