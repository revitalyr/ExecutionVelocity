namespace ExecutionVelocity.Core.ValueObjects;

public class BurnUpData
{
    public string EntityId { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public int TotalItems { get; set; }
    public int CompletedItems { get; set; }
    public double CompletionPercentage { get; set; }
    public List<BurnUpDataPoint> Points { get; set; } = new();
}