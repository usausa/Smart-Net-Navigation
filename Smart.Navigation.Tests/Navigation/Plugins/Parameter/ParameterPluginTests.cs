namespace Smart.Navigation.Plugins.Parameter;

using Smart.Mock;

public sealed class ParameterPluginTests
{
    [Fact]
    public static void Parameter()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(Form1));

        var form1 = (Form1)navigator.CurrentView!;
        form1.IntParameter = 123;
        form1.StringParameter = "abc";

        navigator.Forward(typeof(Form2));

        // Assert
        Assert.Equal(1, navigator.StackedCount);
        var form2 = (Form2)navigator.CurrentView!;
        Assert.Equal(123, form2.IntParameter);
        Assert.Equal("abc", form2.StringParameter);
    }

    [Fact]
    public static void ParameterOneWay()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(Form1));

        var form1 = (Form1)navigator.CurrentView!;
        form1.IntParameter = 123;
        form1.StringParameter = "abc";

        navigator.Push(typeof(OneWayForm));

        // Assert
        var oneWayForm = (OneWayForm)navigator.CurrentView!;
        Assert.Equal(123, oneWayForm.IntParameter);
        Assert.Null(oneWayForm.StringParameter);

        // Act
        oneWayForm.IntParameter = 987;
        oneWayForm.StringParameter = "xyz";

        // Act & Assert
        navigator.Pop();
        Assert.Equal(123, form1.IntParameter);
        Assert.Equal("xyz", form1.StringParameter);
    }

    [Fact]
    public static void ParameterNamed()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(Named1Form));

        var namedForm1 = (Named1Form)navigator.CurrentView!;
        namedForm1.Value1 = 123;
        namedForm1.Parameter2 = "abc";

        navigator.Forward(typeof(Named2Form));

        // Assert
        var namedForm2 = (Named2Form)navigator.CurrentView!;
        Assert.Equal(123, namedForm2.Parameter1);
        Assert.Equal("abc", namedForm2.Value2);
    }

    [Fact]
    public static void ParameterConvert()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(Convert1Form));

        var convertForm1 = (Convert1Form)navigator.CurrentView!;
        convertForm1.Value1 = 123;
        convertForm1.Value2 = "456";

        navigator.Forward(typeof(Convert2Form));

        // Assert
        var convertForm2 = (Convert2Form)navigator.CurrentView!;
        Assert.Equal("123", convertForm2.Value1);
        Assert.Equal(456, convertForm2.Value2);
    }

    [Fact]
    public static void ParameterDuplicatedNameFailed()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();
        navigator.Forward(typeof(Form1));

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(DuplicatedForm)));
        Assert.Contains(typeof(DuplicatedForm).FullName!, exception.Message, StringComparison.Ordinal);
        Assert.Contains("name=[value]", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(DuplicatedForm)));
        Assert.Throws<InvalidOperationException>(() => navigator.Forward(typeof(HiddenForm)));
    }

    [Fact]
    public static void ParameterSameNameByDirection()
    {
        // Arrange
        var navigator = new NavigatorConfig()
            .UseMockFormProvider()
            .ToNavigator();

        // Act
        navigator.Forward(typeof(DirectionForm));

        var directionForm1 = (DirectionForm)navigator.CurrentView!;
        directionForm1.Output = "abc";

        navigator.Forward(typeof(DirectionForm));

        // Assert
        var directionForm2 = (DirectionForm)navigator.CurrentView!;
        Assert.Equal("abc", directionForm2.Input1);
        Assert.Equal("abc", directionForm2.Input2);
        Assert.Equal("abc", directionForm2.Input3);
    }

    public sealed class Form1 : MockForm
    {
        [Parameter]
        public int IntParameter { get; set; }

        [Parameter]
        public string? StringParameter { get; set; }
    }

    public sealed class Form2 : MockForm
    {
        [Parameter]
        public int IntParameter { get; set; }

        [Parameter]
        public string? StringParameter { get; set; }
    }

    public sealed class OneWayForm : MockForm
    {
        [Parameter(Directions.Import)]
        public int IntParameter { get; set; }

        [Parameter(Directions.Export)]
        public string? StringParameter { get; set; }
    }

    public sealed class Named1Form : MockForm
    {
        [Parameter("Parameter1")]
        public int Value1 { get; set; }

        [Parameter]
        public string? Parameter2 { get; set; }
    }

    public sealed class Named2Form : MockForm
    {
        [Parameter]
        public int Parameter1 { get; set; }

        [Parameter("Parameter2")]
        public string? Value2 { get; set; }
    }

    public sealed class Convert1Form : MockForm
    {
        [Parameter]
        public int Value1 { get; set; }

        [Parameter]
        public string? Value2 { get; set; }
    }

    public sealed class Convert2Form : MockForm
    {
        [Parameter]
        public string? Value1 { get; set; }

        [Parameter]
        public int Value2 { get; set; }
    }

    public sealed class DuplicatedForm : MockForm
    {
        [Parameter]
        public string? Other1 { get; set; }

        [Parameter("Value")]
        public string? Value1 { get; set; }

        [Parameter]
        public string? Other2 { get; set; }

        [Parameter("value")]
        public string? Value2 { get; set; }
    }

    public class BaseForm : MockForm
    {
        [Parameter]
        public object? Value { get; set; }
    }

    public sealed class HiddenForm : BaseForm
    {
        [Parameter]
        public new string? Value { get; set; }
    }

    public sealed class DirectionForm : MockForm
    {
        [Parameter(Directions.Import, "Value")]
        public string? Input1 { get; set; }

        [Parameter(Directions.Import, "Value")]
        public string? Input2 { get; set; }

        [Parameter(Directions.Export, "Value")]
        public string? Output { get; set; }

        [Parameter(Directions.Import, "Value")]
        public string? Input3 { get; set; }
    }
}
