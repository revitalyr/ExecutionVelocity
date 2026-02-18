namespace ExecutionVelocity.Core.ValueObjects;

public class WorkflowVelocity
{
    public int CompletedItems { get; set; }
    public int TotalItems { get; set; }
    public double Velocity { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public string WorkflowType { get; set; } = string.Empty;
}
