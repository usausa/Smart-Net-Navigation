namespace Smart.Navigation;

using Smart.Mock;
using Smart.Navigation.Mappers;
using Smart.Navigation.Plugins;
using Smart.Navigation.Strategies;

public sealed class NavigatorFailureTests
{
    // ------------------------------------------------------------
    // Before open
    // ------------------------------------------------------------

    [Fact]
    public static void CloseViewWhenNavigatingToFailed()
    {
        // Arrange
        var (navigator, plugin) = CreateNavigator();
        navigator.Forward(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;

        // Act
        Assert.Throws<InvalidOperationException>(() => navigator.Push(typeof(NavigatingFailureForm)));

        // Assert
        var form = Assert.IsType<NavigatingFailureForm>(plugin.Created[^1]);
        Assert.True(form.IsDisposed);
        Assert.Equal([form], plugin.Closed);
        Assert.Same(form1, navigator.CurrentView);
        Assert.Equal(1, navigator.StackedCount);
        Assert.True(form1.IsOpen);

        // Act
        navigator.Confirm += static (_, args) => args.Cancel = true;
        Assert.False(navigator.Push(typeof(Form2)));

        // Assert
        Assert.Equal([form], plugin.Closed);
    }

    [Fact]
    public static async Task CloseViewWhenNavigatingToAsyncFailed()
    {
        // Arrange
        var (navigator, plugin) = CreateNavigator();
        await navigator.ForwardAsync(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(() => navigator.PushAsync(typeof(NavigatingAsyncFailureForm)));

        // Assert
        var form = Assert.IsType<NavigatingAsyncFailureForm>(plugin.Created[^1]);
        Assert.True(form.IsDisposed);
        Assert.Equal([form], plugin.Closed);
        Assert.Same(form1, navigator.CurrentView);
        Assert.Equal(1, navigator.StackedCount);
        Assert.True(form1.IsOpen);
    }

    [Fact]
    public static void CloseViewWhenOpenFailed()
    {
        // Arrange
        var (navigator, plugin) = CreateNavigator();
        navigator.Forward(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;

        // Act
        Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(OpenFailureForm)));

        // Assert
        var form = Assert.IsType<OpenFailureForm>(plugin.Created[^1]);
        Assert.True(form.IsDisposed);
        Assert.Equal([form], plugin.Closed);
        Assert.Same(form1, navigator.CurrentView);
        Assert.Equal(1, navigator.StackedCount);
        Assert.True(form1.IsOpen);
        Assert.True(form1.IsActive);
    }

    [Fact]
    public static void ExecutingChangedWhenCloseViewFailed()
    {
        // Arrange
        var (navigator, _) = CreateNavigator();
        navigator.Forward(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;
        var count = 0;
        navigator.ExecutingChanged += (_, _) => count++;

        // Act
        Assert.Throws<InvalidOperationException>(() => navigator.Push(typeof(DisposeFailureForm), new NavigationParameter().SetValue("Failure", true)));

        // Assert
        Assert.Equal(2, count);
        Assert.False(navigator.Executing);
        Assert.Same(form1, navigator.CurrentView);
        Assert.True(form1.IsActive);
    }

    [Fact]
    public static void KeepRestoredViewWhenPopFailed()
    {
        // Arrange
        var (navigator, plugin) = CreateNavigator();
        navigator.Forward(typeof(RestoreFailureForm));
        var form = (RestoreFailureForm)navigator.CurrentView!;
        navigator.Push(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;

        // Act
        Assert.Throws<InvalidOperationException>(() => navigator.Pop());

        // Assert
        Assert.Empty(plugin.Closed);
        Assert.False(form.IsDisposed);
        Assert.Same(form1, navigator.CurrentView);
        Assert.Equal(2, navigator.StackedCount);
    }

    // ------------------------------------------------------------
    // After open
    // ------------------------------------------------------------

    [Fact]
    public static void NotifyCurrentWhenNavigatedToFailed()
    {
        // Arrange
        var (navigator, plugin) = CreateNavigator();
        navigator.Forward(typeof(Form1));
        var recorder = new EventRecorder();
        navigator.PropertyChanged += (_, args) => recorder.Events.Add(args.PropertyName!);
        navigator.Navigated += (_, _) => recorder.Events.Add(nameof(INavigator.Navigated));

        // Act
        Assert.Throws<InvalidOperationException>(() => navigator.Push(typeof(NavigatedFailureForm)));

        // Assert
        Assert.Equal(["Executing", "StackedCount", "CurrentViewId", "CurrentView", "CurrentTarget", "Executing"], recorder.Events);
        Assert.Empty(plugin.Closed);
        Assert.Equal(2, navigator.StackedCount);
        Assert.True(((NavigatedFailureForm)navigator.CurrentView!).IsOpen);
    }

    [Fact]
    public static async Task NotifyCurrentWhenNavigatedToAsyncFailed()
    {
        // Arrange
        var source = new TaskCompletionSource();
        var (navigator, plugin) = CreateNavigator();
        await navigator.ForwardAsync(typeof(Form1));
        var recorder = new EventRecorder();
        navigator.PropertyChanged += (_, args) => recorder.Events.Add(args.PropertyName!);
        navigator.Navigated += (_, _) => recorder.Events.Add(nameof(INavigator.Navigated));

        // Act
        var task = navigator.PushAsync(typeof(NavigatedWaitForm), new NavigationParameter().SetValue(source.Task));

        // Assert
        Assert.Equal(["Executing", "StackedCount", "CurrentViewId", "CurrentView", "CurrentTarget"], recorder.Events);

        // Act
        source.SetException(new InvalidOperationException("Test"));

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => task);
        Assert.Equal(["Executing", "StackedCount", "CurrentViewId", "CurrentView", "CurrentTarget", "Executing"], recorder.Events);
        Assert.Empty(plugin.Closed);
        Assert.Equal(2, navigator.StackedCount);
        Assert.True(((NavigatedWaitForm)navigator.CurrentView!).IsOpen);
    }

    [Fact]
    public static void NotifyCurrentBeforeNavigatedTo()
    {
        // Arrange
        var (navigator, _) = CreateNavigator();
        navigator.Forward(typeof(Form1));
        var recorder = new EventRecorder();
        navigator.PropertyChanged += (_, args) => recorder.Events.Add(args.PropertyName!);
        navigator.Navigated += (_, _) => recorder.Events.Add(nameof(INavigator.Navigated));

        // Act
        navigator.Push(typeof(RecordForm), new NavigationParameter().SetValue(recorder));

        // Assert
        Assert.Equal(
            ["Executing", "StackedCount", "CurrentViewId", "CurrentView", "CurrentTarget", "OnNavigatedTo", "Navigated", "Executing"],
            recorder.Events);
    }

    // ------------------------------------------------------------
    // Keep
    // ------------------------------------------------------------

    [Fact]
    public static void KeepOpenedViewWhenCloseFailed()
    {
        // Arrange
        var (navigator, plugin) = CreateNavigator();
        navigator.Forward(typeof(DisposeFailureForm));

        // Act
        Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(Form1)));

        // Assert
        var form1 = Assert.IsType<Form1>(plugin.Created[^1]);
        Assert.Same(form1, navigator.CurrentView);
        Assert.True(form1.IsOpen);
        Assert.DoesNotContain(form1, plugin.Closed);
    }

