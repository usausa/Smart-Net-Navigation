namespace Smart.Navigation;

public sealed class NavigationParameter : INavigationParameterPrepare
{
    private abstract class TypedValue
    {
        public TypedValue? Next { get; }

        protected TypedValue(TypedValue? next)
        {
            Next = next;
        }
    }

    private sealed class TypedValue<T> : TypedValue
    {
        public T Value { get; set; }

        public TypedValue(T value, TypedValue? next)
            : base(next)
        {
            Value = value;
        }
    }

    private Dictionary<string, object?>? values;

    private TypedValue? typedValues;

    private string? effect;

    private string? preparedEffect;

    public T GetValue<T>(string key)
    {
        return (T)(values ??= [])[key]!;
    }

    public T GetValue<T>()
    {
        return FindTypedValue<T>() is { } typedValue ? typedValue.Value : throw new KeyNotFoundException($"Parameter is not found. type=[{typeof(T).FullName}]");
    }

    public T? GetValueOrDefault<T>(string key)
    {
        return (values is not null) && values.TryGetValue(key, out var value) ? (T)value! : default;
    }

    public T? GetValueOrDefault<T>()
    {
        return FindTypedValue<T>() is { } typedValue ? typedValue.Value : default;
    }

    public T GetValueOr<T>(string key, T defaultValue)
    {
        return (values is not null) && values.TryGetValue(key, out var value) ? (T)value! : defaultValue!;
    }

    public T GetValueOr<T>(T defaultValue)
    {
        return FindTypedValue<T>() is { } typedValue ? typedValue.Value : defaultValue;
    }

    public bool TryGetValue<T>(string key, out T value)
    {
        if ((values is not null) && values.TryGetValue(key, out var obj))
        {
            value = (T)obj!;
            return true;
        }

        value = default!;
        return false;
    }

    public bool TryGetValue<T>(out T value)
    {
        if (FindTypedValue<T>() is { } typedValue)
        {
            value = typedValue.Value;
            return true;
        }

        value = default!;
        return false;
    }

    public NavigationParameter SetValue<T>(string key, T value)
    {
        values ??= [];
        values[key] = value;
        return this;
    }

    public NavigationParameter SetValue<T>(T value)
    {
        if (FindTypedValue<T>() is { } typedValue)
        {
            typedValue.Value = value;
        }
        else
        {
            typedValues = new TypedValue<T>(value, typedValues);
        }

        return this;
    }

    private TypedValue<T>? FindTypedValue<T>()
    {
        for (var entry = typedValues; entry is not null; entry = entry.Next)
        {
            if (entry is TypedValue<T> typedValue)
            {
                return typedValue;
            }
        }

        return null;
    }

    public string? Effect => preparedEffect ?? effect;

    public NavigationParameter WithEffect(string value)
    {
        effect = value;
        preparedEffect = null;
        return this;
    }

    internal void ClearPreparedEffect() => preparedEffect = null;

    // INavigationParameterSetup

    void INavigationParameterPrepare.SetValue<T>(string key, T value) => SetValue(key, value);

    void INavigationParameterPrepare.SetValue<T>(T value) => SetValue(value);

    void INavigationParameterPrepare.WithEffect(string value) => preparedEffect = value;
}
