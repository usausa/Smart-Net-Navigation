namespace Smart.Navigation.Strategies;

public sealed class PushStrategy : IAsyncNavigationStrategy
{
    private readonly object id;

    private ViewDescriptor descriptor = default!;

    public PushStrategy(object id)
    {
        this.id = id;
    }

    public StrategyResult Initialize(INavigationController controller)
    {
        descriptor = controller.ViewMapper.FindDescriptor(id);

        return new StrategyResult(descriptor.Id, NavigationAttributes.Stacked);
    }

    public object ResolveToView(INavigationController controller)
    {
        return controller.CreateView(descriptor.Type);
    }

    public void UpdateStack(INavigationController controller, object toView)
    {
        // Stack new
        controller.ViewStack.Add(new ViewStackInfo(descriptor, toView));

        controller.OpenView(toView);

        // Deactive old
        var count = controller.ViewStack.Count;
        if (count > 1)
        {
            var index = count - 2;

            controller.ViewStack[index].RestoreParameter = controller.DeactivateView(controller.ViewStack[index].View);
        }
    }

    public async Task UpdateStackAsync(IAsyncNavigationController controller, object toView, INavigationParameter parameter)
    {
        // Stack new
        controller.ViewStack.Add(new ViewStackInfo(descriptor, toView));

        var count = controller.ViewStack.Count;
        var openTask = controller.OpenViewAsync(toView, parameter);

        // Deactive old
        if (count > 1)
        {
            var index = count - 2;
            var deactivateTask = controller.DeactivateViewAsync(controller.ViewStack[index].View, parameter);

            if (!openTask.IsCompletedSuccessfully)
            {
                await Task.WhenAll(openTask, deactivateTask).ConfigureAwait(true);
            }

            controller.ViewStack[index].RestoreParameter = await deactivateTask.ConfigureAwait(true);
        }
        else
        {
            await openTask.ConfigureAwait(true);
        }
    }
}
