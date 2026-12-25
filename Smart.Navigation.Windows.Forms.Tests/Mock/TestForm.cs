namespace Smart.Mock;

using System.Drawing;
using System.Windows.Forms;

internal sealed class TestForm : Form
{
    private const int NoActivateStyle = 0x08000000;

    public Panel Panel { get; } = new() { Dock = DockStyle.Fill };

    public Control? FocusedControl
    {
        get
        {
            var control = ActiveControl;
            while (control is IContainerControl { ActiveControl: { } active })
            {
                control = active;
            }

            return control;
        }
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= NoActivateStyle;
            return parameters;
        }
    }

    public TestForm()
    {
        StartPosition = FormStartPosition.Manual;
        Location = new Point(-20000, 0);
        ClientSize = new Size(400, 300);
        ShowInTaskbar = false;
        Controls.Add(Panel);
        Show();
    }
}