    [Fact]
    public static async Task KeepOpenedViewWhenCloseFailedAsync()
    {
        // Arrange
        var plugin = new ViewPlugin();
        var navigator = new NavigatorConfig()
            .UseProvider(new MockAsyncFormNavigationProvider(new EventRecorder()))
            .UseTypeConstraint(new AssignableTypeConstraint(typeof(MockForm)))
            .AddPlugin(plugin)
            .ToNavigator();
        await navigator.ForwardAsync(typeof(DisposeFailureForm));

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(() => navigator.ForwardAsync(typeof(Form1)));

        // Assert
        var form1 = Assert.IsType<Form1>(plugin.Created[^1]);
        Assert.Same(form1, navigator.CurrentView);
        Assert.True(form1.IsOpen);
        Assert.DoesNotContain(form1, plugin.Closed);
    }

    [Fact]
    public static void KeepViewNotOpenedByStrategy()
    {
        // Arrange
        var (navigator, plugin) = CreateNavigator();
        navigator.Forward(typeof(Form1));

        // Act
        Assert.True(navigator.Navigate(new DetachedStrategy(), null));

        // Assert
        Assert.IsType<Form2>(plugin.Created[^1]);
        Assert.Empty(plugin.Closed);
    }

    [Fact]
    public static async Task KeepViewNotOpenedByStrategyAsync()
    {
        // Arrange
        var (navigator, plugin) = CreateNavigator();
        await navigator.ForwardAsync(typeof(Form1));

        // Act
        Assert.True(await navigator.NavigateAsync(new DetachedStrategy(), null));

        // Assert
        Assert.IsType<Form2>(plugin.Created[^1]);
        Assert.Empty(plugin.Closed);
    }

