namespace Smart.Navigation;

using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

using Smart.Mock;

public sealed class MauiNavigationProviderTests
{
    private const string Effect = "Test";

    private static Navigator CreateNavigator(AbsoluteLayout container, Action<MauiNavigationProviderOptions>? setup = null) =>
        new NavigatorConfig()
            .UseMauiNavigationProvider(container, options => setup?.Invoke(options))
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
            var container = new AbsoluteLayout();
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
            var container = new AbsoluteLayout();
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
            var container = new AbsoluteLayout();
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
    public void CloseClearsBehaviorsAndTriggers()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.Behaviors.Add(new TestBehavior());
            menu.First.Behaviors.Add(new TestBehavior());
            menu.First.Triggers.Add(new Trigger(typeof(Entry)) { Property = VisualElement.IsEnabledProperty, Value = false });

            // Act
            navigator.Forward(typeof(DetailView));

            // Assert
            Assert.Empty(menu.Behaviors);
            Assert.Empty(menu.First.Behaviors);
            Assert.Empty(menu.First.Triggers);
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CloseDisconnectsHandlersOnlyWhenEnabled(bool enabled)
    {
        UiThread.Run(() =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container, options => options.DisconnectHandler = enabled);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;

            // Act
            navigator.Forward(typeof(DetailView));

            // Assert
            Assert.Equal(enabled, menu.Handler is null);
            Assert.Equal(enabled, menu.First.Handler is null);
        });
    }

    [Fact]
    public void ForwardThrowsForTypeThatIsNotView()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(DisposableModel)));
        });
    }

    // ------------------------------------------------------------
    // BindingContext
    // ------------------------------------------------------------

    [Fact]
    public void CloseDisposesViewAndBindingContext()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(DisposableView));
            var view = (DisposableView)navigator.CurrentView!;
            var model = new DisposableModel();
            view.BindingContext = model;

            // Act
            navigator.Forward(typeof(MenuView));

            // Assert
            Assert.True(view.IsDisposed);
            Assert.True(model.IsDisposed);
            Assert.Null(view.BindingContext);
        });
    }

    [Fact]
    public void CloseDoesNotDisposeInheritedBindingContext()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var model = new DisposableModel();
            var navigator = CreateNavigator(new AbsoluteLayout { BindingContext = model });
            navigator.Forward(typeof(MenuView));

            // Assert
            Assert.Same(model, ((MenuView)navigator.CurrentView!).BindingContext);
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
    public void PopRestoresFocusedView()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.Second.Focus();

            // Act
            navigator.Push(typeof(DetailView));
            ((DetailView)navigator.CurrentView!).First.Focus();
            navigator.Pop();

            // Assert
            Assert.Same(menu.Second, TestHandler.FocusedView);
        });
    }

    [Fact]
    public Task PopAsyncRestoresViewFocusedBeforeEffect()
    {
        return UiThread.RunAsync(static async () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var effect = new WaitingEffect();
            var navigator = CreateNavigator(container, options => options.RegisterEffect(Effect, effect));
            await navigator.ForwardAsync(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.Second.Focus();

            // Act
            var task = navigator.PushAsync(typeof(DetailView), new NavigationParameter().WithEffect(Effect));
            container.Children.OfType<DetailView>().Single().First.Focus();
            effect.Complete();
            await task;
            await navigator.PopAsync();

            // Assert
            Assert.Same(menu.Second, TestHandler.FocusedView);
        });
    }

    [Fact]
    public void PopDoesNotFocusViewWithoutFocusedView()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));

            // Act
            navigator.Push(typeof(DetailView));
            var first = ((DetailView)navigator.CurrentView!).First;
            first.Focus();
            navigator.Pop();

            // Assert
            Assert.Same(first, TestHandler.FocusedView);
        });
    }

    [Fact]
    public void PopDoesNotRestoreFocusWhenDisabled()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container, static options => options.RestoreFocus = false);
            navigator.Forward(typeof(MenuView));
            ((MenuView)navigator.CurrentView!).Second.Focus();

            // Act
            navigator.Push(typeof(DetailView));
            var first = ((DetailView)navigator.CurrentView!).First;
            first.Focus();
            navigator.Pop();

            // Assert
            Assert.Same(first, TestHandler.FocusedView);
        });
    }

    [Fact]
    public void GroupPushRestoresFocusedView()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container);
            navigator.GroupPush(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.Second.Focus();
            navigator.GroupPush(typeof(DetailView));
            var detail = (DetailView)navigator.CurrentView!;
            detail.Second.Focus();

            // Act
            navigator.GroupPush(typeof(MenuView));

            // Assert
            Assert.Same(menu.Second, TestHandler.FocusedView);

            // Act
            navigator.GroupPush(typeof(DetailView));

            // Assert
            Assert.Same(detail.Second, TestHandler.FocusedView);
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
            var container = new AbsoluteLayout();
            var effect = new WaitingEffect();
            var navigator = CreateNavigator(container, options => options.RegisterEffect(Effect, effect));
            await navigator.ForwardAsync(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.InputTransparent = true;

            // Act
            var task = navigator.PushAsync(typeof(DetailView), new NavigationParameter().WithEffect(Effect));

            // Assert
            Assert.Contains(container.Children.OfType<Grid>(), static x => x.ZIndex == Int32.MaxValue);

            // Act
            effect.Complete();
            await task;

            // Assert
            Assert.Equal([menu, navigator.CurrentView], container.Children);
            Assert.True(menu.InputTransparent);
            Assert.False(((DetailView)navigator.CurrentView!).InputTransparent);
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
            var container = new AbsoluteLayout();
            var navigator = CreateNavigator(container, options => options.RegisterEffect(Effect, effect));
            await navigator.ForwardAsync(typeof(MenuView));

            // Act
            await navigator.PushAsync(typeof(DetailView), new NavigationParameter().WithEffect(Effect));
            await navigator.PopAsync(new NavigationParameter().WithEffect(Effect));

            // Assert
            Assert.Equal(
                [
                    (typeof(DetailView), MauiNavigationEffectPhase.Open),
                    (typeof(MenuView), MauiNavigationEffectPhase.Deactivate),
                    (typeof(MenuView), MauiNavigationEffectPhase.Activate),
                    (typeof(DetailView), MauiNavigationEffectPhase.Close)
                ],
                effect.Calls);
        });
    }

    [Theory]
    [InlineData(MauiEffect.None)]
    [InlineData(MauiEffect.Forward)]
    [InlineData(MauiEffect.Back)]
    [InlineData(MauiEffect.Push)]
    [InlineData(MauiEffect.Pop)]
    [InlineData(MauiEffect.Fade)]
    public Task StandardEffectRestoresView(string effect)
    {
        return UiThread.RunAsync(async () =>
        {
            // Arrange
            var container = new AbsoluteLayout { Frame = new Rect(0, 0, 400, 300) };
            var navigator = CreateNavigator(container);
            await navigator.ForwardAsync(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;

            // Act
            await navigator.PushAsync(typeof(DetailView), new NavigationParameter().WithEffect(effect));

            // Assert
            Assert.Equal(2, container.Children.Count);
            Assert.False(menu.IsVisible);

            // Act
            await navigator.PopAsync(new NavigationParameter().WithEffect(effect));

            // Assert
            Assert.Same(menu, Assert.Single(container.Children));
            Assert.True(menu.IsVisible);
            Assert.Equal(1, menu.Opacity);
            Assert.Equal(0, menu.ZIndex);
            Assert.Equal((0, 0), (menu.TranslationX, menu.TranslationY));
        });
    }

    private sealed class TestBehavior : Behavior<View>;
}
