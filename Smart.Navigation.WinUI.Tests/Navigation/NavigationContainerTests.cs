namespace Smart.Navigation;

using System.ComponentModel;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;

using Smart.Mock;

public sealed class NavigationContainerTests
{
    [Fact]
    public void ForwardThrowsWithoutContainer()
    {
        UiThread.Run(static () =>
        {
            // Arrange
            var navigator = new NavigatorConfig().UseWinUINavigationProvider().ToNavigator();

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
            var navigator = new NavigatorConfig().UseWinUINavigationProvider().ToNavigator();
            var model = new Model();
            var container = new Grid { DataContext = model };
            container.SetBinding(NavigationContainer.NavigatorProperty, new Binding { Path = new PropertyPath(nameof(Model.Navigator)) });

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
            var container = new Grid();
            NavigationContainer.SetNavigator(container, new NavigatorConfig().UseWinUINavigationProvider().ToNavigator());
            var navigator = new NavigatorConfig().UseWinUINavigationProvider().ToNavigator();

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
