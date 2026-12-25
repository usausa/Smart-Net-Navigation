namespace Smart.Navigation.Strategies;

public sealed class GroupPopStrategy : IAsyncNavigationStrategy
{
    private readonly bool leaveLast;

    private int start;

    private ViewStackInfo restoreStackInfo = default!;

    public GroupPopStrategy(bool leaveLast)
    {
        this.leaveLast = leaveLast;
    }

    public StrategyResult? Initialize(INavigationController controller)
    {
        if (controller.ViewStack.Count == 0)
        {
            throw new InvalidOperationException("View is not stacked.");
        }

        var lastStackInfo = controller.ViewStack[^1];
        var group = GroupAttributeCache.Resolve(lastStackInfo.Descriptor.Type);
        if (group is null)
        {
            throw new InvalidOperationException("Current view is not grouped.");
        }

        start = FindStartOfGroup(controller.ViewStack, group.Id);
        if (leaveLast)
        {
            start++;
        }

        if (start == controller.ViewStack.Count)
        {
            return null;
        }

        if (start < 1)
        {
            throw new InvalidOperationException($"Pop group is invalid. group=[{group.Id}]");
        }

        restoreStackInfo = controller.ViewStack[start - 1];
        return new StrategyResult(restoreStackInfo.Descriptor.Id, NavigationAttributes.Restore);
    }

    private static int FindStartOfGroup(List<ViewStackInfo> stack, object groupId)
    {
        var start = stack.Count - 1;
        while ((start > 0) && Equals(groupId, GroupAttributeCache.Resolve(stack[start - 1].Descriptor.Type)?.Id))
        {
            start--;
        }

        return start;
    }

    public object ResolveToView(INavigationController controller)
    {
        return restoreStackInfo.View;
    }

    public void UpdateStack(INavigationController controller, object toView)
    {
        // Activate restored
        controller.ActivateView(restoreStackInfo.View, restoreStackInfo.RestoreParameter);
        restoreStackInfo.RestoreParameter = null;

        // Remove old
        var stack = controller.ViewStack;
        for (var i = stack.Count - 1; i >= start; i--)
        {
            controller.CloseView(stack[i].View);
        }

        stack.RemoveRange(start, stack.Count - start);
    }

    public async Task UpdateStackAsync(IAsyncNavigationController controller, object toView, INavigationParameter parameter)
    {
        // Activate restored
        var activateTask = controller.ActivateViewAsync(restoreStackInfo.View, restoreStackInfo.RestoreParameter, parameter);
        restoreStackInfo.RestoreParameter = null;

        // Remove old
        var stack = controller.ViewStack;
        var count = stack.Count - start;
        Task[]? tasks = null;
        for (var i = 0; i < count; i++)
        {
            var closeTask = controller.CloseViewAsync(stack[start + i].View, parameter);
            if ((tasks is null) && !closeTask.IsCompletedSuccessfully)
            {
                tasks = new Task[count - i + 1];
                tasks[0] = activateTask;
            }

            tasks?[^(count - i)] = closeTask;
        }

        await (tasks is null ? activateTask : Task.WhenAll(tasks)).ConfigureAwait(true);

        stack.RemoveRange(start, count);
    }
}
