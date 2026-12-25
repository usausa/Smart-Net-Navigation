namespace Smart.Navigation;

public static class NavigationParameterTests
{
    [Fact]
    public static void ParameterGetValueByKey()
    {
        var parameter = new NavigationParameter();

        parameter.SetValue("test", "abc");
        Assert.Equal("abc", parameter.GetValue<string>("test"));
    }

    [Fact]
    public static void ParameterGetValue()
    {
        var parameter = new NavigationParameter();

        parameter.SetValue("abc");
        Assert.Equal("abc", parameter.GetValue<string>());
    }

    [Fact]
    public static void ParameterGetValueOrDefaultByKey()
    {
        var parameter = new NavigationParameter();

        Assert.Null(parameter.GetValueOrDefault<string>("test"));
        parameter.SetValue("test", "abc");
        Assert.Equal("abc", parameter.GetValueOrDefault<string>("test"));
    }

    [Fact]
    public static void ParameterGetValueOrDefault()
    {
        var parameter = new NavigationParameter();

        Assert.Null(parameter.GetValueOrDefault<string>());
        parameter.SetValue("abc");
        Assert.Equal("abc", parameter.GetValueOrDefault<string>());
    }

    [Fact]
    public static void ParameterGetValueOrByKey()
    {
        var parameter = new NavigationParameter();

        Assert.Equal("xyz", parameter.GetValueOr("test", "xyz"));
        parameter.SetValue("test", "abc");
        Assert.Equal("abc", parameter.GetValueOr("test", "xyz"));
    }

    [Fact]
    public static void ParameterGetValueOr()
    {
        var parameter = new NavigationParameter();

        Assert.Equal("xyz", parameter.GetValueOr("xyz"));
        parameter.SetValue("abc");
        Assert.Equal("abc", parameter.GetValueOr("xyz"));
    }

    [Fact]
    public static void ParameterTryGetValueByKey()
    {
        var parameter = new NavigationParameter();

        Assert.False(parameter.TryGetValue<string>("test", out var value));
        Assert.Null(value);

        parameter.SetValue("test", "abc");
        Assert.False(parameter.TryGetValue("other", out value));
        Assert.Null(value);
        Assert.True(parameter.TryGetValue("test", out value));
        Assert.Equal("abc", value);
    }

    [Fact]
    public static void ParameterTryGetValue()
    {
        var parameter = new NavigationParameter();

        Assert.False(parameter.TryGetValue<string>(out var value));
        Assert.Null(value);

        parameter.SetValue("abc");
        Assert.False(parameter.TryGetValue<int>(out var number));
        Assert.Equal(0, number);
        Assert.True(parameter.TryGetValue(out value));
        Assert.Equal("abc", value);
    }

    [Fact]
    public static void ParameterGetValueFailedWithoutValue()
    {
        var parameter = new NavigationParameter();

        Assert.Throws<KeyNotFoundException>(() => parameter.GetValue<string>("test"));
        Assert.Throws<KeyNotFoundException>(parameter.GetValue<string>);
    }

    [Fact]
    public static void ParameterNullValueIsNotDefault()
    {
        var parameter = new NavigationParameter();

        parameter.SetValue<string?>("test", null);
        parameter.SetValue<string?>(null);
        Assert.Null(parameter.GetValueOr<string?>("test", "xyz"));
        Assert.Null(parameter.GetValueOr<string?>("xyz"));
        Assert.True(parameter.TryGetValue<string?>("test", out _));
        Assert.True(parameter.TryGetValue<string?>(out _));
    }

    [Fact]
    public static void ParameterValueIsReplacedByLaterValue()
    {
        var parameter = new NavigationParameter();

        parameter.SetValue("test", "abc");
        parameter.SetValue("abc");
        parameter.SetValue(1);
        parameter.SetValue("test", "xyz");
        parameter.SetValue("xyz");
        Assert.Equal("xyz", parameter.GetValue<string>("test"));
        Assert.Equal("xyz", parameter.GetValue<string>());
        Assert.Equal(1, parameter.GetValue<int>());
    }

    [Fact]
    public static void ParameterTypeIsDistinguishedByTypeArgument()
    {
        var parameter = new NavigationParameter();

        var numbers = new List<int>();
        var names = new List<string>();
        parameter.SetValue(numbers);
        parameter.SetValue(names);
        Assert.Same(numbers, parameter.GetValue<List<int>>());
        Assert.Same(names, parameter.GetValue<List<string>>());
    }

    [Fact]
    public static void ParameterTypeIsDistinguishedByNamespace()
    {
        var parameter = new NavigationParameter();

        var customer = new Customers.Entity();
        var order = new Orders.Entity();
        parameter.SetValue(customer);
        parameter.SetValue(order);
        Assert.Same(customer, parameter.GetValue<Customers.Entity>());
        Assert.Same(order, parameter.GetValue<Orders.Entity>());
    }

    [Fact]
    public static void ParameterOfOtherTypeIsNotFound()
    {
        var parameter = new NavigationParameter();

        parameter.SetValue<int?>(1);
        Assert.False(parameter.TryGetValue<DateTime?>(out _));
        Assert.Null(parameter.GetValueOrDefault<DateTime?>());
        Assert.Equal(DateTime.MaxValue, parameter.GetValueOr<DateTime?>(DateTime.MaxValue));
        Assert.Throws<KeyNotFoundException>(() => parameter.GetValue<DateTime?>());
        Assert.Equal(1, parameter.GetValue<int?>());
    }

    [Fact]
    public static void ParameterTypeIsNotMixedWithKey()
    {
        var parameter = new NavigationParameter();

        parameter.SetValue("abc");
        Assert.False(parameter.TryGetValue<string>(nameof(String), out _));

        parameter.SetValue(nameof(String), 1);
        Assert.Equal("abc", parameter.GetValue<string>());
        Assert.Equal(1, parameter.GetValue<int>(nameof(String)));
    }

    [Fact]
    public static void EffectByCallerReplacesPreparedEffect()
    {
        var parameter = new NavigationParameter();

        ((INavigationParameterPrepare)parameter).WithEffect("Forward");
        Assert.Equal("Forward", parameter.Effect);

        parameter.WithEffect("Fade");
        Assert.Equal("Fade", parameter.Effect);
    }

    private static class Customers
    {
        public sealed class Entity;
    }

    private static class Orders
    {
        public sealed class Entity;
    }
}
