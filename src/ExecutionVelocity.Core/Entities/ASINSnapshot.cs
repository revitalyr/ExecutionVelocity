namespace ExecutionVelocity.Core.Entities;

public class ASINSnapshot : Snapshot
{
    public string ASINId { get; private set; } = string.Empty;
    public string ASINValue { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string ClusterId { get; private set; } = string.Empty;
    public string PortfolioId { get; private set; } = string.Empty;
    public int WorkflowStagesCompleted { get; private set; }
    public int TotalWorkflowStages { get; private set; }
    public List<string> ActiveWorkflows { get; private set; } = new();

    // Navigation properties
    public ASIN? ASIN { get; private set; }

    public ASINSnapshot(string id, string asinId, string asinValue, string title, string clusterId, string portfolioId, DateTime snapshotDate)
        : base(id, asinId, title, snapshotDate)
    {
        ASINId = asinId;
        ASINValue = asinValue;
        Title = title;
        ClusterId = clusterId;
        PortfolioId = portfolioId;
    }

    public void UpdateWorkflowProgress(int workflowStagesCompleted, int totalWorkflowStages, List<string> activeWorkflows)
    {
        WorkflowStagesCompleted = workflowStagesCompleted;
        TotalWorkflowStages = totalWorkflowStages;
        ActiveWorkflows = activeWorkflows;
    }
}