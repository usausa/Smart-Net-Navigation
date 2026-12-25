namespace Smart.Navigation;

using System.ComponentModel;

using Microsoft.Maui.Controls;

using Smart.Mock;

public sealed class NavigationContainerTests
{
    [Fact]
    public void ForwardThrowsWithoutContainer()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var navigator = new NavigatorConfig().UseMauiNavigationProvider().ToNavigator();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(MenuView)));
        });
    }

    [Fact]
    public void AttachesContainerWhenNavigatorIsSetLater()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var navigator = new NavigatorConfig().UseMauiNavigationProvider().ToNavigator();
            var model = new Model();
            var container = new AbsoluteLayout { BindingContext = model };
            container.SetBinding(NavigationContainer.NavigatorProperty, nameof(Model.Navigator));

            // Act
            model.Navigator = navigator;
            navigator.Forward(typeof(MenuView));

            // Assert
            Assert.Same(navigator.CurrentView, Assert.Single(container.Children));
        });
    }

    [Fact]
    public void AttachesContainerWhenNavigatorIsReplaced()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var container = new AbsoluteLayout();
            NavigationContainer.SetNavigator(container, new NavigatorConfig().UseMauiNavigationProvider().ToNavigator());
            var navigator = new NavigatorConfig().UseMauiNavigationProvider().ToNavigator();

            // Act
            NavigationContainer.SetNavigator(container, navigator);
            navigator.Forward(typeof(MenuView));

            // Assert
            Assert.Same(navigator, NavigationContainer.GetNavigator(container));
            Assert.Same(navigator.CurrentView, Assert.Single(container.Children));
        });
    }

    private sealed class Model : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public INavigator? Navigator
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Navigator)));
            }
        }
    }
}
