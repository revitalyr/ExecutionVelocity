namespace ExecutionVelocity.Core.Entities;

public abstract class Snapshot
{
    public string Id { get; private set; } = string.Empty;
    public string EntityId { get; private set; } = string.Empty;
    public string EntityName { get; private set; } = string.Empty;
    public DateTime SnapshotDate { get; private set; }
    public int TotalASINs { get; private set; }
    public int CompletedASINs { get; private set; }
    public int BlockedASINs { get; private set; }
    public double CompletionPercentage { get; private set; }
    public double Velocity { get; private set; }
    public TimeSpan AverageCycleTime { get; private set; }

    protected Snapshot(string id, string entityId, string entityName, DateTime snapshotDate)
    {
        Id = id;
        EntityId = entityId;
        EntityName = entityName;
        SnapshotDate = snapshotDate;
    }

    public void UpdateMetrics(int totalASINs, int completedASINs, int blockedASINs, double completionPercentage, double velocity, TimeSpan averageCycleTime)
    {
        TotalASINs = totalASINs;
        CompletedASINs = completedASINs;
        BlockedASINs = blockedASINs;
        CompletionPercentage = completionPercentage;
        Velocity = velocity;
        AverageCycleTime = averageCycleTime;
    }
}