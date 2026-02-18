using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.Extensions;

public static class EntityExtensions
{
    public static bool IsComplete(this ASIN asin)
    {
        return asin.WorkflowStatuses.All(ws => ws.IsComplete());
    }

    public static bool IsBlocked(this ASIN asin)
    {
        return asin.WorkflowStatuses.Any(ws => ws.IsBlocked());
    }

    public static double GetOverallProgress(this ASIN asin)
    {
        if (!asin.WorkflowStatuses.Any()) return 0;
        
        return asin.WorkflowStatuses.Average(ws => ws.GetProgressPercentage());
    }

    public static WorkflowStatus? GetWorkflowStatus(this ASIN asin, WorkflowType workflowType)
    {
        return asin.WorkflowStatuses.FirstOrDefault(ws => ws.WorkflowType == workflowType);
    }

    public static IEnumerable<WorkflowStatus> GetActiveWorkflows(this ASIN asin)
    {
        return asin.WorkflowStatuses.Where(ws => ws.IsActive());
    }
}
