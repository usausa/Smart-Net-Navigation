namespace Smart.Mock;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;

internal sealed class TestWindow : IDisposable
{
    private const int ChildStyle = 0x40000000;

    private const int NoActivateStyle = 0x08000000;

    private readonly HwndSource parent;

    private readonly HwndSource source;

    public Grid Container { get; } = new();

    public IInputElement? FocusedElement => FocusManager.GetFocusedElement(FocusManager.GetFocusScope(Container));

    public TestWindow()
    {
        parent = new HwndSource(new HwndSourceParameters { WindowStyle = 0, ExtendedWindowStyle = NoActivateStyle });
        source = new HwndSource(new HwndSourceParameters { WindowStyle = ChildStyle, ParentWindow = parent.Handle, Width = 400, Height = 300 })
        {
            RootVisual = Container
        };
    }

    public void Focus(IInputElement element)
    {
        Container.UpdateLayout();
        Assert.True(element.Focus());
    }

    public void Dispose()
    {
        source.Dispose();
        parent.Dispose();
    }
}
