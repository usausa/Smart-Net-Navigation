namespace Smart.Mock;

using Avalonia;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;

internal static class UiThread
{
    private static readonly Lazy<Dispatcher> Worker = new(Start);

    public static void Run(Action action) => Worker.Value.Invoke(action);

    public static Task RunAsync(Func<Task> action) => Worker.Value.InvokeAsync(action);

    private static Dispatcher Start()
    {
        var source = new TaskCompletionSource<Dispatcher>();
        var thread = new Thread(() =>
        {
            AppBuilder.Configure<TestApplication>()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions())
                .SetupWithoutStarting();
            source.SetResult(Dispatcher.UIThread);
            Dispatcher.UIThread.MainLoop(CancellationToken.None);
        })
        {
            IsBackground = true
        };
        thread.Start();
        return source.Task.GetAwaiter().GetResult();
    }

    private sealed class TestApplication : Application
    {
        public override void Initialize() => Styles.Add(new FluentTheme());
    }
}
