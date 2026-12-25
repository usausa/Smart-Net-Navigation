namespace Smart.Mock;

using Smart.Navigation;

internal sealed class WaitingEffect : IMauiNavigationEffect
{
    private readonly TaskCompletionSource source = new();

    public List<(Type View, MauiNavigationEffectPhase Phase)> Calls { get; } = [];

    public Task EffectAsync(MauiNavigationEffectContext context)
    {
        Calls.Add((context.View.GetType(), context.Phase));
        return source.Task;
    }

    public void Complete() => source.SetResult();
}
