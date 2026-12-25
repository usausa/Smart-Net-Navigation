namespace Smart.Mock;

using Smart.Navigation;

public sealed class MockAsyncFormNavigationProvider : IAsyncNavigationProvider
{
    private readonly MockFormNavigationProvider provider = new();

    private readonly EventRecorder recorder;

    public Dictionary<string, TaskCompletionSource> WaitingEffects { get; } = [];

    public MockAsyncFormNavigationProvider(EventRecorder recorder)
    {
        this.recorder = recorder;
    }

    public object ResolveTarget(object view) => provider.ResolveTarget(view);

    public void OpenView(object view) => provider.OpenView(view);

    public void CloseView(object view) => provider.CloseView(view);

    public void ActivateView(object view, object? parameter) => provider.ActivateView(view, parameter);

    public object? DeactivateView(object view) => provider.DeactivateView(view);

    public Task OpenViewAsync(object view, INavigationParameter parameter)
    {
        Record("Open", view, parameter);
        OpenView(view);
        return PlayAsync("Open", view);
    }

    public Task CloseViewAsync(object view, INavigationParameter parameter)
    {
        Record("Close", view, parameter);
        CloseView(view);
        return PlayAsync("Close", view);
    }

    public Task ActivateViewAsync(object view, object? state, INavigationParameter parameter)
    {
        Record("Activate", view, parameter);
        ActivateView(view, state);
        return PlayAsync("Activate", view);
    }

    public async Task<object?> DeactivateViewAsync(object view, INavigationParameter parameter)
    {
        Record("Deactivate", view, parameter);
        await PlayAsync("Deactivate", view);
        return DeactivateView(view);
    }

    private Task PlayAsync(string phase, object view) =>
        WaitingEffects.TryGetValue($"{phase}:{view.GetType().Name}", out var source) ? source.Task : Task.CompletedTask;

    private void Record(string phase, object view, INavigationParameter parameter)
    {
        recorder.Events.Add($"{phase}:{view.GetType().Name}:{parameter.Effect}");
    }
}
