namespace hyxutil.Core;

public interface IOperationExecutor
{
    Task<OperationPlan> CreatePlanAsync(string operationId, CancellationToken cancellationToken = default);
    Task<OperationResult> ExecuteAsync(OperationPlan plan, bool userConfirmed, CancellationToken cancellationToken = default);
    Task<OperationResult> RevertAsync(string operationId, CancellationToken cancellationToken = default);
}
