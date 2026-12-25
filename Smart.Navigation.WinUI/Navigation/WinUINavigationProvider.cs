namespace Smart.Navigation;

using System.Runtime.CompilerServices;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

using Smart.Navigation.Components;

public sealed class WinUINavigationProvider : IAsyncNavigationProvider
{
    private readonly IContainerResolver resolver;

    private readonly WinUINavigationProviderOptions options;

    private readonly Dictionary<string, IWinUINavigationEffect> effects;

    public WinUINavigationProvider(IContainerResolver resolver, WinUINavigationProviderOptions options, IEffectFactory? effectFactory = null)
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

        if (options.ClipToBounds)
        {
            var visual = ElementCompositionPreview.GetElementVisual(container);
            visual.Clip ??= visual.Compositor.CreateInsetClip();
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

        (view as IDisposable)?.Dispose();
        (ResolveDataContext(element) as IDisposable)?.Dispose();
        element.DataContext = null;

        container.Children.Remove(element);
    }

    public void ActivateView(object view, object? parameter)
    {
        var element = Unsafe.As<FrameworkElement>(view);

        element.Visibility = Visibility.Visible;

        if (options.RestoreFocus)
        {
            if (parameter is UIElement focused)
            {
                focused.Focus(FocusState.Programmatic);
            }
            else
            {
                element.Focus(FocusState.Programmatic);
            }
        }
    }

    public object? DeactivateView(object view)
    {
        var element = Unsafe.As<FrameworkElement>(view);

        var parameter = options.RestoreFocus ? GetFocused(element) : null;

        element.Visibility = Visibility.Collapsed;

        return parameter;
    }

    // ------------------------------------------------------------
    // Async
    // ------------------------------------------------------------

    public async Task OpenViewAsync(object view, INavigationParameter parameter)
    {
        OpenView(view);
        await PlayWithGuardAsync(view, parameter, WinUINavigationEffectPhase.Open).ConfigureAwait(true);
    }

    public async Task CloseViewAsync(object view, INavigationParameter parameter)
    {
        await PlayWithGuardAsync(view, parameter, WinUINavigationEffectPhase.Close).ConfigureAwait(true);
        CloseView(view);
    }

    public async Task ActivateViewAsync(object view, object? state, INavigationParameter parameter)
    {
        ActivateView(view, state);
        await PlayWithGuardAsync(view, parameter, WinUINavigationEffectPhase.Activate).ConfigureAwait(true);
    }

    public async Task<object?> DeactivateViewAsync(object view, INavigationParameter parameter)
    {
        var element = Unsafe.As<FrameworkElement>(view);

        var focused = options.RestoreFocus ? GetFocused(element) : null;

        await PlayWithGuardAsync(view, parameter, WinUINavigationEffectPhase.Deactivate).ConfigureAwait(true);

        element.Visibility = Visibility.Collapsed;

        return focused;
    }

    private async Task PlayWithGuardAsync(object view, INavigationParameter parameter, WinUINavigationEffectPhase phase)
    {
        var key = parameter.Effect;
        if ((key is null) || !effects.TryGetValue(key, out var effect))
        {
            return;
        }

        var container = resolver.Container;
        if (container is null)
        {
            return;
        }

        var element = Unsafe.As<FrameworkElement>(view);

        var guard = BeginGuard(element);
        try
        {
            await effect.EffectAsync(new WinUINavigationEffectContext
            {
                Container = container,
                View = element,
                Phase = phase,
                Parameter = parameter
            }).ConfigureAwait(true);
        }
        finally
        {
            guard.Stop();
        }
    }

    private static Storyboard BeginGuard(FrameworkElement element)
    {
        var animation = new ObjectAnimationUsingKeyFrames();
        animation.KeyFrames.Add(new DiscreteObjectKeyFrame { KeyTime = TimeSpan.Zero, Value = false });
        Storyboard.SetTarget(animation, element);
        Storyboard.SetTargetProperty(animation, nameof(UIElement.IsHitTestVisible));

        var storyboard = new Storyboard();
        storyboard.Children.Add(animation);
        storyboard.Begin();
        storyboard.SeekAlignedToLastTick(TimeSpan.Zero);
        return storyboard;
    }

    // ------------------------------------------------------------
    // Helper
    // ------------------------------------------------------------

    private static UIElement? GetFocused(FrameworkElement parent)
    {
        if ((parent.XamlRoot is null) || (FocusManager.GetFocusedElement(parent.XamlRoot) is not UIElement focused))
        {
            return null;
        }

        for (DependencyObject? current = focused; current is not null; current = VisualTreeHelper.GetParent(current))
        {
            if (ReferenceEquals(current, parent))
            {
                return focused;
            }
        }

        return null;
    }
}
