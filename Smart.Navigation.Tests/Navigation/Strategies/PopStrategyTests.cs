namespace Smart.Navigation.Strategies;

using Smart.Mock;

public sealed class PopStrategyTests
{
    // ------------------------------------------------------------
    // Navigate
    // ------------------------------------------------------------

    [Fact]
    public static void Pop()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));

        var form1 = (MockForm)navigator.CurrentView!;
        form1.Focused = "text1";

        navigator.Push(typeof(Form2));
        navigator.Pop();

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        var form1B = (MockForm)navigator.CurrentView!;
        Assert.Same(form1, form1B);
        Assert.Equal(typeof(Form1), form1B.GetType());
        Assert.True(form1B.IsOpen);
        Assert.True(form1B.IsVisible);
        Assert.Equal("text1", form1B.Focused);

        Assert.Equal(typeof(Form2), context.Value.FromId);
        Assert.Equal(typeof(Form1), context.Value.ToId);
        Assert.True(context.Value.Attribute.IsRestore());
    }

    [Fact]
    public static void PopMultiple()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));
        navigator.Push(typeof(Form2));
        navigator.Push(typeof(Form3));
        navigator.Pop(2);

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        var form1 = (MockForm)navigator.CurrentView!;
        Assert.Equal(typeof(Form1), form1.GetType());
        Assert.True(form1.IsOpen);
        Assert.True(form1.IsVisible);

        Assert.Equal(typeof(Form3), context.Value.FromId);
        Assert.Equal(typeof(Form1), context.Value.ToId);
        Assert.True(context.Value.Attribute.IsRestore());
    }

    [Fact]
    public static void PopWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));
        navigator.Push(typeof(Form2));
        navigator.Pop(new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    [Fact]
    public static void PopMultipleWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));
        navigator.Push(typeof(Form2));
        navigator.Push(typeof(Form3));
        navigator.Pop(2, new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    // ------------------------------------------------------------
    // Async
    // ------------------------------------------------------------

    [Fact]
    public async Task TestNavigatorPopAsync()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        await navigator.ForwardAsync(typeof(Form1));
        await navigator.PushAsync(typeof(Form2));
        await navigator.PopAsync();

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        Assert.Equal(typeof(Form1), navigator.CurrentViewId);
    }

    [Fact]
    public async Task TestNavigatorPopAsyncMultiple()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        await navigator.ForwardAsync(typeof(Form1));
        await navigator.PushAsync(typeof(Form2));
        await navigator.PushAsync(typeof(Form3));
        await navigator.PopAsync(2);

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        Assert.Equal(typeof(Form1), navigator.CurrentViewId);
    }

    [Fact]
    public async Task TestNavigatorPopAsyncWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        await navigator.ForwardAsync(typeof(Form1));
        await navigator.PushAsync(typeof(Form2));
        await navigator.PopAsync(new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    [Fact]
    public async Task TestNavigatorPopAsyncMultipleWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        await navigator.ForwardAsync(typeof(Form1));
        await navigator.PushAsync(typeof(Form2));
        await navigator.PushAsync(typeof(Form3));
        await navigator.PopAsync(2, new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    [Theory]
    [InlineData("Activate:Form1")]
    [InlineData("Close:Form2")]
    [InlineData("Close:Form3")]
    public static async Task PopAsyncWaitsEffect(string effect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));
        await navigator.PushAsync(typeof(Form2));
        await navigator.PushAsync(typeof(Form3));

        // Act
        var source = new TaskCompletionSource();
        provider.WaitingEffects[effect] = source;
        var task = navigator.PopAsync(2);

        // Assert
        Assert.False(task.IsCompleted);
        Assert.True(navigator.Executing);

        // Act
        source.SetResult();

        // Assert
        Assert.True(await task);
        Assert.Equal(1, navigator.StackedCount);
        Assert.IsType<Form1>(navigator.CurrentView);
        Assert.False(navigator.Executing);
    }

    [Theory]
    [InlineData("Activate:Form1")]
    [InlineData("Close:Form2")]
    [InlineData("Close:Form3")]
    public static async Task PopAsyncWaitsAllEffects(string lastEffect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));
        await navigator.PushAsync(typeof(Form2));
        await navigator.PushAsync(typeof(Form3));

        provider.WaitingEffects["Activate:Form1"] = new TaskCompletionSource();
        provider.WaitingEffects["Close:Form2"] = new TaskCompletionSource();
        provider.WaitingEffects["Close:Form3"] = new TaskCompletionSource();

        // Act
        var task = navigator.PopAsync(2);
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
        Assert.IsType<Form1>(navigator.CurrentView);
        Assert.False(navigator.Executing);
    }

    [Theory]
    [InlineData("Activate:Form1")]
    [InlineData("Close:Form2")]
    [InlineData("Close:Form3")]
    public static async Task PopAsyncThrowsWhenEffectFailed(string effect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));
        await navigator.PushAsync(typeof(Form2));
        await navigator.PushAsync(typeof(Form3));

        var source = new TaskCompletionSource();
        source.SetException(new NotSupportedException());
        provider.WaitingEffects[effect] = source;

        // Act & Assert
        await Assert.ThrowsAsync<NotSupportedException>(() => navigator.PopAsync(2));
        Assert.False(navigator.Executing);
    }

    [Fact]
    public static void PopFailed()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act & Assert
        navigator.Forward(typeof(Form1));
        navigator.Push(typeof(Form2));
        Assert.Throws<InvalidOperationException>(() => navigator.Pop(2));
    }

    [Fact]
    public static void PopFailed2()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => navigator.Pop(0));
    }

    // ------------------------------------------------------------
    // Mock
    // ------------------------------------------------------------

    public sealed class Form1 : MockForm;

    public sealed class Form2 : MockForm;

    public sealed class Form3 : MockForm;
}
