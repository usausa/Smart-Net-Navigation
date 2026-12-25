namespace Smart.Mock;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui;
using Microsoft.Maui.Animations;
using Microsoft.Maui.Handlers;

internal sealed class TestHandler : ViewHandler<IView, object>
{
    private static readonly MauiContext Context = new(new ServiceCollection()
        .AddSingleton<IAnimationManager>(new AnimationManager(new TestTicker()))
        .BuildServiceProvider());

    private static readonly CommandMapper<IView, TestHandler> TestCommandMapper = new(ViewCommandMapper)
    {
        [nameof(IView.Focus)] = static (_, view, args) =>
        {
            FocusedView?.IsFocused = false;
            FocusedView = view;
            view.IsFocused = true;
            ((FocusRequest)args!).TrySetResult(true);
        }
    };

    public static IView? FocusedView { get; private set; }

    public TestHandler()
        : base(ViewMapper, TestCommandMapper)
    {
        SetMauiContext(Context);
    }

    protected override object CreatePlatformView() => new();
}
