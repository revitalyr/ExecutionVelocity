namespace ExecutionVelocity.Core.ValueObjects;

public class SnapshotComparison
{
    public string EntityId { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public DateTime ComparisonDate { get; set; }
    public DateTime PreviousDate { get; set; }
    public int TotalASINs { get; set; }
    public int CompletedASINs { get; set; }
    public int BlockedASINs { get; set; }
    public double CompletionPercentage { get; set; }
    public double Velocity { get; set; }
    public TimeSpan AverageCycleTime { get; set; }
    public int NewASINs { get; set; }
    public int RemovedASINs { get; set; }
    public int ChangedASINs { get; set; }
    public List<string> KeyChanges { get; set; } = new();
    public List<string> Insights { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
}