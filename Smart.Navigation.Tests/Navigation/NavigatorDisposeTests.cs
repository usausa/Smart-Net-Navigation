namespace Smart.Navigation;

using Smart.Mock;
using Smart.Navigation.Plugins;

public sealed class NavigatorDisposeTests
{
#pragma warning disable CA2000
    [Fact]
    public static void NavigatorDispose()
    {
        // Arrange
        var component = new DisposableComponent();
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .Configure(config => config.Add(component))
            .ToNavigator();

        // Act
        navigator.Dispose();

        // Assert
        Assert.True(component.IsDisposed);
    }
#pragma warning restore CA2000

    [Fact]
    public static void NavigatorDisposeClosesStackedViews()
    {
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        navigator.Forward(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;
        navigator.Push(typeof(Form2));
        var form2 = (Form2)navigator.CurrentView!;

        navigator.Dispose();

        Assert.True(form1.IsDisposed);
        Assert.True(form2.IsDisposed);
    }

    [Fact]
    public static void NavigatorDisposeNotifiesPluginsOfClose()
    {
        var plugin = new ClosePlugin();
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .AddPlugin(plugin)
            .ToNavigator();
        navigator.Forward(typeof(Form1));
        navigator.Push(typeof(Form2));
        navigator.Push(typeof(Form3));

        navigator.Dispose();

        Assert.Equal([typeof(Form3), typeof(Form2), typeof(Form1)], plugin.Closed);
    }

    [Fact]
    public static void NavigatorDisposeDoesNotRaiseExited()
    {
        var called = new Holder<bool>();
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        navigator.Exited += (_, _) => called.Value = true;
        navigator.Forward(typeof(Form1));

        navigator.Dispose();

        Assert.False(called.Value);
    }

    [Fact]
    public static void NavigatorDisposeDisposesComponentsWhenCloseThrows()
    {
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .AddPlugin(new ThrowPlugin())
            .Configure(static c => c.Add<DisposableComponent>())
            .ToNavigator();
        var component = ((INavigatorComponentSource)navigator).Components.Get<DisposableComponent>();
        navigator.Forward(typeof(Form1));

        Assert.Throws<InvalidOperationException>(navigator.Dispose);
        Assert.True(component.IsDisposed);
    }

    public sealed class DisposableComponent : IDisposable
    {
        public bool IsDisposed { get; private set; }

        public void Dispose()
        {
            IsDisposed = true;
        }
    }

    private sealed class ClosePlugin : PluginBase
    {
        public List<Type> Closed { get; } = [];

        public override void OnClose(IPluginContext pluginContext, object view, object? target)
        {
            Closed.Add(view.GetType());
        }
    }

    private sealed class ThrowPlugin : PluginBase
    {
        public override void OnClose(IPluginContext pluginContext, object view, object? target) => throw new InvalidOperationException("Test");
    }

    public sealed class Form1 : MockForm;

    public sealed class Form2 : MockForm;

    public sealed class Form3 : MockForm;
}
