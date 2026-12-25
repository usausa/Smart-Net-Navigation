namespace Smart.Navigation;

using Avalonia.Controls;
using Avalonia.Threading;

using Smart.Mock;

public sealed class AvaloniaNavigationProviderTests
{
    private const string Effect = "Test";

    private static Navigator CreateNavigator(Grid container, Action<AvaloniaNavigationProviderOptions>? setup = null) =>
        new NavigatorConfig()
            .UseAvaloniaNavigationProvider(container, options => setup?.Invoke(options))
            .ToNavigator();

    // ------------------------------------------------------------
    // View
    // ------------------------------------------------------------

    [Fact]
    public void ForwardReplacesView()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new Grid();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));

            // Act
            navigator.Forward(typeof(DetailView));

            // Assert
            Assert.IsType<DetailView>(Assert.Single(container.Children));
            Assert.Same(navigator.CurrentView, container.Children[0]);
        });
    }

    [Fact]
    public void PushHidesPreviousViewAndPopShowsIt()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new Grid();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;

            // Act
            navigator.Push(typeof(DetailView));

            // Assert
            Assert.Equal(2, container.Children.Count);
            Assert.False(menu.IsVisible);

            // Act
            navigator.Pop();

            // Assert
            Assert.Same(menu, Assert.Single(container.Children));
            Assert.True(menu.IsVisible);
        });
    }

    [Fact]
    public void ExitRemovesAllViews()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new Grid();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));
            navigator.Push(typeof(DetailView));

            // Act
            navigator.Exit();

            // Assert
            Assert.Empty(container.Children);
        });
    }

    [Fact]
    public void ForwardThrowsForTypeThatIsNotControl()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var navigator = CreateNavigator(new Grid());

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(DisposableModel)));
        });
    }

    // ------------------------------------------------------------
    // DataContext
    // ------------------------------------------------------------

    [Fact]
    public void CloseDisposesViewAndDataContext()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var navigator = CreateNavigator(new Grid());
            navigator.Forward(typeof(DisposableView));
            var view = (DisposableView)navigator.CurrentView!;
            var model = new DisposableModel();
            view.DataContext = model;

            // Act
            navigator.Forward(typeof(MenuView));

            // Assert
            Assert.True(view.IsDisposed);
            Assert.True(model.IsDisposed);
            Assert.Null(view.DataContext);
        });
    }

    [Fact]
    public void CloseDoesNotDisposeInheritedDataContext()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var model = new DisposableModel();
            var navigator = CreateNavigator(new Grid { DataContext = model });
            navigator.Forward(typeof(MenuView));

            // Assert
            Assert.Same(model, ((MenuView)navigator.CurrentView!).DataContext);
            Assert.Null(navigator.CurrentTarget);

            // Act
            navigator.Forward(typeof(DetailView));

            // Assert
            Assert.False(model.IsDisposed);
        });
    }

    // ------------------------------------------------------------
    // Focus
    // ------------------------------------------------------------

    [Fact]
    public void PopRestoresFocusedElement()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var window = new TestWindow();
            var navigator = CreateNavigator(window.Container);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            window.Focus(menu.Second);

            // Act
            navigator.Push(typeof(DetailView));
            window.Focus(((DetailView)navigator.CurrentView!).First);
            navigator.Pop();

            // Assert
            Assert.Same(menu.Second, window.FocusedElement);
        });
    }

    [Fact]
    public void PopDoesNotRestoreFocusWhenDisabled()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var window = new TestWindow();
            var navigator = CreateNavigator(window.Container, static options => options.RestoreFocus = false);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            window.Focus(menu.Second);

            // Act
            navigator.Push(typeof(DetailView));
            window.Focus(((DetailView)navigator.CurrentView!).First);
            navigator.Pop();

            // Assert
            Assert.NotSame(menu.Second, window.FocusedElement);
        });
    }

    [Fact]
    public void PopDoesNotRestoreFocusOutsideView()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var window = new TestWindow();
            var container = new Grid();
            var outside = new TextBox();
            window.Container.Children.Add(container);
            window.Container.Children.Add(outside);
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));
            window.Focus(outside);

            // Act
            navigator.Push(typeof(DetailView));
            window.Focus(((DetailView)navigator.CurrentView!).First);
            navigator.Pop();

            // Assert
            Assert.NotSame(outside, window.FocusedElement);
        });
    }

    [Fact]
    public Task PopAsyncRestoresElementFocusedBeforeEffect()
    {
        return UiThread.RunAsync(static async () =>
        {
            // Arrange
            using var window = new TestWindow();
            var effect = new WaitingEffect();
            var navigator = CreateNavigator(window.Container, options => options.RegisterEffect(Effect, effect));
            await navigator.ForwardAsync(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            window.Focus(menu.Second);

            // Act
            var task = navigator.PushAsync(typeof(DetailView), new NavigationParameter().WithEffect(Effect));
            window.Focus(((DetailView)window.Container.Children[1]).First);
            effect.Complete();
            await task;
            await navigator.PopAsync();

            // Assert
            Assert.Same(menu.Second, window.FocusedElement);
        });
    }

    [Fact]
    public void GroupPushRestoresFocusedElement()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var window = new TestWindow();
            var navigator = CreateNavigator(window.Container);
            navigator.GroupPush(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            window.Focus(menu.Second);
            navigator.GroupPush(typeof(DetailView));
            var detail = (DetailView)navigator.CurrentView!;
            window.Focus(detail.Second);

            // Act
            navigator.GroupPush(typeof(MenuView));

            // Assert
            Assert.Same(menu.Second, window.FocusedElement);

            // Act
            navigator.GroupPush(typeof(DetailView));

            // Assert
            Assert.Same(detail.Second, window.FocusedElement);
        });
    }

    [Fact]
    public Task ForwardFocusesFirstElementWhenFocusedViewIsClosed()
    {
        return UiThread.RunAsync(static async () =>
        {
            // Arrange
            using var window = new TestWindow();
            var navigator = CreateNavigator(window.Container);
            await navigator.ForwardAsync(typeof(MenuView));
            window.Focus(((MenuView)navigator.CurrentView!).Second);

            // Act
            await navigator.ForwardAsync(typeof(DetailView));
            await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Background);

            // Assert
            Assert.Same(((DetailView)navigator.CurrentView!).First, window.FocusedElement);
        });
    }

    [Fact]
    public Task ForwardKeepsFocusSetByNewView()
    {
        return UiThread.RunAsync(static async () =>
        {
            // Arrange
            using var window = new TestWindow();
            var navigator = CreateNavigator(window.Container);
            await navigator.ForwardAsync(typeof(MenuView));
            window.Focus(((MenuView)navigator.CurrentView!).Second);

            // Act
            await navigator.ForwardAsync(typeof(DetailView));
            var detail = (DetailView)navigator.CurrentView!;
            window.Focus(detail.Second);
            await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Background);

            // Assert
            Assert.Same(detail.Second, window.FocusedElement);
        });
    }

    // ------------------------------------------------------------
    // Effect
    // ------------------------------------------------------------

    [Fact]
    public Task EffectStopsInputWhilePlaying()
    {
        return UiThread.RunAsync(static async () =>
        {
            // Arrange
            var container = new Grid();
            var effect = new WaitingEffect();
            var navigator = CreateNavigator(container, options => options.RegisterEffect(Effect, effect));
            await navigator.ForwardAsync(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.IsHitTestVisible = false;

            // Act
            var task = navigator.PushAsync(typeof(DetailView), new NavigationParameter().WithEffect(Effect));
            var detail = (DetailView)container.Children[1];

            // Assert
            Assert.False(detail.IsHitTestVisible);

            // Act
            effect.Complete();
            await task;

            // Assert
            Assert.True(detail.IsHitTestVisible);
            Assert.False(menu.IsHitTestVisible);
        });
    }

    [Fact]
    public Task EffectIsPlayedForEachPhase()
    {
        return UiThread.RunAsync(static async () =>
        {
            // Arrange
            var effect = new WaitingEffect();
            effect.Complete();
            var navigator = CreateNavigator(new Grid(), options => options.RegisterEffect(Effect, effect));
            await navigator.ForwardAsync(typeof(MenuView));

            // Act
            await navigator.PushAsync(typeof(DetailView), new NavigationParameter().WithEffect(Effect));
            await navigator.PopAsync(new NavigationParameter().WithEffect(Effect));

            // Assert
            Assert.Equal(
                [
                    (typeof(DetailView), AvaloniaNavigationEffectPhase.Open),
                    (typeof(MenuView), AvaloniaNavigationEffectPhase.Deactivate),
                    (typeof(MenuView), AvaloniaNavigationEffectPhase.Activate),
                    (typeof(DetailView), AvaloniaNavigationEffectPhase.Close)
                ],
                effect.Calls);
        });
    }

    [Theory]
    [InlineData(AvaloniaEffect.None)]
    [InlineData(AvaloniaEffect.Forward)]
    [InlineData(AvaloniaEffect.Back)]
    [InlineData(AvaloniaEffect.Push)]
    [InlineData(AvaloniaEffect.Pop)]
    [InlineData(AvaloniaEffect.Fade)]
    public Task StandardEffectRestoresView(string effect)
    {
        return UiThread.RunAsync(async () =>
        {
            // Arrange
            using var window = new TestWindow();
            var navigator = CreateNavigator(window.Container);
            await navigator.ForwardAsync(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;

            // Act
            await navigator.PushAsync(typeof(DetailView), new NavigationParameter().WithEffect(effect));

            // Assert
            Assert.Equal(2, window.Container.Children.Count);
            Assert.False(menu.IsVisible);

            // Act
            await navigator.PopAsync(new NavigationParameter().WithEffect(effect));

            // Assert
            Assert.Same(menu, Assert.Single(window.Container.Children));
            Assert.True(menu.IsVisible);
            Assert.Equal(1, menu.Opacity);
            Assert.Equal(0, menu.ZIndex);
            Assert.True(menu.RenderTransform is null || menu.RenderTransform.Value.IsIdentity);
        });
    }
}
