namespace Smart.Mock;

using Smart.Navigation;

internal sealed class WaitingEffect : IWinUINavigationEffect
{
    private readonly TaskCompletionSource source = new();

    public List<(Type View, WinUINavigationEffectPhase Phase)> Calls { get; } = [];

    public Task EffectAsync(WinUINavigationEffectContext context)
    {
        Calls.Add((context.View.GetType(), context.Phase));
        return source.Task;
    }

    public void Complete() => source.SetResult();
}
