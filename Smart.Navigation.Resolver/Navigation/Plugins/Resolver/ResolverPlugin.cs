namespace Smart.Navigation.Plugins.Resolver;

using Smart.Navigation.Components;

public sealed class ResolverPlugin : PluginBase
{
    private readonly Dictionary<Type, PageContextAttribute[]> typeAttributes = [];

    private readonly PageContextStorage storage;

    public ResolverPlugin(PageContextStorage storage)
    {
        this.storage = storage;
    }

    private PageContextAttribute[] GetTypeAttributes(Type type)
    {
        if (!typeAttributes.TryGetValue(type, out var attributes))
        {
            attributes = (PageContextAttribute[])type.GetCustomAttributes(typeof(PageContextAttribute), true);
            typeAttributes[type] = attributes;
        }

        return attributes;
    }

    public override void OnCreate(IPluginContext pluginContext, object view, object? target)
    {
        if (target is null)
        {
            return;
        }

        foreach (var attribute in GetTypeAttributes(target.GetType()))
        {
            storage.Push(attribute.Name);
        }
    }

    public override void OnClose(IPluginContext pluginContext, object view, object? target)
    {
        if (target is null)
        {
            return;
        }

        foreach (var attribute in GetTypeAttributes(target.GetType()))
        {
            storage.Pop(attribute.Name);
        }
    }
}
