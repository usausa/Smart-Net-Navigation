namespace Smart.Navigation;

using System.Drawing;
using System.Windows.Forms;

using Smart.Mock;

public sealed class WindowsFormsNavigationProviderTests
{
    private static Navigator CreateNavigator(Control container, Action<WindowsFormsNavigationProviderOptions>? setup = null) =>
        new NavigatorConfig()
            .UseWindowsFormsNavigationProvider(container, options => setup?.Invoke(options))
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
            using var container = new Panel();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;

            // Act
            navigator.Forward(typeof(DetailView));

            // Assert
            Assert.IsType<DetailView>(Assert.Single(container.Controls));
            Assert.Same(navigator.CurrentView, container.Controls[0]);
            Assert.True(menu.IsDisposed);
        });
    }

    [Fact]
    public void PushHidesPreviousViewAndPopShowsIt()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var form = new TestForm();
            var navigator = CreateNavigator(form.Panel);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;

            // Act
            navigator.Push(typeof(DetailView));

            // Assert
            Assert.Equal(2, form.Panel.Controls.Count);
            Assert.False(menu.Visible);

            // Act
            navigator.Pop();

            // Assert
            Assert.Same(menu, Assert.Single(form.Panel.Controls));
            Assert.True(menu.Visible);
        });
    }

    [Fact]
    public void ExitRemovesAllViews()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var container = new Panel();
            var navigator = CreateNavigator(container);
            navigator.Forward(typeof(MenuView));
            navigator.Push(typeof(DetailView));

            // Act
            navigator.Exit();

            // Assert
            Assert.Empty(container.Controls);
        });
    }

    [Fact]
    public void ForwardThrowsForTypeThatIsNotControl()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var container = new Panel();
            var navigator = CreateNavigator(container);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(ToolTip)));
        });
    }

    [Fact]
    public void ViewFollowsContainerSize()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var container = new Panel();
            container.Size = new Size(400, 300);
            var navigator = CreateNavigator(container);

            // Act
            navigator.Forward(typeof(MenuView));

            // Assert
            var menu = (MenuView)navigator.CurrentView!;
            Assert.Equal(new Size(400, 300), menu.Size);

            // Act
            container.Size = new Size(500, 200);

            // Assert
            Assert.Equal(new Size(500, 200), menu.Size);
        });
    }

    [Fact]
    public void ViewKeepsSizeWhenFitToParentIsDisabled()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var container = new Panel();
            container.Size = new Size(400, 300);
            var navigator = CreateNavigator(container, static options => options.FitToParent = false);

            // Act
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            var size = menu.Size;
            container.Size = new Size(500, 200);

            // Assert
            Assert.NotEqual(new Size(400, 300), size);
            Assert.Equal(size, menu.Size);
        });
    }

    // ------------------------------------------------------------
    // Focus
    // ------------------------------------------------------------

    [Fact]
    public void PopRestoresFocusedControl()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var form = new TestForm();
            var navigator = CreateNavigator(form.Panel);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.Second.Focus();

            // Act
            navigator.Push(typeof(DetailView));
            ((DetailView)navigator.CurrentView!).First.Focus();
            navigator.Pop();

            // Assert
            Assert.Same(menu.Second, form.FocusedControl);
        });
    }

    [Fact]
    public void PopDoesNotRestoreFocusWhenDisabled()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var form = new TestForm();
            var navigator = CreateNavigator(form.Panel, static options => options.RestoreFocus = false);
            navigator.Forward(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.Second.Focus();

            // Act
            navigator.Push(typeof(DetailView));
            ((DetailView)navigator.CurrentView!).First.Focus();
            navigator.Pop();

            // Assert
            Assert.NotSame(menu.Second, form.FocusedControl);
        });
    }

    [Fact]
    public void GroupPushRestoresFocusedControl()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            using var form = new TestForm();
            var navigator = CreateNavigator(form.Panel);
            navigator.GroupPush(typeof(MenuView));
            var menu = (MenuView)navigator.CurrentView!;
            menu.Second.Focus();
            navigator.GroupPush(typeof(DetailView));
            var detail = (DetailView)navigator.CurrentView!;
            detail.Second.Focus();

            // Act
            navigator.GroupPush(typeof(MenuView));

            // Assert
            Assert.Same(menu.Second, form.FocusedControl);

            // Act
            navigator.GroupPush(typeof(DetailView));

            // Assert
            Assert.Same(detail.Second, form.FocusedControl);
        });
    }
}
