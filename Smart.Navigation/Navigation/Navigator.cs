namespace Smart.Navigation;

using System.ComponentModel;

using Smart.ComponentModel;
using Smart.Navigation.Components;
using Smart.Navigation.Mappers;
using Smart.Navigation.Plugins;
using Smart.Navigation.Strategies;

public sealed class Navigator : DisposableObject, INavigator, INavigatorComponentSource
{
    private static readonly PropertyChangedEventArgs StackCountEventArgs = new(nameof(StackedCount));
    private static readonly PropertyChangedEventArgs CurrentViewIdEventArgs = new(nameof(CurrentViewId));
    private static readonly PropertyChangedEventArgs CurrentViewEventArgs = new(nameof(CurrentView));
    private static readonly PropertyChangedEventArgs CurrentTargetEventArgs = new(nameof(CurrentTarget));
    private static readonly PropertyChangedEventArgs ExecutingEventArgs = new(nameof(Executing));

    // ------------------------------------------------------------
    // Event
    // ------------------------------------------------------------

    public event EventHandler<ConfirmEventArgs>? Confirm;

    public event EventHandler<NavigationEventArgs>? Navigating;

    public event EventHandler<NavigationEventArgs>? Navigated;

    public event EventHandler<EventArgs>? Exited;

    public event EventHandler<EventArgs>? ExecutingChanged;

    public event PropertyChangedEventHandler? PropertyChanged;

    // ------------------------------------------------------------
    // Member
    // ------------------------------------------------------------

    private readonly ComponentContainer components;

    private readonly List<ViewStackInfo> viewStack = [];

    private readonly INavigationProvider provider;

    private readonly IViewMapper viewMapper;

    private readonly IActivator activator;

    private readonly IPlugin[] plugins;

    // ------------------------------------------------------------
    // Property
    // ------------------------------------------------------------

    ComponentContainer INavigatorComponentSource.Components => components;

    private ViewStackInfo? CurrentStack => viewStack.Count > 0 ? viewStack[^1] : null;

    public int StackedCount => viewStack.Count;

    public object? CurrentViewId => CurrentStack?.Descriptor.Id;

    public object? CurrentView => CurrentStack?.View;

    public object? CurrentTarget => CurrentStack?.View.MapOrDefault(provider.ResolveTarget);

    public bool Executing { get; private set; }

    // ------------------------------------------------------------
    // Constructor
    // ------------------------------------------------------------

