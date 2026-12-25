namespace Smart.Mock;

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

using Windows.Graphics;

using WinRT.Interop;

internal sealed class TestWindow : IDisposable
{
    private readonly Window window;

    public Grid Container { get; } = new();

    public object? FocusedElement => FocusManager.GetFocusedElement(Container.XamlRoot);

    public TestWindow()
    {
        window = new Window { Content = Container, AppWindow = { IsShownInSwitchers = false } };
        window.AppWindow.MoveAndResize(new RectInt32(-20000, 0, 400, 300));

        var hwnd = WindowNative.GetWindowHandle(window);
        var style = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.ExtendedStyle);
        _ = NativeMethods.SetWindowLongPtr(hwnd, NativeMethods.ExtendedStyle, style | NativeMethods.NoActivateStyle);

        var queue = DispatcherQueue.GetForCurrentThread();
        Container.Loaded += (_, _) => queue.EnqueueEventLoopExit();
        window.AppWindow.Show(false);
        queue.RunEventLoop(DispatcherRunOptions.QuitOnlyLocalLoop, new DispatcherExitDeferral());
    }

    public void Focus(UIElement element)
    {
        Container.UpdateLayout();
        Assert.True(element.Focus(FocusState.Programmatic));
    }

    public void Dispose() => window.Close();
}
