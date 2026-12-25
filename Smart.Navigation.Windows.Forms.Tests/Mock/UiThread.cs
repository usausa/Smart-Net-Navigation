namespace Smart.Mock;

using System.Collections.Concurrent;

internal static class UiThread
{
    private static readonly BlockingCollection<Task> Tasks = new();

    private static readonly Lazy<Thread> Worker = new(Start);

    public static void Run(Action action)
    {
        _ = Worker.Value;
        var task = new Task(action);
        Tasks.Add(task);
        task.GetAwaiter().GetResult();
    }

    private static Thread Start()
    {
        var thread = new Thread(static () =>
        {
            foreach (var task in Tasks.GetConsumingEnumerable())
            {
                task.RunSynchronously();
            }
        })
        {
            IsBackground = true
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return thread;
    }
}
