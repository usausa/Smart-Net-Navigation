namespace Smart.Mock;

using Smart.Navigation;

internal sealed class WaitingEffect : IWindowsNavigationEffect
{
    private readonly TaskCompletionSource source = new();

    public List<(Type View, WindowsNavigationEffectPhase Phase)> Calls { get; } = [];

    public Task EffectAsync(WindowsNavigationEffectContext context)
    {
        Calls.Add((context.View.GetType(), context.Phase));
        return source.Task;
    }

    public void Complete() => source.SetResult();
}
