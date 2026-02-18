namespace ExecutionVelocity.Core.ValueObjects;

public class BurnUpDataPoint
{
    public DateTime Date { get; set; }
    public int CompletedWork { get; set; }
    public int TotalWork { get; set; }
    public double ProgressPercentage { get; set; }
}