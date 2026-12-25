namespace Smart.Mock;

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.XamlTypeInfo;

internal static class UiThread
{
    private static readonly Lazy<DispatcherQueue> Worker = new(Start);

    public static void Run(Action action)
    {
        var task = new Task(action);
        Worker.Value.TryEnqueue(task.RunSynchronously);
        task.GetAwaiter().GetResult();
    }

    public static Task RunAsync(Func<Task> action)
    {
        var task = new Task<Task>(action);
        Worker.Value.TryEnqueue(task.RunSynchronously);
        return task.Unwrap();
    }

    private static DispatcherQueue Start()
    {
        var source = new TaskCompletionSource<DispatcherQueue>();
        var thread = new Thread(() => Application.Start(p =>
        {
            var queue = DispatcherQueue.GetForCurrentThread();
            SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(queue));
            _ = new TestApplication(source, queue);
        }))
        {
            IsBackground = true
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return source.Task.GetAwaiter().GetResult();
    }

    private sealed class TestApplication : Application, IXamlMetadataProvider
    {
        private readonly XamlControlsXamlMetaDataProvider provider = new();

        private readonly TaskCompletionSource<DispatcherQueue> source;

        private readonly DispatcherQueue queue;

        public TestApplication(TaskCompletionSource<DispatcherQueue> source, DispatcherQueue queue)
        {
            this.source = source;
            this.queue = queue;
            DispatcherShutdownMode = DispatcherShutdownMode.OnExplicitShutdown;
        }

        public IXamlType GetXamlType(Type type) => provider.GetXamlType(type);

        public IXamlType GetXamlType(string fullName) => provider.GetXamlType(fullName);

        public XmlnsDefinition[] GetXmlnsDefinitions() => provider.GetXmlnsDefinitions();

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            Resources.MergedDictionaries.Add(new XamlControlsResources());
            source.SetResult(queue);
        }
    }
}
