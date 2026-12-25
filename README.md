# Smart.Navigation .NET - navigation library for .NET

[![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation/)

## What is this ?

* Navigation by control switching.
* Navigation to view by id.
* Multiplatform support.
* MVVM support with WPF, WinUI, MAUI and Avalonia provider.
* Parameter support between target.
* Stacked navigation support.
* Lifecycle event support.
* Cancel event support.
* Plugin support.
* Animation effect support.
* Library integration support.
* Source Generator support.

### Usage example

```csharp
// Config Navigator
navigator = new NavigatorConfig()
    .UseMauiNavigationProvider()
    .UseActivator(resolver)
    .UseIdViewMapper(m => m.AutoRegister(Assembly.GetExecutingAssembly().ExportedTypes))
    .ToNavigator();

// Navigate to view
navigator.Forward(ViewId.Menu);
```

### Example of use in MAUI project

* [template-maui](https://github.com/usausa/template-maui)

## NuGet

| Package | Note |
|-|-|
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation/) | Core library (includes Source Generator) |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.Resolver.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation.Resolver/) | Smart.Resolver integration |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.Extensions.DependencyInjection.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation.Extensions.DependencyInjection/) | Microsoft.Extensions.DependencyInjection integration |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.Maui.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation.Maui/) | MAUI provider |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.Windows.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation.Windows/) | WPF provider |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.WinUI.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation.WinUI/) | WinUI provider |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.Windows.Forms.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation.Windows.Forms/) | Windows Forms provider |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Navigation.Avalonia.svg)](https://www.nuget.org/packages/Usa.Smart.Navigation.Avalonia/) | Avalonia provider |

## Supported platform

### Windows Forms

``Control`` is a container and ``Control`` is a view.

```csharp
navigator = new NavigatorConfig()
    .UseWindowsFormsNavigationProvider(ContainerPanel)
    .ToNavigator();
```

### WPF

``Grid`` is a container and ``Control`` is a view.

```csharp
navigator = new NavigatorConfig()
    .UseWindowsNavigationProvider()
    .ToNavigator();
```

```xml
<Grid navigation:NavigationContainer.Navigator="{Binding Navigator}" />
```

### WinUI

``Grid`` is a container and ``Control`` is a view.

```csharp
navigator = new NavigatorConfig()
    .UseWinUINavigationProvider()
    .ToNavigator();
```

```xml
<Grid navigation:NavigationContainer.Navigator="{x:Bind ViewModel.Navigator}" />
```

### MAUI

``AbsoluteLayout`` is a container and ``View`` is a view.

```csharp
navigator = new NavigatorConfig()
    .UseMauiNavigationProvider()
    .ToNavigator();
```

```xml
<AbsoluteLayout navigation:NavigationContainer.Navigator="{Binding Navigator}" />
```

### Avalonia

``Grid`` is a container and ``Control`` is a view.

```csharp
navigator = new NavigatorConfig()
    .UseAvaloniaNavigationProvider()
    .ToNavigator();
```

```xml
<Grid navigation:NavigationContainer.Navigator="{Binding Navigator}" />
```

### Create custom platform support

Implement the following interface.

```csharp
public interface INavigationProvider
{
    // Resolve target(DataContext/BindingContext) from view
    object? ResolveTarget(object view);

    // Add view to container
    void OpenView(object view);

    // Remove view from container and dispose
    void CloseView(object view);

    // Restore view from stack
    void ActivateView(object view, object? parameter);

    // Deactivate view
    object? DeactivateView(object view);
}
```

## View mapper

### Id to Type dictionary mapping

```csharp
// Configuration method
NavigatorConfig UseIdViewMapper(Action<IIdViewRegister> action);

// Register interface
public interface IIdViewRegister
{
    void Register(object id, Type type);
}

// Auto register extension
void AutoRegister(IEnumerable<Type> types);
```

```csharp
// Usage
public enum ViewId
{
    ViewList,
    ViewDetailNew,
    ViewDetailUpdate
}

[View(ViewId.ViewList)]
public sealed class ViewList
{
}

[View(ViewId.ViewDetailNew)]
[View(ViewId.ViewDetailUpdate)]
public sealed class ViewDetail
{
}

// config
var navigator = new NavigatorConfig()
    .UseSomeProvider()
    .UseIdViewMapper(m => m.AutoRegister(Assembly.GetExecutingAssembly().ExportedTypes))
    .ToNavigator();

// navigation
navigator.Forward(ViewId.ViewList);

```

### Direct type mapping (default)

```csharp
// Configuration method
NavigatorConfig UseDirectViewMapper();
```

```csharp
// config
var navigator = new NavigatorConfig()
    .UseSomeProvider()
    .UseDirectViewMapper()
    .ToNavigator();

// navigation
navigator.Forward(typeof(View1));

```

### Path mapping

```csharp
// Configuration method
NavigatorConfig UsePathViewMapper(Action<PathViewMapperOptions> action);
```

```csharp
// Usage
namespace Example.Views
{
    public sealed class ParentView
    {
    }
}

namespace Example.Views.Children
{
    public sealed class Child1View
    {
    }

    public sealed class Child2View
    {
    }
}

// config
var navigator = new NavigatorConfig()
    .UseSomeProvider()
    .UsePathViewMapper(option =>
    {
        option.Root = "Example.Views";
        option.Suffix = "View";
        option.AddAssembly(Assembly.GetExecutingAssembly());
    })
    .ToNavigator();

// navigation
navigator.Forward("/Parent");
navigator.Forward("/Children/Child1");
navigator.Forward("Child2");
navigator.Forward("../Parent");
navigator.Forward("Children/Child2");
```

## Navigation

### Forward

Non stacked navigation.

```csharp
bool Forward(object id);

bool Forward(object id, INavigationParameter? parameter);

Task<bool> ForwardAsync(object id);

Task<bool> ForwardAsync(object id, INavigationParameter? parameter);
```

### Push

Stacked navigation.

```csharp
bool Push(object id);

bool Push(object id, INavigationParameter? parameter);

Task<bool> PushAsync(object id);

Task<bool> PushAsync(object id, INavigationParameter? parameter);
```

### Pop

Pop stack navigation.

```csharp
bool Pop();

bool Pop(INavigationParameter? parameter);

bool Pop(int level);

bool Pop(int level, INavigationParameter? parameter);

Task<bool> PopAsync();

Task<bool> PopAsync(INavigationParameter? parameter);

Task<bool> PopAsync(int level);

Task<bool> PopAsync(int level, INavigationParameter? parameter);
```

### PopAndForward

Pop with Forward navigation.

```csharp
bool PopAndForward(object id);

bool PopAndForward(object id, int level);

bool PopAllAndForward(object id);

bool PopAndForward(object id, INavigationParameter? parameter);

bool PopAndForward(object id, int level, INavigationParameter? parameter);

bool PopAllAndForward(object id, INavigationParameter? parameter);

Task<bool> PopAndForwardAsync(object id);

Task<bool> PopAndForwardAsync(object id, int level);

Task<bool> PopAllAndForwardAsync(object id);

Task<bool> PopAndForwardAsync(object id, INavigationParameter? parameter);

Task<bool> PopAndForwardAsync(object id, int level, INavigationParameter? parameter);

Task<bool> PopAllAndForwardAsync(object id, INavigationParameter? parameter);
```

### Create custom navigation

Implement the following interface to create custom navigation.

```csharp
public interface INavigationStrategy
{
    // Initialize
    StrategyResult? Initialize(INavigationController controller);

    // Resolve next view
    object ResolveToView(INavigationController controller);

    // Stack update
    void UpdateStack(INavigationController controller, object toView);
}
```

## Effect

Effect is played by the async navigation with the key set by ``WithEffect()``.

```csharp
// Settings of the standard effect (optional)
services.AddSingleton(new PushPopEffectOptions { Duration = TimeSpan.FromMilliseconds(200) });

// Navigate with effect
await navigator.ForwardAsync(ViewId.Detail, new NavigationParameter().WithPushEffect());
```

## Navigator property

```csharp
public interface INavigator : INotifyPropertyChanged
{
    // Stack count
    int StackedCount { get; }

    // Current view id
    object? CurrentViewId { get; }

    // Current view instance
    object? CurrentView { get; }

    // Current target(DataContext/BindingContext or view itself) instance
    object? CurrentTarget { get; }

    // Navigating status
    bool Executing { get; }

    // Exit navigator (closes all views, bypasses Confirm pipeline, returns false while navigating)
    bool Exit();

    // Navigate with strategy
    bool Navigate(INavigationStrategy strategy, INavigationParameter? parameter);

    Task<bool> NavigateAsync(INavigationStrategy strategy, INavigationParameter? parameter);
}
```

## Event

### INavigationEventSupport/INavigationEventSupportAsync

```csharp
public interface INavigationEventSupport
{
    // From page event before stack changed
    void OnNavigatingFrom(INavigationContext context);

    // To page event before stack changed
    void OnNavigatingTo(INavigationContext context);

    // To page event after stack changed
    void OnNavigatedTo(INavigationContext context);
}
```

```csharp
public interface INavigationEventSupportAsync
{
    Task OnNavigatingFromAsync(INavigationContext context);

    Task OnNavigatingToAsync(INavigationContext context);

    Task OnNavigatedToAsync(INavigationContext context);
}
```

``INavigationContext`` has navigation information.

```csharp
public interface INavigationContext
{
    object? FromId { get; }

    object ToId { get; }

    NavigationAttributes Attribute { get; }

    INavigationParameter Parameter { get; }
}
```

``INavigationParameter`` is navigation parameter store.

```csharp
public interface INavigationParameter
{
    T GetValue<T>(string key);

    T GetValue<T>();

    T? GetValueOrDefault<T>(string key);

    T? GetValueOrDefault<T>();

    T GetValueOr<T>(string key, T defaultValue);

    T GetValueOr<T>(T defaultValue);

    bool TryGetValue<T>(string key, out T value);

    bool TryGetValue<T>(out T value);

    string? Effect { get; }
}
```

``INavigationParameterPrepare`` extends ``INavigationParameter`` for setting values.

```csharp
public interface INavigationParameterPrepare : INavigationParameter
{
    void SetValue<T>(string key, T value);

    void SetValue<T>(T value);

    void WithEffect(string value);
}
```

``NavigationAttributes`` has the following extension methods.

```csharp
public static class NavigationAttributesExtensions
{
    public static bool IsStacked(this NavigationAttributes attributes);

    public static bool IsRestore(this NavigationAttributes attributes);
}
```

### INavigator events

```csharp
public interface INavigator
{
    // Cancel confirm event
    event EventHandler<ConfirmEventArgs>? Confirm;

    // Navigating event before stack changed
    event EventHandler<NavigationEventArgs>? Navigating;

    // Navigating event after stack changed
    event EventHandler<NavigationEventArgs>? Navigated;

    // Navigator exit event
    event EventHandler<EventArgs>? Exited;

    // Navigation executing changed event
    event EventHandler<EventArgs>? ExecutingChanged;
}
```

``ConfirmEventArgs`` is ``CancelEventArgs`` with ``INavigationContext``.

```csharp
public sealed class ConfirmEventArgs : CancelEventArgs
{
    public INavigationContext Context { get; }
}
```

``NavigationEventArgs`` has ``INavigationContext`` and view instance information.

```csharp
public sealed class NavigationEventArgs : EventArgs
{
    public INavigationContext Context { get; }

    public object? FromView { get; }

    public object? FromTarget { get; }

    public object ToView { get; }

    public object? ToTarget { get; }
}
```

## Supported interfaces

### IConfirmRequest/IConfirmRequestAsync

Cancel when false is returned.

```csharp
public interface IConfirmRequest
{
    bool CanNavigate(INavigationContext context);
}
```

```csharp
public interface IConfirmRequestAsync
{
    Task<bool> CanNavigateAsync(INavigationContext context);
}
```

### INotifySupport/INotifySupportAsync

Navigator external notification reception interface.

```csharp
public interface INotifySupport<in T>
{
    void NavigatorNotify(T parameter);
}

public interface INotifySupportAsync<in T>
{
    Task NavigatorNotifyAsync(T parameter);
}
```

Notification method is as follows.

```csharp
// Usage
navigator.Notify(parameter);

// Usage(Async)
await navigator.NotifyAsync(parameter);
```

### INavigatorAware

Navigator is injected.

```csharp
public interface INavigatorAware
{
    INavigator Navigator { get; set; }
}
```

## Components

### IActivator

* Interface is used for object creation: views and scope objects are created through it.
* The result is a new caller-owned instance, so the activator must not return shared instances.
* Default implementation is ``StandardActivator``, which uses ``Activator.CreateInstance()``.
* Customizable by ``UseActivator()``, which also accepts an ``IServiceProvider`` or a callback.

```csharp
public interface IActivator
{
    object Create(Type type);
}
```

### IEffectFactory

* Interface is used for effect creation: effects registered by the type are created through it.
* Default implementation is ``StandardEffectFactory``, which uses the default values of the constructor arguments.
* Customizable by ``UseEffectFactory()``, which also accepts an ``IServiceProvider`` to resolve the constructor arguments. ``AddNavigator()`` uses the container.

```csharp
public interface IEffectFactory
{
    object Create(Type type);
}
```

### IConverter

* Interface is used for type conversion.
* Default implementation uses ``Smart.Converter.IObjectConverter``.
* Customizable by ``UseConverter()``.

```csharp
public interface IConverter
{
    object? Convert(object? value, Type type);
}
```

## Plugins

### Parameter plugin

Previous parameter is set next.

```csharp
public sealed class View1
{
    [Parameter]
    public int IntParameter { get; set; }
}

public sealed class View2
{
    [Parameter]
    public int IntParameter { get; set; }
}

// Test
navigator.Forward(typeof(View1));

var view1 = (View1)navigator.CurrentView!;
view1.IntParameter = 123;

navigator.Forward(typeof(View2));

var view2 = (View2)navigator.CurrentView!;
Assert.Equal(123, view2.IntParameter);
```

* Set to property with same name.
* Even if the name of the property is different, it can be specified by attribute.
* I/O direction can be limited by ``Directions.Import``/``Directions.Export``.
* Different types are converted by ``IConverter``.

### Scope plugin

Inject object that exist between scopes.

```csharp
public sealed class ScopeData : IScopeLifecycle, IDisposable
{
...
}

public sealed class Data1View
{
}

public sealed class Data2View
{
    [Scope]
    public ScopeData Data { get; set; } = default!;
}

public sealed class Data3View
{
    [Scope]
    public ScopeData Data { get; set; } = default!;
}

// Test
navigator.Forward(typeof(Data1View));

navigator.Forward(typeof(Data2View)); // ScopeData created and initialized
var view2 = (Data2View)navigator.CurrentView!;

navigator.Forward(typeof(Data3View));
var view3 = (Data3View)navigator.CurrentView!;

Assert.Equal(view3.Data, view2.Data);

navigator.Forward(typeof(Data1View)); // ScopeData disposed

```

* Set to property with same name.
* Even if the name of the property is different, it can be specified by attribute.
* The request type defaults to the property type and must be a concrete class, otherwise ``InvalidOperationException``. For an interface typed property specify it by ``[Scope<ScopeObject>]`` or ``[Scope(typeof(ScopeObject))]``.
* ``IScopeLifecycle`` reports the scope boundary by ``OnScopeInitialize()`` and ``OnScopeTerminate()``. ``IDisposable`` runs after it.
* Prefer ``OnScopeTerminate()`` over ``IDisposable``, which a tracking container retains past the scope.

### Hierarchy effect plugin

Effect is selected by the hierarchy level of the view.

```csharp
[Hierarchy(1)]
public sealed class MenuView
{
}

[Hierarchy(2)]
public sealed class ListView
{
}

[Hierarchy(3)]
public sealed class DetailView
{
}

// config
var navigator = new NavigatorConfig()
    .UseSomeProvider()
    .AddHierarchyEffectPlugin()
    .ToNavigator();

// Menu(1) -> List(2) : Forward effect
await navigator.ForwardAsync(typeof(ListView));

// List(2) -> Detail(3) : Forward effect
await navigator.PushAsync(typeof(DetailView));

// Detail(3) -> List(2) : Back effect
await navigator.PopAsync();
```

* Forward effect is used when navigating to a higher level, Back effect when navigating to a lower level. The stack operation does not matter, only the level difference.
* No effect is set for the same level, a view without the attribute, or the first navigation.
* Effect specified by ``WithEffect()`` has priority.
* Effect is played by the async navigation only, as with ``WithEffect()``.
* Effect keys are changed at registration. Default is ``Forward`` and ``Back``, the standard effects of each provider.

```csharp
.AddHierarchyEffectPlugin(static options =>
{
    options.ForwardEffect = "Zoom";
    options.BackEffect = "Drop";
})
```

### Create custom plugin

Implement the following interface and register to NavigatorConfig.

```csharp
public interface IPlugin
{
    // Process before confirm
    void OnPrepareParameter(IPluginContext pluginContext, INavigationContext navigationContext, INavigationParameterPrepare parameter);

    // Process when view created
    void OnCreate(IPluginContext pluginContext, object view, object? target);

    // Process when view closed
    void OnClose(IPluginContext pluginContext, object view, object? target);

    // Process before stack is changed
    void OnNavigatingFrom(IPluginContext pluginContext, INavigationContext navigationContext, object? view, object? target);

    // Process before stack is changed
    void OnNavigatingTo(IPluginContext pluginContext, INavigationContext navigationContext, object view, object? target);

    // Process after stack is changed
    void OnNavigatedTo(IPluginContext pluginContext, INavigationContext navigationContext, object view, object? target);
}
```

IPluginContext is data store for plugin.

```csharp
public interface IPluginContext
{
    void Save<T>(Type type, T value);

    T? Load<T>(Type type);

    T LoadOr<T>(Type type, T defaultValue);

    T LoadOr<T>(Type type, Func<T> defaultValueFactory);
}
```

## Library integration

### Microsoft.Extensions.DependencyInjection

``Usa.Smart.Navigation.Extensions.DependencyInjection`` provides an extension for ``IServiceCollection``. The container becomes the activator, so views and scope objects must be registered.

```csharp
services.AddNavigator(static (provider, config) => config.UseSomeProvider());
```

The navigator owns what it creates, so a container that tracks disposable transients must not create them.

| Container | Creation |
|---|---|
| Tracking disabled, for example BunnyTail with ``TrackTransientDisposables = false`` | Default |
| Source generated, without registering views | ``config.UseActivator(type => provider.GetRequiredService<ITypeActivator>().Activate(type))`` |
| Plain ``Microsoft.Extensions.DependencyInjection`` | ``config.UseActivatorUtilities(provider)`` |

### Smart.Resolver

``Usa.Smart.Navigation.Resolver`` provides an extension for ``ResolverConfig``, in the same shape as the ``IServiceCollection`` one.

```csharp
config.AddNavigator(static (resolver, config) => config.UseSomeProvider());
```

## Source Generator

`Usa.Smart.Navigation` includes a Source Generator that automatically generates the view list for the view mapper from `[ViewSource]` and `[View]` attributes.

```csharp
// Declare the source method with [ViewSource]
public static partial class ViewRegistry
{
    [ViewSource]
    public static partial IEnumerable<KeyValuePair<ViewId, Type>> ListViews();
}

// Annotate views with [View]
[View(ViewId.Menu)]
public sealed class MenuView
{
}

[View(ViewId.Detail)]
public sealed class DetailView
{
}

// config
var navigator = new NavigatorConfig()
    .UseSomeProvider()
    .UseIdViewMapper(m => m.AutoRegister(ViewRegistry.ListViews()))
    .ToNavigator();
```

## Link

* [Smart.Resolver](https://github.com/usausa/Smart-Net-Resolver)
* [BunnyTail.DependencyInjection](https://github.com/usausa/bunnytail-dependency-injection)
