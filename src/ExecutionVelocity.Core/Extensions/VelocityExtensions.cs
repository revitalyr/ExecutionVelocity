using ExecutionVelocity.Core.ValueObjects;

namespace ExecutionVelocity.Core.Extensions;

/// <summary>
/// Extension methods to provide backward compatibility property access for value objects
/// </summary>
public static class WorkflowVelocityExtensions
{
    public static int ItemsCompleted(this ExecutionVelocity.Core.ValueObjects.WorkflowVelocity velocity) => velocity.CompletedItems;

    public static int ItemsInProgress(this ExecutionVelocity.Core.ValueObjects.WorkflowVelocity velocity) => velocity.TotalItems - velocity.CompletedItems;

    public static int ItemsBlocked(this ExecutionVelocity.Core.ValueObjects.WorkflowVelocity velocity) => 0; // Not tracked separately

    public static double Efficiency(this ExecutionVelocity.Core.ValueObjects.WorkflowVelocity velocity) => velocity.Velocity;
}

public static class BurnUpDataExtensions
{
    public static List<BurnUpDataPoint> DataPoints(this BurnUpData burnUp) => burnUp.Points;

    public static int TotalScope(this BurnUpData burnUp) => burnUp.TotalItems;

    public static int CompletedScope(this BurnUpData burnUp) => burnUp.CompletedItems;

    public static DateTime StartDate(this BurnUpData burnUp) => burnUp.PeriodStart;

    public static DateTime? EndDate(this BurnUpData burnUp) => burnUp.PeriodEnd;
}

public static class VelocityTrendExtensions
{
    public static double Velocity(this VelocityTrend trend) => trend.AverageVelocity;
    
    public static double Throughput(this VelocityTrend trend) => trend.DataPoints.Count > 0 ? trend.DataPoints.Average(dp => dp.Throughput) : 0.0;
    
    public static double PercentageChange(this VelocityTrend trend) => trend.PercentChange;
}