    // ------------------------------------------------------------
    // Helper
    // ------------------------------------------------------------

    private static (INavigator Navigator, ViewPlugin Plugin) CreateNavigator()
    {
        var plugin = new ViewPlugin();
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .AddPlugin(plugin)
            .ToNavigator();
        return (navigator, plugin);
    }

    private sealed class ViewPlugin : PluginBase
    {
        public List<object> Created { get; } = [];

        public List<object> Closed { get; } = [];

        public override void OnCreate(IPluginContext pluginContext, object view, object? target) => Created.Add(view);

        public override void OnClose(IPluginContext pluginContext, object view, object? target) => Closed.Add(view);
    }

    private sealed class DetachedStrategy : INavigationStrategy
    {
        public StrategyResult Initialize(INavigationController controller) => new(typeof(Form2), NavigationAttributes.None);

        public object ResolveToView(INavigationController controller) => controller.CreateView(typeof(Form2));

        public void UpdateStack(INavigationController controller, object toView)
        {
        }
    }

    public sealed class Form1 : MockForm, INavigationLifecycleSupport
    {
        public bool IsActive { get; private set; }

        public void OnActivated() => IsActive = true;

        public void OnDeactivated() => IsActive = false;
    }

    public sealed class Form2 : MockForm;

    public sealed class OpenFailureForm : MockForm
    {
        public override void Show() => throw new InvalidOperationException("Test");
    }

    public abstract class EventForm : MockForm, INavigationEventSupport
    {
        public virtual void OnNavigatingFrom(INavigationContext context)
        {
        }

        public virtual void OnNavigatingTo(INavigationContext context)
        {
        }

        public virtual void OnNavigatedTo(INavigationContext context)
        {
        }
    }

    public sealed class NavigatingFailureForm : EventForm
    {
        public override void OnNavigatingTo(INavigationContext context) => throw new InvalidOperationException("Test");
    }

    public sealed class NavigatedFailureForm : EventForm
    {
        public override void OnNavigatedTo(INavigationContext context) => throw new InvalidOperationException("Test");
    }

    public sealed class RestoreFailureForm : EventForm
    {
        public override void OnNavigatingTo(INavigationContext context)
        {
            if (context.Attribute.IsRestore())
            {
                throw new InvalidOperationException("Test");
            }
        }
    }

    public sealed class DisposeFailureForm : EventForm
    {
        public override void OnNavigatingTo(INavigationContext context)
        {
            if (context.Parameter.GetValueOrDefault<bool>("Failure"))
            {
                throw new InvalidOperationException("Test");
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            throw new InvalidOperationException("Test");
        }
    }

    public sealed class RecordForm : EventForm
    {
        public override void OnNavigatedTo(INavigationContext context) => context.Parameter.GetValue<EventRecorder>().Events.Add(nameof(OnNavigatedTo));
    }

    public sealed class NavigatingAsyncFailureForm : MockForm, INavigationEventSupportAsync
    {
        public Task OnNavigatingFromAsync(INavigationContext context) => Task.CompletedTask;

        public async Task OnNavigatingToAsync(INavigationContext context)
        {
            await Task.Yield();
            throw new InvalidOperationException("Test");
        }

        public Task OnNavigatedToAsync(INavigationContext context) => Task.CompletedTask;
    }

    public sealed class NavigatedWaitForm : MockForm, INavigationEventSupportAsync
    {
        public Task OnNavigatingFromAsync(INavigationContext context) => Task.CompletedTask;

        public Task OnNavigatingToAsync(INavigationContext context) => Task.CompletedTask;

        public Task OnNavigatedToAsync(INavigationContext context) => context.Parameter.GetValue<Task>();
    }
}
