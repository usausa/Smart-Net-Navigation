namespace Smart.Navigation;

using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

using Smart.Navigation.Components;

[RequiresUnreferencedCode("Uses ActivatorUtilities to create types that are only known at runtime; their constructors may be trimmed.")]
public sealed class ActivatorUtilitiesActivator : IActivator
{
    private readonly IServiceProvider serviceProvider;

    public ActivatorUtilitiesActivator(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public object Create(Type type) => ActivatorUtilities.CreateInstance(serviceProvider, type);
}
