namespace Smart.Navigation;

using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    [RequiresUnreferencedCode("Uses SmartConverter, ParameterPlugin and ScopePlugin by default; properties of views and view models may be trimmed.")]
    [RequiresDynamicCode("Uses SmartConverter by default, which uses MakeGenericType/MakeGenericMethod at runtime.")]
    public static IServiceCollection AddNavigator(this IServiceCollection service, Action<IServiceProvider, NavigatorConfig> action)
    {
        service.AddSingleton<INavigator>(p =>
        {
            var config = new NavigatorConfig();

            config.UseActivator(p);
            config.UseEffectFactory(p);

            action(p, config);

            return config.ToNavigator();
        });

        return service;
    }
}
