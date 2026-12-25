namespace Smart.Navigation.Strategies;

using Smart.Mock;

public sealed class GroupPopStrategyTests
{
    // ------------------------------------------------------------
    // Navigate
    // ------------------------------------------------------------

    [Fact]
    public static void GropedPop()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;
        form1.Focused = "text1";

        navigator.GroupPush(typeof(FormA1));
        var formA1 = (FormA1)navigator.CurrentView!;

        navigator.GroupPush(typeof(FormA2));
        var formA2 = (FormA2)navigator.CurrentView!;

        navigator.GroupPop();

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        Assert.Same(form1, navigator.CurrentView);
        Assert.True(form1.IsVisible);
        Assert.Equal("text1", form1.Focused);
        Assert.False(formA1.IsOpen);
        Assert.False(formA2.IsOpen);

        Assert.Equal(typeof(FormA2), context.Value.FromId);
        Assert.Equal(typeof(Form1), context.Value.ToId);
        Assert.True(context.Value.Attribute.IsRestore());
    }

    [Fact]
    public static void GropedPopLeaveLast()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));

        navigator.GroupPush(typeof(FormA1));
        var formA1 = (FormA1)navigator.CurrentView!;

        navigator.GroupPush(typeof(FormA2));
        var formA2 = (FormA2)navigator.CurrentView!;

        navigator.GroupPop(true);

        // Assert
        Assert.Equal(2, navigator.StackedCount);
        Assert.Same(formA1, navigator.CurrentView);
        Assert.True(formA1.IsVisible);
        Assert.False(formA2.IsOpen);

        Assert.Equal(typeof(FormA2), context.Value.FromId);
        Assert.Equal(typeof(FormA1), context.Value.ToId);
        Assert.True(context.Value.Attribute.IsRestore());
    }

    [Fact]
    public static void GropedPopLeaveLastNoOperation()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(Form1));
        navigator.GroupPush(typeof(FormA1));

        // Act & Assert
        Assert.False(navigator.GroupPop(true));
    }

    [Fact]
    public static void GroupPopClosesWholeGroup()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;

        navigator.GroupPush(typeof(FormA1));
        var formA1 = (FormA1)navigator.CurrentView!;

        navigator.GroupPush(typeof(FormA2));
        var formA2 = (FormA2)navigator.CurrentView!;

        navigator.GroupPush(typeof(FormA3));
        var formA3 = (FormA3)navigator.CurrentView!;

        navigator.GroupPop();

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        Assert.Same(form1, navigator.CurrentView);
        Assert.True(form1.IsVisible);
        Assert.False(formA1.IsOpen);
        Assert.False(formA2.IsOpen);
        Assert.False(formA3.IsOpen);
    }

    [Fact]
    public static void GroupPopLeaveLastClosesOthersOfGroup()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(Form1));

        navigator.GroupPush(typeof(FormA1));
        var formA1 = (FormA1)navigator.CurrentView!;

        navigator.GroupPush(typeof(FormA2));
        var formA2 = (FormA2)navigator.CurrentView!;

        navigator.GroupPush(typeof(FormA3));
        var formA3 = (FormA3)navigator.CurrentView!;

        navigator.GroupPop(true);

        // Assert
        Assert.Equal(2, navigator.StackedCount);
        Assert.Same(formA1, navigator.CurrentView);
        Assert.True(formA1.IsVisible);
        Assert.False(formA2.IsOpen);
        Assert.False(formA3.IsOpen);
    }

    [Fact]
    public static void GroupPopKeepsViewsUnderGroup()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(FormA1));
        var formA1 = (FormA1)navigator.CurrentView!;

        navigator.Push(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;

        navigator.Push(typeof(FormA2));
        var formA2 = (FormA2)navigator.CurrentView!;

        navigator.GroupPop();

        // Assert
        Assert.Equal(2, navigator.StackedCount);
        Assert.Same(form1, navigator.CurrentView);
        Assert.True(form1.IsVisible);
        Assert.True(formA1.IsOpen);
        Assert.False(formA2.IsOpen);
    }

    [Fact]
    public static void GropedPopWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));
        navigator.GroupPush(typeof(FormA1));
        navigator.GroupPush(typeof(FormA2));
        navigator.GroupPop(new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    [Fact]
    public static void GropedPopLeaveLastWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        navigator.Forward(typeof(Form1));
        navigator.GroupPush(typeof(FormA1));
        navigator.GroupPush(typeof(FormA2));
        navigator.GroupPop(true, new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    // ------------------------------------------------------------
    // Async
    // ------------------------------------------------------------

    [Fact]
    public static async Task TestNavigatorGropedPopAsync()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        await navigator.ForwardAsync(typeof(Form1));
        await navigator.GroupPushAsync(typeof(FormA1));
        await navigator.GroupPushAsync(typeof(FormA2));
        await navigator.GroupPopAsync();

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        Assert.Equal(typeof(Form1), navigator.CurrentViewId);
    }

    [Fact]
    public static async Task TestNavigatorGropedPopLeaveLastAsync()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        await navigator.ForwardAsync(typeof(Form1));
        await navigator.GroupPushAsync(typeof(FormA1));
        await navigator.GroupPushAsync(typeof(FormA2));
        await navigator.GroupPopAsync(true);

        // Assert
        Assert.Equal(2, navigator.StackedCount);
        Assert.Equal(typeof(FormA1), navigator.CurrentViewId);
    }

    [Fact]
    public static async Task TestNavigatorGropedPopAsyncWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        await navigator.ForwardAsync(typeof(Form1));
        await navigator.GroupPushAsync(typeof(FormA1));
        await navigator.GroupPushAsync(typeof(FormA2));
        await navigator.GroupPopAsync(new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    [Fact]
    public static async Task TestNavigatorGropedPopAsyncLeaveLastWithParameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        var context = new Holder<INavigationContext>();
        navigator.Navigating += (_, args) => { context.Value = args.Context; };

        // Act
        await navigator.ForwardAsync(typeof(Form1));
        await navigator.GroupPushAsync(typeof(FormA1));
        await navigator.GroupPushAsync(typeof(FormA2));
        await navigator.GroupPopAsync(true, new NavigationParameter().SetValue("test"));

        // Assert
        Assert.NotNull(context.Value);
        Assert.Equal("test", context.Value.Parameter.GetValue<string>());
    }

    [Fact]
    public static async Task GroupPopAsyncPlaysEffect()
    {
        // Arrange
        var recorder = new EventRecorder();
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(new MockAsyncFormNavigationProvider(recorder))
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));
        var form1 = (Form1)navigator.CurrentView!;
        form1.Focused = "text1";

        await navigator.GroupPushAsync(typeof(FormA1));
        await navigator.GroupPushAsync(typeof(FormA2));

        // Act
        recorder.Events.Clear();
        await navigator.GroupPopAsync(new NavigationParameter().WithEffect("Fade"));

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        Assert.Equal("text1", form1.Focused);
        Assert.Equal(["Activate:Form1:Fade", "Close:FormA1:Fade", "Close:FormA2:Fade"], recorder.Events);
    }

    [Theory]
    [InlineData("Activate:Form1")]
    [InlineData("Close:FormA1")]
    [InlineData("Close:FormA2")]
    public static async Task GroupPopAsyncWaitsEffect(string effect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));
        await navigator.GroupPushAsync(typeof(FormA1));
        await navigator.GroupPushAsync(typeof(FormA2));

        // Act
        var source = new TaskCompletionSource();
        provider.WaitingEffects[effect] = source;
        var task = navigator.GroupPopAsync();

        // Assert
        Assert.False(task.IsCompleted);
        Assert.True(navigator.Executing);

        // Act
        source.SetResult();

        // Assert
        Assert.True(await task);
        Assert.Equal(1, navigator.StackedCount);
        Assert.False(navigator.Executing);
    }

    [Theory]
    [InlineData("Activate:Form1")]
    [InlineData("Close:FormA1")]
    [InlineData("Close:FormA2")]
    public static async Task GroupPopAsyncWaitsAllEffects(string lastEffect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));
        await navigator.GroupPushAsync(typeof(FormA1));
        await navigator.GroupPushAsync(typeof(FormA2));

        provider.WaitingEffects["Activate:Form1"] = new TaskCompletionSource();
        provider.WaitingEffects["Close:FormA1"] = new TaskCompletionSource();
        provider.WaitingEffects["Close:FormA2"] = new TaskCompletionSource();

        // Act
        var task = navigator.GroupPopAsync();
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
        Assert.False(navigator.Executing);
    }

    [Theory]
    [InlineData("Activate:Form1")]
    [InlineData("Close:FormA1")]
    [InlineData("Close:FormA2")]
    public static async Task GroupPopAsyncThrowsWhenEffectFailed(string effect)
    {
        // Arrange
        var provider = new MockAsyncFormNavigationProvider(new EventRecorder());
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .UseProvider(provider)
            .ToNavigator();

        await navigator.ForwardAsync(typeof(Form1));
        await navigator.GroupPushAsync(typeof(FormA1));
        await navigator.GroupPushAsync(typeof(FormA2));

        var source = new TaskCompletionSource();
        source.SetException(new NotSupportedException());
        provider.WaitingEffects[effect] = source;

        // Act & Assert
        await Assert.ThrowsAsync<NotSupportedException>(navigator.GroupPopAsync);
        Assert.False(navigator.Executing);
    }

    // ------------------------------------------------------------
    // Failed
    // ------------------------------------------------------------

    [Fact]
    public static void GropedPopFailed1()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => navigator.GroupPop());
    }

    [Fact]
    public static void GropedPopFailed2()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act & Assert
        navigator.Forward(typeof(Form1));
        Assert.Throws<InvalidOperationException>(() => navigator.GroupPop());
    }

    [Fact]
    public static void GropedPopFailed3()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act & Assert
        navigator.GroupPush(typeof(FormA1));
        Assert.Throws<InvalidOperationException>(() => navigator.GroupPop());
    }

    [Fact]
    public static void GroupPopFailedWithoutOtherView()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        navigator.GroupPush(typeof(FormA1));
        navigator.GroupPush(typeof(FormA2));
        navigator.GroupPush(typeof(FormA3));
        var formA3 = (FormA3)navigator.CurrentView!;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => navigator.GroupPop());
        Assert.Equal(3, navigator.StackedCount);
        Assert.True(formA3.IsVisible);
    }

    // ------------------------------------------------------------
    // Mock
    // ------------------------------------------------------------

    public enum Group
    {
        A,
        B,
        C
    }

    public sealed class Form1 : MockForm;

    public sealed class Form2 : MockForm;

    [Group(Group.A)]
    public sealed class FormA1 : MockForm;

    [Group(Group.A)]
    public sealed class FormA2 : MockForm;

    [Group(Group.A)]
    public sealed class FormA3 : MockForm;

    [Group(Group.B)]
    public sealed class FormB1 : MockForm;

    [Group(Group.B)]
    public sealed class FormB2 : MockForm;

    [Group(Group.C)]
    public sealed class FormC1 : MockForm;

    [Group(Group.C)]
    public sealed class FormC2 : MockForm;
}
