namespace Smart.Mock;

using System.Windows.Controls;
using System.Windows.Documents;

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

public sealed class LinkView : UserControl
{
    public Hyperlink Link { get; } = new(new Run("Link"));

    public LinkView()
    {
        Content = new TextBlock(Link);
    }
}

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
