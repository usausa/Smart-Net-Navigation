namespace Smart.Navigation.Components;

using System.Diagnostics.CodeAnalysis;

using Smart.Converter;

[RequiresUnreferencedCode("Uses ObjectConverter, which uses reflection to discover types at runtime.")]
[RequiresDynamicCode("Uses ObjectConverter, which uses MakeGenericType/MakeGenericMethod at runtime.")]
public sealed class SmartConverter : IConverter
{
    private readonly IObjectConverter converter;

    public SmartConverter()
        : this(ObjectConverter.Default)
    {
    }

    public SmartConverter(IObjectConverter converter)
    {
        this.converter = converter;
    }

    public object? Convert(object? value, Type type)
    {
        return converter.Convert(value, type);
    }
}
