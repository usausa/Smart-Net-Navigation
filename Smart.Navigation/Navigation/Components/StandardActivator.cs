namespace Smart.Navigation.Components;

using System.Diagnostics.CodeAnalysis;

[RequiresUnreferencedCode("Uses Activator.CreateInstance to create types that are only known at runtime; their constructors may be trimmed.")]
public sealed class StandardActivator : IActivator
{
    public object Create(Type type)
    {
        var instance = Activator.CreateInstance(type);
        if (instance is null)
        {
            throw new InvalidOperationException($"Create object failed. type=[{type.FullName}]");
        }

        return instance;
    }
}
