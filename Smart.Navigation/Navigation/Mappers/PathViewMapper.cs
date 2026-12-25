namespace Smart.Navigation.Mappers;

public sealed class PathViewMapper : IViewMapper
{
    private sealed class PathEntry
    {
        public object? CurrentId { get; }

        public ViewDescriptor Descriptor { get; }

        public PathEntry? Next { get; }

        public PathEntry(object? currentId, ViewDescriptor descriptor, PathEntry? next)
        {
            CurrentId = currentId;
            Descriptor = descriptor;
            Next = next;
        }
    }

    private readonly Dictionary<string, PathEntry> entries = [];

    private readonly PathViewMapperOptions options;

    private readonly ITypeConstraint constraint;

    private object? currentId;

    public PathViewMapper(PathViewMapperOptions options, ITypeConstraint constraint)
    {
        this.options = options;
        this.constraint = constraint;
    }

    public ViewDescriptor FindDescriptor(object id)
    {
        PathEntry? first = null;
        if ((id is string path) && entries.TryGetValue(path, out first))
        {
            for (var entry = first; entry is not null; entry = entry.Next)
            {
                if (ReferenceEquals(entry.CurrentId, currentId))
                {
                    return entry.Descriptor;
                }
            }

            if (PathHelper.IsAbsolute(path))
            {
                return first.Descriptor;
            }
        }

        return AddEntry(id, first);
    }

    private ViewDescriptor AddEntry(object id, PathEntry? first)
    {
        if (id is not string path)
        {
            throw new InvalidOperationException($"View id is invalid id type. id=[{id}]");
        }

        var absolute = PathHelper.IsAbsolute(path);
        var normalizePath = PathHelper.Normalize(absolute ? path : PathHelper.GetContainer((string?)currentId) + path);
        if (!entries.TryGetValue(normalizePath, out var entry))
        {
            var type = PathToType(normalizePath);
            if (type is null)
            {
                throw new InvalidOperationException($"View id is invalid id. id=[{id}]");
            }

            if (!constraint.IsValidType(type))
            {
                throw new InvalidOperationException($"View type is invalid type. id=[{id}], type=[{type.FullName}]");
            }

            entry = new PathEntry(null, new ViewDescriptor(normalizePath, type), null);
            entries[normalizePath] = entry;
        }

        if (path != normalizePath)
        {
            entries[path] = absolute ? entry : new PathEntry(currentId, entry.Descriptor, first);
        }

        return entry.Descriptor;
    }

    private Type? PathToType(string path)
    {
        var typeName = $"{options.Root}{path.Replace(PathHelper.PathSeparatorChar, '.')}{options.Suffix}";
        return options.FindType(typeName);
    }

    public void CurrentUpdated(object? id)
    {
        currentId = id;
    }
}
