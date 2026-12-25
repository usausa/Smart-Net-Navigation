namespace Smart.Navigation.Strategies;

public sealed class GroupPushStrategy : IAsyncNavigationStrategy
{
    private readonly object id;

    private ViewDescriptor descriptor = default!;

    private object groupId = default!;

    private bool reorder;

    private ViewStackInfo? activateStackInfo;

    private ViewStackInfo? deactivateStackInfo;

    public GroupPushStrategy(object id)
    {
        this.id = id;
    }

    public StrategyResult? Initialize(INavigationController controller)
    {
        descriptor = controller.ViewMapper.FindDescriptor(id);

        var group = GroupAttributeCache.Resolve(descriptor.Type);
        if (group is null)
        {
            throw new InvalidOperationException($"View is not grouped. id=[{id}]");
        }

        groupId = group.Id;

        var stack = controller.ViewStack;
        var exist = false;
        ViewStackInfo? groupStackInfo = null;
        foreach (var stackInfo in stack)
        {
            if (IsGrouped(stackInfo))
            {
                groupStackInfo = stackInfo;
                exist |= Equals(stackInfo.Descriptor.Id, descriptor.Id);
            }
            else if (groupStackInfo is not null)
            {
                reorder = true;
            }
        }

        if (stack.Count > 0)
        {
            deactivateStackInfo = stack[^1];
        }

        // exist ?
        if (exist)
        {
            // and last ?
            if (ReferenceEquals(groupStackInfo, deactivateStackInfo))
            {
                return null;
            }

            // Deactivate top & Active group
            activateStackInfo = groupStackInfo!;
            return new StrategyResult(activateStackInfo.Descriptor.Id, NavigationAttributes.Restore);
        }

        return new StrategyResult(descriptor.Id, NavigationAttributes.Stacked);
    }

    private bool IsGrouped(ViewStackInfo stackInfo)
    {
        return Equals(groupId, GroupAttributeCache.Resolve(stackInfo.Descriptor.Type)?.Id);
    }

    public object ResolveToView(INavigationController controller)
    {
        return activateStackInfo is null ? controller.CreateView(descriptor.Type) : activateStackInfo.View;
    }

    public void UpdateStack(INavigationController controller, object toView)
    {
        if (activateStackInfo is null)
        {
            // Stack new
            controller.ViewStack.Add(new ViewStackInfo(descriptor, toView));

            controller.OpenView(toView);

            ReplaceStack(controller.ViewStack);

            // Deactivate old
            deactivateStackInfo?.RestoreParameter = controller.DeactivateView(deactivateStackInfo.View);
        }
        else
        {
            ReplaceStack(controller.ViewStack);

            // Deactivate old
            deactivateStackInfo!.RestoreParameter = controller.DeactivateView(deactivateStackInfo.View);

            // Activate restored
            controller.ActivateView(activateStackInfo.View, activateStackInfo.RestoreParameter);
            activateStackInfo.RestoreParameter = null;
        }
    }

    public async Task UpdateStackAsync(IAsyncNavigationController controller, object toView, INavigationParameter parameter)
    {
        Task showTask;
        Task<object?>? deactivateTask;
        if (activateStackInfo is null)
        {
            // Stack new
            controller.ViewStack.Add(new ViewStackInfo(descriptor, toView));

            showTask = controller.OpenViewAsync(toView, parameter);

            ReplaceStack(controller.ViewStack);

            // Deactivate old
            deactivateTask = deactivateStackInfo is null ? null : controller.DeactivateViewAsync(deactivateStackInfo.View, parameter);
        }
        else
        {
            ReplaceStack(controller.ViewStack);

            // Deactivate old
            deactivateTask = controller.DeactivateViewAsync(deactivateStackInfo!.View, parameter);

            // Activate restored
            showTask = controller.ActivateViewAsync(activateStackInfo.View, activateStackInfo.RestoreParameter, parameter);
            activateStackInfo.RestoreParameter = null;
        }

        if (deactivateTask is null)
        {
            await showTask.ConfigureAwait(true);
        }
        else
        {
            if (!showTask.IsCompletedSuccessfully)
            {
                await Task.WhenAll(showTask, deactivateTask).ConfigureAwait(true);
            }

            deactivateStackInfo!.RestoreParameter = await deactivateTask.ConfigureAwait(true);
        }
    }

    private void ReplaceStack(List<ViewStackInfo> stack)
    {
        if (!reorder)
        {
            return;
        }

        // Replace stack
        var index = 0;
        for (var count = stack.Count; count > 0; count--)
        {
            var stackInfo = stack[index];
            if (IsGrouped(stackInfo))
            {
                stack.RemoveAt(index);
                stack.Add(stackInfo);
            }
            else
            {
                index++;
            }
        }
    }
}
