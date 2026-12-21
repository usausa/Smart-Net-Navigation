namespace Smart.Navigation;

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using Smart.Navigation.Components;

public sealed class WindowsNavigationProvider : IAsyncNavigationProvider
{
    private readonly IContainerResolver resolver;

    private readonly WindowsNavigationProviderOptions options;

    private readonly Dictionary<string, IWindowsNavigationEffect> effects;

    public WindowsNavigationProvider(IContainerResolver resolver, WindowsNavigationProviderOptions options, IEffectFactory? effectFactory = null)
    {
        this.resolver = resolver;
        this.options = options;
        effects = options.CreateEffects(effectFactory ?? new StandardEffectFactory());
    }

    // ------------------------------------------------------------
    // Resolve
    // ------------------------------------------------------------

    public object? ResolveTarget(object view)
    {
        return ResolveDataContext(Unsafe.As<FrameworkElement>(view));
    }

    private static object? ResolveDataContext(FrameworkElement element)
    {
        var dataContext = element.DataContext;
        return (dataContext is not null) && ReferenceEquals(dataContext, (element.Parent as FrameworkElement)?.DataContext) ? null : dataContext;
    }

    // ------------------------------------------------------------
    // Sync
    // ------------------------------------------------------------

    public void OpenView(object view)
    {
        var container = resolver.Container;
        if (container is null)
        {
            throw new InvalidOperationException("Container is unresolved.");
        }

        container.Children.Add(Unsafe.As<FrameworkElement>(view));
    }

    public void CloseView(object view)
    {
        var container = resolver.Container;
        if (container is null)
        {
            throw new InvalidOperationException("Container is unresolved.");
        }

        var element = Unsafe.As<FrameworkElement>(view);

        (element as IDisposable)?.Dispose();
        (ResolveDataContext(element) as IDisposable)?.Dispose();
        element.DataContext = null;

        container.Children.Remove(element);
    }

    public void ActivateView(object view, object? parameter)
    {
        var element = Unsafe.As<FrameworkElement>(view);

        element.Visibility = Visibility.Visible;

        var control = Unsafe.As<Control>(view);
        if (options.RestoreFocus)
        {
            if (parameter is IInputElement focused)
            {
                focused.Focus();
            }
            else
            {
                if (!control.Focus())
                {
                    var fs = FocusManager.GetFocusScope(control);
                    FocusManager.SetFocusedElement(fs, control);
                }
            }
        }
    }

    public object? DeactivateView(object view)
    {
        var element = Unsafe.As<FrameworkElement>(view);

        var parameter = options.RestoreFocus ? FocusManager.GetFocusedElement(element) : null;

        element.Visibility = Visibility.Collapsed;

        return parameter;
    }

    // ------------------------------------------------------------
    // Async
    // ------------------------------------------------------------

    public async Task OpenViewAsync(object view, INavigationParameter parameter)
    {
        OpenView(view);
        await PlayWithGuardAsync(view, parameter, WindowsNavigationEffectPhase.Open).ConfigureAwait(true);
    }

    public async Task CloseViewAsync(object view, INavigationParameter parameter)
    {
        await PlayWithGuardAsync(view, parameter, WindowsNavigationEffectPhase.Close).ConfigureAwait(true);
        CloseView(view);
    }

    public async Task ActivateViewAsync(object view, object? state, INavigationParameter parameter)
    {
        ActivateView(view, state);
        await PlayWithGuardAsync(view, parameter, WindowsNavigationEffectPhase.Activate).ConfigureAwait(true);
    }

    public async Task<object?> DeactivateViewAsync(object view, INavigationParameter parameter)
    {
        await PlayWithGuardAsync(view, parameter, WindowsNavigationEffectPhase.Deactivate).ConfigureAwait(true);
        return DeactivateView(view);
    }

    private async Task PlayWithGuardAsync(object view, INavigationParameter parameter, WindowsNavigationEffectPhase phase)
    {
        var element = Unsafe.As<FrameworkElement>(view);

        element.IsHitTestVisible = false;
        try
        {
            await EffectAsync(element, parameter, phase).ConfigureAwait(true);
        }
        finally
        {
            element.IsHitTestVisible = true;
        }
    }

    private Task EffectAsync(FrameworkElement element, INavigationParameter parameter, WindowsNavigationEffectPhase phase)
    {
        var key = parameter.Effect;
        if ((key is null) || !effects.TryGetValue(key, out var effect))
        {
            return Task.CompletedTask;
        }

        var container = resolver.Container;
        if (container is null)
        {
            return Task.CompletedTask;
        }

        return effect.EffectAsync(new WindowsNavigationEffectContext
        {
            Container = container,
            View = element,
            Phase = phase,
            Parameter = parameter
        });
    }
}
