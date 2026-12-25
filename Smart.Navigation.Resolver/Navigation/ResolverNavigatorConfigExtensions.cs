namespace Smart.Navigation;

using Smart.Navigation.Components;
using Smart.Navigation.Plugins.Resolver;
using Smart.Resolver;

public static class ResolverNavigatorConfigExtensions
{
    public static NavigatorConfig AddResolverPlugin(this NavigatorConfig config, IResolver resolver)
    {
        config.AddPlugin(new ResolverPlugin(resolver.Get<PageContextStorage>()));
        return config;
    }
}
