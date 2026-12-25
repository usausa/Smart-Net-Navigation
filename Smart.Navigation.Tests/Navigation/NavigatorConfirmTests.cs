namespace Smart.Navigation;

using Smart.Mock;

public sealed class NavigatorConfirmTests
{
    [Fact]
    public static void CanceledByEvent()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        navigator.Confirm += static (_, args) =>
        {
            args.Cancel = args.Context.Parameter.GetValue<bool>("Cancel");
        };

        // Act & Assert
        Assert.False(navigator.Forward(typeof(ToForm), new NavigationParameter().SetValue("Cancel", true)));
        Assert.True(navigator.Forward(typeof(ToForm), new NavigationParameter().SetValue("Cancel", false)));
    }

    [Fact]
    public static void CanceledByInterface()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(CancelForm));

        // Act & Assert
        Assert.False(navigator.Forward(typeof(ToForm), new NavigationParameter().SetValue("CanNavigate", false)));
        Assert.True(navigator.Forward(typeof(ToForm), new NavigationParameter().SetValue("CanNavigate", true)));
    }

    [Fact]
    public async Task TestNavigatorCanceledByAsyncInterface()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        await navigator.ForwardAsync(typeof(CancelForm));

        // Act & Assert
        Assert.False(await navigator.ForwardAsync(typeof(ToForm), new NavigationParameter().SetValue("CanNavigate", false)));
        Assert.True(await navigator.ForwardAsync(typeof(ToForm), new NavigationParameter().SetValue("CanNavigate", true)));
    }

    [Fact]
    public async Task TestNavigatorCanceledByAsyncInterface2()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        await navigator.ForwardAsync(typeof(CancelAsyncForm));

        // Act & Assert
        Assert.False(await navigator.ForwardAsync(typeof(ToForm), new NavigationParameter().SetValue("CanNavigate", false)));
        Assert.True(await navigator.ForwardAsync(typeof(ToForm), new NavigationParameter().SetValue("CanNavigate", true)));
    }

    [Fact]
    public static void CanceledByInterfaceWithAsyncInterface()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(CancelBothForm));

        // Act & Assert
        Assert.False(navigator.Forward(typeof(ToForm), new NavigationParameter().SetValue("CanNavigate", false)));
        Assert.True(navigator.Forward(typeof(ToForm), new NavigationParameter().SetValue("CanNavigate", true)));
    }

    [Fact]
    public static void NavigateFromAsyncInterfaceFailed()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        navigator.Forward(typeof(WaitForm));
        var form = (WaitForm)navigator.CurrentView!;

        // Act
        Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(ToForm)));

        // Assert
        Assert.Same(form, navigator.CurrentView);
        Assert.True(form.IsOpen);
        Assert.Equal(0, form.ConfirmCount);
        Assert.False(navigator.Executing);
    }

    [Fact]
    public async Task ConfirmEventCalledOnceByAsyncNavigation()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        var count = 0;
        navigator.Confirm += (_, _) => count++;

        // Act
        await navigator.ForwardAsync(typeof(ToForm));

        // Assert
        Assert.Equal(1, count);
    }

    // ------------------------------------------------------------
    // Executing
    // ------------------------------------------------------------

    [Fact]
    public static void NavigateWhileConfirmingIgnored()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        navigator.Forward(typeof(ToForm));
        var count = 0;
        navigator.Confirm += (_, _) =>
        {
            count++;
            if (count == 1)
            {
                Assert.True(navigator.Executing);
                Assert.False(navigator.Push(typeof(ToForm)));
                Assert.False(navigator.Exit());
            }
        };

        // Act
        Assert.True(navigator.Push(typeof(ToForm)));

        // Assert
        Assert.Equal(1, count);
        Assert.Equal(2, navigator.StackedCount);
        Assert.False(navigator.Executing);
    }

    [Fact]
    public static async Task NavigateWhileConfirmingAsyncIgnored()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        await navigator.ForwardAsync(typeof(WaitForm));
        var form = (WaitForm)navigator.CurrentView!;

        // Act
        var task = navigator.PushAsync(typeof(ToForm));

        // Assert
        Assert.True(navigator.Executing);
        Assert.False(await navigator.PushAsync(typeof(ToForm)));
        Assert.False(navigator.Exit());
        Assert.Equal(1, form.ConfirmCount);

        // Act
        form.Source.SetResult(true);

        // Assert
        Assert.True(await task);
        Assert.Equal(2, navigator.StackedCount);
        Assert.False(navigator.Executing);
    }

    [Fact]
    public static void NavigateWhileExecutingNotConfirmed()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        var count = 0;
        navigator.Confirm += (_, _) => count++;
        navigator.Navigating += (_, _) =>
        {
            if (count == 1)
            {
                Assert.False(navigator.Forward(typeof(ToForm)));
            }
        };

        // Act
        navigator.Forward(typeof(ToForm));

        // Assert
        Assert.Equal(1, count);
    }

    [Fact]
    public static async Task NavigateWhileExecutingAsyncNotConfirmed()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        var count = 0;
        navigator.Confirm += (_, _) => count++;
        var task = Task.FromResult(true);
        navigator.Navigating += (_, _) =>
        {
            if (count == 1)
            {
                task = navigator.ForwardAsync(typeof(ToForm));
            }
        };

        // Act
        await navigator.ForwardAsync(typeof(ToForm));

        // Assert
        Assert.False(await task);
        Assert.Equal(1, count);
    }

    [Fact]
    public static void NavigateAfterConfirmThrown()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        navigator.Confirm += static (_, args) => args.Context.Parameter.GetValue<Action>().Invoke();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(ToForm), new NavigationParameter().SetValue<Action>(static () => throw new InvalidOperationException("Test"))));
        Assert.False(navigator.Executing);
        Assert.True(navigator.Forward(typeof(ToForm), new NavigationParameter().SetValue<Action>(static () => { })));
    }

    [Fact]
    public static async Task NavigateAfterConfirmAsyncThrown()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        await navigator.ForwardAsync(typeof(WaitForm));
        ((WaitForm)navigator.CurrentView!).Source.SetException(new InvalidOperationException("Test"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => navigator.ForwardAsync(typeof(ToForm)));
        Assert.False(navigator.Executing);
        Assert.True(await navigator.ForwardAsync(typeof(ToForm)));
    }

    public sealed class ToForm : MockForm;

    public sealed class CancelForm : MockForm, IConfirmRequest
    {
        public bool CanNavigate(INavigationContext context)
        {
            return context.Parameter.GetValue<bool>("CanNavigate");
        }
    }

    public sealed class CancelBothForm : MockForm, IConfirmRequest, IConfirmRequestAsync
    {
        public bool CanNavigate(INavigationContext context)
        {
            return context.Parameter.GetValue<bool>("CanNavigate");
        }

        public Task<bool> CanNavigateAsync(INavigationContext context)
        {
            return Task.FromResult(CanNavigate(context));
        }
    }

    public sealed class WaitForm : MockForm, IConfirmRequestAsync
    {
        public TaskCompletionSource<bool> Source { get; } = new();

        public int ConfirmCount { get; private set; }

        public Task<bool> CanNavigateAsync(INavigationContext context)
        {
            ConfirmCount++;
            return ConfirmCount == 1 ? Source.Task : Task.FromResult(true);
        }
    }

    public sealed class CancelAsyncForm : MockForm, IConfirmRequestAsync
    {
        public async Task<bool> CanNavigateAsync(INavigationContext context)
        {
            await Task.Delay(0);
            return context.Parameter.GetValue<bool>("CanNavigate");
        }
    }
}
