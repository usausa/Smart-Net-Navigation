namespace Smart.Mock;

using Avalonia.Controls;
using Avalonia.Input;

internal sealed class TestWindow : IDisposable
{
    private readonly Window window;

    public Grid Container { get; } = new();

    public IInputElement? FocusedElement => window.FocusManager.GetFocusedElement();

    public TestWindow()
    {
        window = new Window { Content = Container, Width = 400, Height = 300 };
        window.Show();
    }

    public void Focus(InputElement element)
    {
        window.UpdateLayout();
        Assert.True(element.Focus());
    }

    public void Dispose() => window.Close();
}
