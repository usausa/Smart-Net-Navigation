namespace Smart.Mock;

using Smart.Navigation;

internal sealed class WaitingEffect : IAvaloniaNavigationEffect
{
    private readonly TaskCompletionSource source = new();

    public List<(Type View, AvaloniaNavigationEffectPhase Phase)> Calls { get; } = [];

    public Task EffectAsync(AvaloniaNavigationEffectContext context)
    {
        Calls.Add((context.View.GetType(), context.Phase));
        return source.Task;
    }

    public void Complete() => source.SetResult();
}
