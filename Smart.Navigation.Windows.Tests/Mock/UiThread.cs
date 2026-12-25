namespace Smart.Mock;

using System.Windows.Threading;

internal static class UiThread
{
    private static readonly Lazy<Dispatcher> Worker = new(Start);

    public static void Run(Action action) => Worker.Value.Invoke(action);

    public static Task RunAsync(Func<Task> action) => Worker.Value.InvokeAsync(action).Task.Unwrap();

    private static Dispatcher Start()
    {
        var source = new TaskCompletionSource<Dispatcher>();
        var thread = new Thread(() =>
        {
            source.SetResult(Dispatcher.CurrentDispatcher);
            Dispatcher.Run();
        })
        {
            IsBackground = true
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return source.Task.GetAwaiter().GetResult();
    }
}