    public Navigator(INavigatorConfig config)
    {
        components = config.ResolveComponents();

        provider = components.Get<INavigationProvider>();
        viewMapper = components.Get<IViewMapper>();
        activator = components.Get<IActivator>();
        plugins = [.. components.GetAll<IPlugin>()];
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                CloseAllViews();
            }
            finally
            {
                components.Dispose();
            }
        }

        base.Dispose(disposing);
    }

    // ------------------------------------------------------------
    // Notification
    // ------------------------------------------------------------

    private void NotifyCurrentChanged()
    {
        PropertyChanged?.Invoke(this, StackCountEventArgs);
        PropertyChanged?.Invoke(this, CurrentViewIdEventArgs);
        PropertyChanged?.Invoke(this, CurrentViewEventArgs);
        PropertyChanged?.Invoke(this, CurrentTargetEventArgs);
    }

    // ------------------------------------------------------------
    // Navigation
    // ------------------------------------------------------------

    public void Exit()
    {
        CloseAllViews();

        viewMapper.CurrentUpdated(null);

        NotifyCurrentChanged();
        Exited?.Invoke(this, EventArgs.Empty);
    }

    bool INavigator.Navigate(INavigationStrategy strategy, INavigationParameter? parameter)
    {
        var controller = new Controller(this);
        var result = strategy.Initialize(controller);
        if (result is null)
        {
            return false;
        }

        var workingParameter = parameter ?? new NavigationParameter();
        var navigationContext = new NavigationContext(CurrentViewId, result.ToId, result.Attribute, workingParameter);

        var pluginContext = new PluginContext();
        if (workingParameter is INavigationParameterPrepare prepareParameter)
        {
            foreach (var plugin in plugins)
            {
                plugin.OnPrepareParameter(pluginContext, navigationContext, prepareParameter);
            }
        }

        if (!ConfirmNavigation(navigationContext))
        {
            return false;
        }

        if (Executing)
        {
            throw new InvalidOperationException("Navigator is already executing.");
        }

        object? activatedTarget = null;
        try
        {
            Executing = true;
            ExecutingChanged?.Invoke(this, EventArgs.Empty);
            PropertyChanged?.Invoke(this, ExecutingEventArgs);

            (CurrentTarget as INavigationLifecycleSupport)?.OnDeactivated();

            controller.PluginContext = pluginContext;

            var fromView = CurrentView;
            var fromTarget = CurrentTarget;

            var toView = strategy.ResolveToView(controller);
            var toTarget = provider.ResolveTarget(toView);

            var args = new NavigationEventArgs(navigationContext, fromView, fromTarget, toView, toTarget);

            // Process from view
            if (fromView is not null)
            {
                (fromTarget as INavigationEventSupport)?.OnNavigatingFrom(navigationContext);

                foreach (var plugin in plugins)
                {
                    plugin.OnNavigatingFrom(pluginContext, navigationContext, fromView, fromTarget);
                }
            }

            // Process navigating
            activatedTarget = toTarget;
            (toTarget as INavigationLifecycleSupport)?.OnActivated();

            foreach (var plugin in plugins)
            {
                plugin.OnNavigatingTo(pluginContext, navigationContext, toView, toTarget);
            }

            (toTarget as INavigationEventSupport)?.OnNavigatingTo(navigationContext);

            // End pre-process
            Navigating?.Invoke(this, args);

            // Update stack
            strategy.UpdateStack(controller, toView);

            // Update view mapper
            viewMapper.CurrentUpdated(CurrentViewId);

            // Process navigated
            foreach (var plugin in plugins)
            {
                plugin.OnNavigatedTo(pluginContext, navigationContext, toView, toTarget);
            }

            (toTarget as INavigationEventSupport)?.OnNavigatedTo(navigationContext);

            // End post process
            NotifyCurrentChanged();
            Navigated?.Invoke(this, args);
        }
        finally
        {
            Executing = false;
            if (!ReferenceEquals(activatedTarget, CurrentTarget))
            {
                (activatedTarget as INavigationLifecycleSupport)?.OnDeactivated();
                (CurrentTarget as INavigationLifecycleSupport)?.OnActivated();
            }
            ExecutingChanged?.Invoke(this, EventArgs.Empty);
            PropertyChanged?.Invoke(this, ExecutingEventArgs);
        }

        return true;
    }

    async Task<bool> INavigator.NavigateAsync(INavigationStrategy strategy, INavigationParameter? parameter)
    {
        var controller = new Controller(this);
        var result = strategy.Initialize(controller);
        if (result is null)
        {
            return false;
        }

        var workingParameter = parameter ?? new NavigationParameter();
        var navigationContext = new NavigationContext(CurrentViewId, result.ToId, result.Attribute, workingParameter);

        var pluginContext = new PluginContext();
        if (workingParameter is INavigationParameterPrepare prepareParameter)
        {
            foreach (var plugin in plugins)
            {
                plugin.OnPrepareParameter(pluginContext, navigationContext, prepareParameter);
            }
        }

        var confirmResult = await ConfirmNavigationAsync(navigationContext).ConfigureAwait(true);
        if (!confirmResult)
        {
            return false;
        }

        if (Executing)
        {
            throw new InvalidOperationException("Navigator is already executing.");
        }

        object? activatedTarget = null;
        try
        {
            Executing = true;
            ExecutingChanged?.Invoke(this, EventArgs.Empty);
            PropertyChanged?.Invoke(this, ExecutingEventArgs);

            (CurrentTarget as INavigationLifecycleSupport)?.OnDeactivated();

            controller.PluginContext = pluginContext;

            var fromView = CurrentView;
            var fromTarget = CurrentTarget;

            var toView = strategy.ResolveToView(controller);
            var toTarget = provider.ResolveTarget(toView);

            var args = new NavigationEventArgs(navigationContext, fromView, fromTarget, toView, toTarget);

            // Process from view
            if (fromView is not null)
            {
                (fromTarget as INavigationEventSupport)?.OnNavigatingFrom(navigationContext);
                if (fromTarget is INavigationEventSupportAsync fromEventSupport)
                {
                    await fromEventSupport.OnNavigatingFromAsync(navigationContext).ConfigureAwait(true);
                }

                foreach (var plugin in plugins)
                {
                    plugin.OnNavigatingFrom(pluginContext, navigationContext, fromView, fromTarget);
                }
            }

            // Process navigating
            activatedTarget = toTarget;
            (toTarget as INavigationLifecycleSupport)?.OnActivated();

            foreach (var plugin in plugins)
            {
                plugin.OnNavigatingTo(pluginContext, navigationContext, toView, toTarget);
            }

            var toEventSupport = toTarget as INavigationEventSupportAsync;
            (toTarget as INavigationEventSupport)?.OnNavigatingTo(navigationContext);
            if (toEventSupport is not null)
            {
                await toEventSupport.OnNavigatingToAsync(navigationContext).ConfigureAwait(true);
            }

            // End pre-process
            Navigating?.Invoke(this, args);

            // Update stack
            if ((provider is IAsyncNavigationProvider) && (strategy is IAsyncNavigationStrategy asyncStrategy))
            {
                await asyncStrategy.UpdateStackAsync(controller, toView, navigationContext.Parameter).ConfigureAwait(true);
            }
            else
            {
                strategy.UpdateStack(controller, toView);
            }

            // Update view mapper
            viewMapper.CurrentUpdated(CurrentViewId);

            // Process navigated
            foreach (var plugin in plugins)
            {
                plugin.OnNavigatedTo(pluginContext, navigationContext, toView, toTarget);
            }

            (toTarget as INavigationEventSupport)?.OnNavigatedTo(navigationContext);
            if (toEventSupport is not null)
            {
                await toEventSupport.OnNavigatedToAsync(navigationContext).ConfigureAwait(true);
            }

            // End post process
            NotifyCurrentChanged();
            Navigated?.Invoke(this, args);
        }
        finally
        {
            Executing = false;
            if (!ReferenceEquals(activatedTarget, CurrentTarget))
            {
                (activatedTarget as INavigationLifecycleSupport)?.OnDeactivated();
                (CurrentTarget as INavigationLifecycleSupport)?.OnActivated();
            }
            ExecutingChanged?.Invoke(this, EventArgs.Empty);
            PropertyChanged?.Invoke(this, ExecutingEventArgs);
        }

        return true;
    }

    // ------------------------------------------------------------
    // Helper
    // ------------------------------------------------------------

    private void CloseAllViews()
    {
        (CurrentTarget as INavigationLifecycleSupport)?.OnDeactivated();

        var pluginContext = new PluginContext();
        for (var i = viewStack.Count - 1; i >= 0; i--)
        {
            var view = viewStack[i].View;
            var target = provider.ResolveTarget(view);

            foreach (var plugin in plugins)
            {
                plugin.OnClose(pluginContext, view, target);
            }

            provider.CloseView(view);
        }

        viewStack.Clear();
    }

    private bool ConfirmNavigation(NavigationContext context)
    {
        return ConfirmNavigation(context, CurrentTarget);
    }

    private bool ConfirmNavigation(NavigationContext context, object? currentTarget)
    {
        if (currentTarget is IConfirmRequest confirm)
        {
            var canNavigate = confirm.CanNavigate(context);
            if (!canNavigate)
            {
                return false;
            }
        }

        var handler = Confirm;
        if (handler is not null)
        {
            var args = new ConfirmEventArgs(context);
            handler(this, args);
            if (args.Cancel)
            {
                return false;
            }
        }

        return true;
    }

    private async Task<bool> ConfirmNavigationAsync(NavigationContext context)
    {
        var currentTarget = CurrentTarget;
        if (currentTarget is IConfirmRequestAsync confirm)
        {
            var canNavigate = await confirm.CanNavigateAsync(context).ConfigureAwait(true);
            if (!canNavigate)
            {
                return false;
            }
        }

        return ConfirmNavigation(context, currentTarget);
    }

    // ------------------------------------------------------------
    // Controller
    // ------------------------------------------------------------

    private sealed class Controller : IAsyncNavigationController
    {
        private readonly Navigator navigator;

        public IViewMapper ViewMapper => navigator.viewMapper;

        public List<ViewStackInfo> ViewStack => navigator.viewStack;

        public PluginContext PluginContext { private get; set; } = default!;

        public Controller(Navigator navigator)
        {
            this.navigator = navigator;
        }

        public object CreateView(Type type)
        {
            var view = navigator.activator.Create(type);

            var target = navigator.provider.ResolveTarget(view);

            if (target is INavigatorAware aware)
            {
                aware.Navigator = navigator;
            }

            foreach (var plugin in navigator.plugins)
            {
                plugin.OnCreate(PluginContext, view, target);
            }

            return view;
        }

        public void OpenView(object view)
        {
            navigator.provider.OpenView(view);
        }

        public void CloseView(object view)
        {
            var target = navigator.provider.ResolveTarget(view);

            foreach (var plugin in navigator.plugins)
            {
                plugin.OnClose(PluginContext, view, target);
            }

            navigator.provider.CloseView(view);
        }

        public void ActivateView(object view, object? parameter)
        {
            navigator.provider.ActivateView(view, parameter);
        }

        public object? DeactivateView(object view)
        {
            return navigator.provider.DeactivateView(view);
        }

        public Task OpenViewAsync(object view, INavigationParameter parameter)
        {
            return ((IAsyncNavigationProvider)navigator.provider).OpenViewAsync(view, parameter);
        }

        public Task CloseViewAsync(object view, INavigationParameter parameter)
        {
            var target = navigator.provider.ResolveTarget(view);

            foreach (var plugin in navigator.plugins)
            {
                plugin.OnClose(PluginContext, view, target);
            }

            return ((IAsyncNavigationProvider)navigator.provider).CloseViewAsync(view, parameter);
        }

        public Task ActivateViewAsync(object view, object? state, INavigationParameter parameter)
        {
            return ((IAsyncNavigationProvider)navigator.provider).ActivateViewAsync(view, state, parameter);
        }

        public Task<object?> DeactivateViewAsync(object view, INavigationParameter parameter)
        {
            return ((IAsyncNavigationProvider)navigator.provider).DeactivateViewAsync(view, parameter);
        }
    }
}
