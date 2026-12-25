namespace Smart.Navigation.Strategies;

using Smart.Mock;

public sealed class ForwardStrategyTests
{
    // ------------------------------------------------------------
    // Navigate
    // ------------------------------------------------------------

    [Fact]
    public static void Forward()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        var form1 = (MockForm)navigator.CurrentView!;
        Assert.Equal(typeof(Form1), form1.GetType());
        Assert.True(form1.IsOpen);

        Assert.Null(context.Value.FromId);
        Assert.Equal(typeof(Form1), context.Value.ToId);
        Assert.Equal(NavigationAttributes.None, context.Value.Attribute);

        // Act
        navigator.Forward(typeof(Form2));

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        var form2 = (MockForm)navigator.CurrentView!;
        Assert.Equal(typeof(Form2), form2.GetType());
        Assert.True(form2.IsOpen);
        Assert.False(form1.IsOpen);

        Assert.Equal(typeof(Form1), context.Value.FromId);
        Assert.Equal(typeof(Form2), context.Value.ToId);
        Assert.Equal(NavigationAttributes.None, context.Value.Attribute);
    }

    [Fact]
    public static void ForwardWithStacked()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(Form1));
        navigator.Push(typeof(Form2));
        navigator.Forward(typeof(Form3));

        // Assert
        Assert.Equal(2, navigator.StackedCount);
        var form3 = (MockForm)navigator.CurrentView!;
        Assert.Equal(typeof(Form3), form3.GetType());
        Assert.True(form3.IsOpen);
    }

    [Fact]
    public static void ForwardWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));

        navigator.Forward(typeof(Form2), new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    // ------------------------------------------------------------
    // Async
    // ------------------------------------------------------------

    [Fact]
    public async Task TestNavigatorForwardAsync()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        await navigator.ForwardAsync(typeof(Form1));

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        Assert.Equal(typeof(Form1), navigator.CurrentViewId);

        // Act
        await navigator.ForwardAsync(typeof(Form2));

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        Assert.Equal(typeof(Form2), navigator.CurrentViewId);
    }

    [Fact]
    public async Task TestNavigatorForwardAsyncWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        await navigator.ForwardAsync(typeof(Form1));

        await navigator.ForwardAsync(typeof(Form2), new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    [Theory]
    [InlineData("Open:Form2")]
    [InlineData("Close:Form1")]
    public static async Task ForwardAsyncWaitsEffect(string effect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));

        // Act
        var source = new TaskCompletionSource();
        provider.WaitingEffects[effect] = source;
        var task = navigator.ForwardAsync(typeof(Form2));

        // Assert
        Assert.False(task.IsCompleted);
        Assert.True(navigator.Executing);

        // Act
        source.SetResult();

        // Assert
        Assert.True(await task);
        Assert.Equal(1, navigator.StackedCount);
        Assert.IsType<Form2>(navigator.CurrentView);
        Assert.False(navigator.Executing);
    }

    [Theory]
    [InlineData("Open:Form2")]
    [InlineData("Close:Form1")]
    public static async Task ForwardAsyncWaitsAllEffects(string lastEffect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));

        provider.WaitingEffects["Open:Form2"] = new TaskCompletionSource();
        provider.WaitingEffects["Close:Form1"] = new TaskCompletionSource();

        // Act
        var task = navigator.ForwardAsync(typeof(Form2));
        foreach (var source in provider.WaitingEffects.Where(x => x.Key != lastEffect).Select(static x => x.Value))
        {
            source.SetResult();
        }

        // Assert
        Assert.False(task.IsCompleted);
        Assert.True(navigator.Executing);

        // Act
        provider.WaitingEffects[lastEffect].SetResult();

        // Assert
        Assert.True(await task);
        Assert.Equal(1, navigator.StackedCount);
        Assert.IsType<Form2>(navigator.CurrentView);
        Assert.False(navigator.Executing);
    }

    [Theory]
    [InlineData("Open:Form2")]
    [InlineData("Close:Form1")]
    public static async Task ForwardAsyncThrowsWhenEffectFailed(string effect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));

        var source = new TaskCompletionSource();
        source.SetException(new NotSupportedException());
        provider.WaitingEffects[effect] = source;

        // Act & Assert
        await Assert.ThrowsAsync<NotSupportedException>(() => navigator.ForwardAsync(typeof(Form2)));
        Assert.False(navigator.Executing);
    }

    // ------------------------------------------------------------
    // Mock
    // ------------------------------------------------------------

    public sealed class Form1 : MockForm;

    public sealed class Form2 : MockForm;

    public sealed class Form3 : MockForm;
}
