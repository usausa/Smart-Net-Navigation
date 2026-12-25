namespace Smart.Navigation;

public static class NavigationContainer
{
    public static readonly BindableProperty NavigatorProperty = BindableProperty.CreateAttached(
        "Navigator",
        typeof(INavigator),
        typeof(NavigationContainer),
        null,
        propertyChanged: HandlePropertyChanged);

    public static INavigator? GetNavigator(BindableObject obj) => (INavigator?)obj.GetValue(NavigatorProperty);

    public static void SetNavigator(BindableObject obj, INavigator? value) => obj.SetValue(NavigatorProperty, value);

    private static void HandlePropertyChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        if ((bindable is AbsoluteLayout layout) && (newValue is INavigatorComponentSource componentSource))
        {
            var updateContainer = componentSource.Components.Get<IUpdateContainer>();
            updateContainer.Attach(layout);
        }
    }
}
