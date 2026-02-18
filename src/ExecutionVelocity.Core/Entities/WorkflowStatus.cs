using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.Entities;

public class WorkflowStatus
{
    public string Id { get; private set; } = string.Empty;
    public string? ASINId { get; private set; }
    public WorkflowType WorkflowType { get; private set; }
    public ExecutionStatus Status { get; private set; }
    public int Stage { get; private set; }
    public int TotalStages { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime StatusDate { get; private set; }
    public DateTime? LastStatusChange { get; private set; }
    public string? Notes { get; private set; }

    // Navigation properties
    public ASIN? ASIN { get; private set; }

    public WorkflowStatus(string id, string? asinId, WorkflowType workflowType, ExecutionStatus status, int stage, int totalStages, string? notes = null)
    {
        Id = id;
        ASINId = asinId;
        WorkflowType = workflowType;
        Status = status;
        Stage = stage;
        TotalStages = totalStages;
        Notes = notes;
        CreatedAt = DateTime.UtcNow;
        StatusDate = DateTime.UtcNow;
    }

    public void UpdateStatus(ExecutionStatus status, string? notes = null)
    {
        Status = status;
        LastStatusChange = DateTime.UtcNow;
        StatusDate = DateTime.UtcNow;
        Notes = notes;
    }

    public void UpdateStage(int stage, int totalStages)
    {
        Stage = stage;
        TotalStages = totalStages;
        LastStatusChange = DateTime.UtcNow;
    }

    public bool IsComplete()
    {
        return Status == ExecutionStatus.Done || Status == ExecutionStatus.Live;
    }

    public bool IsBlocked()
    {
        return Status == ExecutionStatus.Blocked || Status == ExecutionStatus.Stalled;
    }

    public bool IsActive()
    {
        return Status == ExecutionStatus.InProgress || Status == ExecutionStatus.Review;
    }

    public double GetProgressPercentage()
    {
        return TotalStages > 0 ? (double)Stage / TotalStages * 100 : 0;
    }

    public TimeSpan GetTimeInCurrentStatus()
    {
        return LastStatusChange.HasValue ? DateTime.UtcNow - LastStatusChange.Value : TimeSpan.Zero;
    }
}