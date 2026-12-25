namespace Smart.Navigation;

using System.Diagnostics.CodeAnalysis;

public static class NavigatorConfigExtensions
{
    [RequiresUnreferencedCode("Uses ActivatorUtilities to create types that are only known at runtime; their constructors may be trimmed.")]
    public static NavigatorConfig UseActivatorUtilities(this NavigatorConfig config, IServiceProvider provider)
    {
        config.UseActivator(new ActivatorUtilitiesActivator(provider));

        return config;
    }
}
