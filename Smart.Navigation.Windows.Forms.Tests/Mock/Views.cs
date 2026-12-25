namespace Smart.Mock;

using System.Windows.Forms;

using Smart.Navigation;

public abstract class InputView : UserControl
{
    public TextBox First { get; } = new();

    public TextBox Second { get; } = new() { Top = 30 };

    protected InputView()
    {
        Controls.Add(First);
        Controls.Add(Second);
    }
}

[Group("Menu")]
public sealed class MenuView : InputView;

[Group("Detail")]
public sealed class DetailView : InputView;
