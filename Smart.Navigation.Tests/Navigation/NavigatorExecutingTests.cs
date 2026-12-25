namespace Smart.Navigation;

using Smart.Mock;

public sealed class NavigatorExecutingTests
{
    [Fact]
    public static void NavigateWhileExecutingIgnored()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        navigator.Forward(typeof(Form1));
        var count = 0;
        navigator.Navigating += (_, _) =>
        {
            count++;
            if (count == 1)
            {
                Assert.False(navigator.Push(typeof(Form2)));
            }
        };

        // Act
        Assert.True(navigator.Push(typeof(Form2)));

        // Assert
        Assert.Equal(1, count);
        Assert.Equal(2, navigator.StackedCount);
        Assert.True(((Form2)navigator.CurrentView!).IsOpen);
    }

    [Fact]
    public static async Task NavigateWhileExecutingAsyncIgnored()
    {
        // Arrange
        var source = new TaskCompletionSource();
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        await navigator.ForwardAsync(typeof(Form1));
        var count = 0;
        navigator.ExecutingChanged += (_, _) => count++;

        // Act
        var task1 = navigator.PushAsync(typeof(WaitForm), new NavigationParameter().SetValue(source.Task));
        var task2 = navigator.PushAsync(typeof(WaitForm), new NavigationParameter().SetValue(source.Task));

        // Assert
        Assert.True(task2.IsCompletedSuccessfully);
        Assert.False(await task2);

        // Act
        source.SetResult();

        // Assert
        Assert.True(await task1);
        Assert.Equal(2, navigator.StackedCount);
        Assert.Equal(2, count);
    }

    [Fact]
    public static async Task NavigateFromEventSupportAsyncIgnored()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        await navigator.ForwardAsync(typeof(Form1));

        // Act
        Assert.True(await navigator.ForwardAsync(typeof(RedirectForm)));

        // Assert
        var form = (RedirectForm)navigator.CurrentView!;
        Assert.Equal([false, false], form.Results);
        Assert.True(form.IsOpen);
        Assert.False(navigator.Executing);
    }

    public sealed class Form1 : MockForm;

    public sealed class Form2 : MockForm;

    public sealed class WaitForm : MockForm, INavigationEventSupportAsync
    {
        public Task OnNavigatingFromAsync(INavigationContext context) => Task.CompletedTask;

        public Task OnNavigatingToAsync(INavigationContext context) => context.Parameter.GetValue<Task>();

        public Task OnNavigatedToAsync(INavigationContext context) => Task.CompletedTask;
    }

    public sealed class RedirectForm : MockForm, INavigatorAware, INavigationEventSupportAsync
    {
        public INavigator Navigator { get; set; } = default!;

        public IList<bool> Results { get; } = [];

        public Task OnNavigatingFromAsync(INavigationContext context) => Task.CompletedTask;

        public async Task OnNavigatingToAsync(INavigationContext context)
        {
            Results.Add(await Navigator.ForwardAsync(typeof(Form1)));
        }

        public async Task OnNavigatedToAsync(INavigationContext context)
        {
            Results.Add(await Navigator.ForwardAsync(typeof(Form1)));
        }
    }
}
