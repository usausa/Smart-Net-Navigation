namespace Smart.Resolver;

using System.Diagnostics.CodeAnalysis;

using Smart.Navigation;
using Smart.Navigation.Components;
using Smart.Resolver.Expressions;
using Smart.Resolver.Scopes;

public static class ResolverConfigExtensions
{
    public static ResolverConfig UsePageContextScope(this ResolverConfig config)
    {
        config.Bind<PageContextStorage>().ToSelf().InSingletonScope();
        config.Bind<PageContextKeyManager>().ToSelf().InSingletonScope();

        return config;
    }

    public static IBindingConstraintWithSyntax InPageContextScope(this IBindingInSyntax syntax, string name)
    {
        return syntax.InScope(_ => new PageContextScope(name));
    }

    [RequiresUnreferencedCode("Uses SmartConverter, ParameterPlugin and ScopePlugin by default; properties of views and view models may be trimmed.")]
    [RequiresDynamicCode("Uses SmartConverter by default, which uses MakeGenericType/MakeGenericMethod at runtime.")]
    public static ResolverConfig AddNavigator(this ResolverConfig config, Action<IResolver, NavigatorConfig> action)
    {
        config.Bind<INavigator>().ToMethod(resolver =>
        {
            var navigatorConfig = new NavigatorConfig();

            navigatorConfig.UseActivator(resolver);
            navigatorConfig.UseEffectFactory(resolver);

            action(resolver, navigatorConfig);

            return navigatorConfig.ToNavigator();
        }).InSingletonScope();

        return config;
    }
}
