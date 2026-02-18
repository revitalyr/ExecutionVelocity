namespace ExecutionVelocity.Core.ValueObjects;

public class VelocityTrend
{
    public double AverageVelocity { get; set; }
    public double PercentChange { get; set; }
    public List<VelocityTrendDataPoint> DataPoints { get; set; } = new();
}

public class VelocityTrendDataPoint
{
    public DateTime Date { get; set; }
    public double Velocity { get; set; }
    public double Throughput { get; set; }
}
