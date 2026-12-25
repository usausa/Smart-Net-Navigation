namespace Smart.Navigation.Mappers;

using System.Diagnostics.CodeAnalysis;
using System.Reflection;

[RequiresUnreferencedCode("Uses Assembly.GetType to find view types by name; the types may be trimmed.")]
public sealed class PathViewMapperOptions
{
    private readonly List<Assembly> assemblies = [];

    public string Root { get; set; } = string.Empty;

    public string Suffix { get; set; } = string.Empty;

    public void AddAssembly(Assembly assembly)
    {
        assemblies.Add(assembly);
    }

    public Type? FindType(string typeName)
    {
        foreach (var assembly in assemblies)
        {
            var type = assembly.GetType(typeName);
            if (type is not null)
            {
                return type;
            }
        }

        return null;
    }
}
