namespace Smart.Mock;

using Smart.Navigation;

public sealed class MockFormNavigationProvider : INavigationProvider
{
    private MockForm? focusedForm;

    public object ResolveTarget(object view)
    {
        return view;
    }

    public void OpenView(object view)
    {
        var form = (MockForm)view;

        form.Show();
        focusedForm = form;
    }

    public void CloseView(object view)
    {
        var form = (MockForm)view;

        form.Dispose();
    }

    public void ActivateView(object view, object? parameter)
    {
        var form = (MockForm)view;

        focusedForm?.Focused = null;
        focusedForm = form;

        form.IsVisible = true;
        form.Focused = parameter;
    }

    public object? DeactivateView(object view)
    {
        var form = (MockForm)view;

        form.IsVisible = false;
        var parameter = form.Focused;
        form.Focused = null;

        return parameter;
    }
}
