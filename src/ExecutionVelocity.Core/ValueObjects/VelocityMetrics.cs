namespace ExecutionVelocity.Core.ValueObjects;

using ExecutionVelocity.Core.Enums;

public class VelocityMetrics
{
    public double AverageVelocity { get; set; }
    public double Throughput { get; set; }
    public TimeSpan AverageCycleTime { get; set; }
    public double Efficiency { get; set; }
    public double Predictability { get; set; }
    public double Flow { get; set; }
    public double LeadTime { get; set; }
    public double CycleTime { get; set; }
    public double WorkInProcess { get; set; }
    public double BlockedItems { get; set; }
    public double CompletedItems { get; set; }
    public double TotalItems { get; set; }
    public double CompletionPercentage { get; set; }
    public double VelocityTrend { get; set; }
    public double ThroughputTrend { get; set; }
    public double EfficiencyTrend { get; set; }
    public double PredictabilityTrend { get; set; }
    public double FlowTrend { get; set; }
    public double LeadTimeTrend { get; set; }
    public double CycleTimeTrend { get; set; }
    public double WorkInProcessTrend { get; set; }
    public double BlockedItemsTrend { get; set; }
    public double CompletedItemsTrend { get; set; }
    public double TotalItemsTrend { get; set; }
    public double CompletionPercentageTrend { get; set; }
    
    // Additional properties for trend support
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public double Velocity { get; set; }
    public TrendDirection Direction { get; set; }
    public double PercentChange { get; set; }
}
