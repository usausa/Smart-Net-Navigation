namespace Smart.Mock;

using System.Collections.Concurrent;

using Microsoft.Maui.Dispatching;

internal sealed class UiThread : SynchronizationContext, IDispatcher, IDispatcherProvider
{
    private static readonly BlockingCollection<(SendOrPostCallback Callback, object? State)> Queue = new();

    private static readonly Lazy<UiThread> Worker = new(Start);

    public static UiThread Instance => Worker.Value;

    public bool IsDispatchRequired => !ReferenceEquals(Current, this);

    public static void Run(Action action)
    {
        var task = new Task(action);
        Instance.Post(static x => ((Task)x!).RunSynchronously(), task);
        task.GetAwaiter().GetResult();
    }

    public static Task RunAsync(Func<Task> action)
    {
        var task = new Task<Task>(action);
        Instance.Post(static x => ((Task)x!).RunSynchronously(), task);
        return task.Unwrap();
    }

    public override void Post(SendOrPostCallback d, object? state) => Queue.Add((d, state));

    public bool Dispatch(Action action)
    {
        Post(static x => ((Action)x!)(), action);
        return true;
    }

    public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();

    public IDispatcherTimer CreateTimer() => throw new NotSupportedException();

    public IDispatcher? GetForCurrentThread() => ReferenceEquals(Current, this) ? this : null;

    private static UiThread Start()
    {
        var context = new UiThread();
        DispatcherProvider.SetCurrent(context);
        var thread = new Thread(() =>
        {
            SetSynchronizationContext(context);
            foreach (var (callback, state) in Queue.GetConsumingEnumerable())
            {
                callback(state);
            }
        })
        {
            IsBackground = true
        };
        thread.Start();
        return context;
    }
}
