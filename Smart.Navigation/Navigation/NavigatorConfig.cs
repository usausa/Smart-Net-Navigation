namespace Smart.Navigation;

using System.Diagnostics.CodeAnalysis;

using Smart.ComponentModel;
using Smart.Navigation.Components;
using Smart.Navigation.Mappers;
using Smart.Navigation.Plugins;
using Smart.Navigation.Plugins.Parameter;
using Smart.Navigation.Plugins.Scope;
using Smart.Reflection;

public sealed class NavigatorConfig : INavigatorConfig
{
    private readonly ComponentConfig config = new();

    [RequiresUnreferencedCode("Uses StandardActivator, SmartConverter, ParameterPlugin and ScopePlugin by default; constructors and properties of views and view models may be trimmed.")]
    [RequiresDynamicCode("Uses SmartConverter by default, which uses MakeGenericType/MakeGenericMethod at runtime.")]
    public NavigatorConfig()
    {
        config.Add<IViewMapper, DirectViewMapper>();
        config.Add<IActivator, StandardActivator>();
        config.Add<IEffectFactory, StandardEffectFactory>();
        config.Add<IConverter, SmartConverter>();
        config.Add<IDelegateFactory>(DelegateFactory.Default);
        config.Add<IPlugin, ParameterPlugin>();
        config.Add<IPlugin, ScopePlugin>();
    }

    public NavigatorConfig Configure(Action<ComponentConfig> action)
    {
        action(config);

        return this;
    }

    ComponentContainer INavigatorConfig.ResolveComponents()
    {
        return config.ToContainer();
    }
}
