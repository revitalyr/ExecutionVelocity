using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.ValueObjects;

namespace ExecutionVelocity.Core.DTOs;

public class ExecutiveReportDTO
{
    public string PortfolioId { get; set; } = string.Empty;
    public string PortfolioName { get; set; } = string.Empty;
    public DateTime ReportDate { get; set; }
    public ExecutiveOverview Overview { get; set; } = new();
    public List<WorkflowSummary> WorkflowSummaries { get; set; } = new();
    public List<ClusterPerformance> TopClusters { get; set; } = new();
    public List<BottleneckAlert> CriticalBottlenecks { get; set; } = new();
    public PerformanceTrends Trends { get; set; } = new();
    public List<string> KeyInsights { get; set; } = new();
}

public class ExecutiveOverview
{
    public int TotalASINs { get; set; }
    public int CompletedASINs { get; set; }
    public double CompletionPercentage { get; set; }
    public int BlockedASINs { get; set; }
    public double AverageVelocity { get; set; }
    public double Throughput { get; set; }
    public TimeSpan AverageCycleTime { get; set; }
    public int TotalClusters { get; set; }
    public int CompletedClusters { get; set; }
}

public class WorkflowSummary
{
    public WorkflowType WorkflowType { get; set; }
    public int TotalItems { get; set; }
    public int CompletedItems { get; set; }
    public int InProgressItems { get; set; }
    public int BlockedItems { get; set; }
    public double CompletionPercentage { get; set; }
    public double Velocity { get; set; }
    public bool IsBottleneck { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class ClusterPerformance
{
    public string ClusterId { get; set; } = string.Empty;
    public string ClusterName { get; set; } = string.Empty;
    public int TotalASINs { get; set; }
    public int CompletedASINs { get; set; }
    public double CompletionPercentage { get; set; }
    public double Velocity { get; set; }
    public int BlockedASINs { get; set; }
    public string PerformanceRating { get; set; } = string.Empty;
}

public class PerformanceTrends
{
    public List<TrendDataPoint> VelocityTrend { get; set; } = new();
    public List<TrendDataPoint> ThroughputTrend { get; set; } = new();
    public List<TrendDataPoint> CompletionTrend { get; set; } = new();
    public TrendDirection OverallTrend { get; set; }
    public double PercentageChange { get; set; }
}

public class TrendDataPoint
{
    public DateTime Date { get; set; }
    public double Value { get; set; }
    public string Label { get; set; } = string.Empty;
}

public class ClusterReportDTO
{
    public string ClusterId { get; set; } = string.Empty;
    public string ClusterName { get; set; } = string.Empty;
    public string PortfolioId { get; set; } = string.Empty;
    public string PortfolioName { get; set; } = string.Empty;
    public DateTime ReportDate { get; set; }
    public ClusterOverview Overview { get; set; } = new();
    public List<ASINPerformance> ASINPerformances { get; set; } = new();
    public List<WorkflowAnalysis> WorkflowAnalyses { get; set; } = new();
    public List<BottleneckAlert> ActiveBottlenecks { get; set; } = new();
    public BurnUpChart BurnUpData { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
}

public class ClusterOverview
{
    public int TotalASINs { get; set; }
    public int CompletedASINs { get; set; }
    public double CompletionPercentage { get; set; }
    public int BlockedASINs { get; set; }
    public double AverageVelocity { get; set; }
    public TimeSpan AverageCycleTime { get; set; }
    public WorkflowType? PrimaryBottleneck { get; set; }
    public DateTime? EstimatedCompletion { get; set; }
}

public class ASINPerformance
{
    public string ASINId { get; set; } = string.Empty;
    public string ASINValue { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public double OverallProgress { get; set; }
    public List<WorkflowStatus> WorkflowStatuses { get; set; } = new();
    public bool IsBlocked { get; set; }
    public bool IsOnTrack { get; set; }
    public string PerformanceRating { get; set; } = string.Empty;
    public int Rank { get; set; }
}

public class WorkflowAnalysis
{
    public WorkflowType WorkflowType { get; set; }
    public int TotalASINs { get; set; }
    public int CompletedASINs { get; set; }
    public int InProgressASINs { get; set; }
    public int BlockedASINs { get; set; }
    public double Velocity { get; set; }
    public TimeSpan AverageCycleTime { get; set; }
    public List<StagePerformance> StagePerformances { get; set; } = new();
    public bool IsBottleneck { get; set; }
    public string BottleneckReason { get; set; } = string.Empty;
}

public class StagePerformance
{
    public int Stage { get; set; }
    public string StageName { get; set; } = string.Empty;
    public int ASINsInStage { get; set; }
    public TimeSpan AverageTimeInStage { get; set; }
    public double ExitRate { get; set; }
    public bool IsBottleneckStage { get; set; }
}

public class BurnUpChart
{
    public List<BurnUpDataPoint> DataPoints { get; set; } = new();
    public int TotalScope { get; set; }
    public int CurrentCompleted { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? EstimatedCompletion { get; set; }
}

public class BurnUpDataPoint
{
    public DateTime Date { get; set; }
    public int CompletedWork { get; set; }
    public int TotalWork { get; set; }
    public double ProgressPercentage { get; set; }
}

public class ASINReportDTO
{
    public string ASINId { get; set; } = string.Empty;
    public string ASINValue { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ClusterId { get; set; } = string.Empty;
    public string ClusterName { get; set; } = string.Empty;
    public string PortfolioId { get; set; } = string.Empty;
    public string PortfolioName { get; set; } = string.Empty;
    public DateTime ReportDate { get; set; }
    public ASINOverview Overview { get; set; } = new();
    public List<WorkflowDetail> WorkflowDetails { get; set; } = new();
    public List<Milestone> Milestones { get; set; } = new();
    public Timeline Timeline { get; set; } = new();
    public List<string> Issues { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
}

public class ASINOverview
{
    public double OverallProgress { get; set; }
    public bool IsComplete { get; set; }
    public bool IsBlocked { get; set; }
    public bool IsOnTrack { get; set; }
    public DateTime? EstimatedCompletion { get; set; }
    public TimeSpan TotalElapsedTime { get; set; }
    public WorkflowType? CriticalPath { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class WorkflowDetail
{
    public WorkflowType WorkflowType { get; set; }
    public ExecutionStatus CurrentStatus { get; set; }
    public int CurrentStage { get; set; }
    public int TotalStages { get; set; }
    public double ProgressPercentage { get; set; }
    public DateTime StatusStartDate { get; set; }
    public TimeSpan TimeInCurrentStatus { get; set; }
    public List<StageHistory> StageHistory { get; set; } = new();
    public List<string> Blockers { get; set; } = new();
    public bool IsOnCriticalPath { get; set; }
}

public class StageHistory
{
    public int Stage { get; set; }
    public string StageName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public TimeSpan Duration { get; set; }
    public bool IsCompleted { get; set; }
}

public class Milestone
{
    public string Name { get; set; } = string.Empty;
    public DateTime? PlannedDate { get; set; }
    public DateTime? ActualDate { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsOverdue { get; set; }
    public TimeSpan? Delay { get; set; }
}

public class Timeline
{
    public DateTime StartDate { get; set; }
    public DateTime? ExpectedCompletion { get; set; }
    public List<TimelineEvent> Events { get; set; } = new();
    public double ProgressPercentage { get; set; }
}

public class TimelineEvent
{
    public DateTime Date { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public WorkflowType? WorkflowType { get; set; }
    public string? Stage { get; set; }
}

public class ClientReportDTO
{
    public string PortfolioId { get; set; } = string.Empty;
    public string PortfolioName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public DateTime ReportDate { get; set; }
    public DateTime ReportingPeriodStart { get; set; }
    public DateTime ReportingPeriodEnd { get; set; }
    public ClientOverview Overview { get; set; } = new();
    public List<ClientMetric> KeyMetrics { get; set; } = new();
    public List<ClientAchievement> Achievements { get; set; } = new();
    public List<ClientIssue> Issues { get; set; } = new();
    public ClientForecast Forecast { get; set; } = new();
    public List<string> NextSteps { get; set; } = new();
}

public class ClientOverview
{
    public int TotalASINs { get; set; }
    public int NewASINsThisPeriod { get; set; }
    public int CompletedASINsThisPeriod { get; set; }
    public int TotalCompletedASINs { get; set; }
    public double CompletionPercentage { get; set; }
    public string OverallStatus { get; set; } = string.Empty;
    public string PerformanceSummary { get; set; } = string.Empty;
}

public class ClientMetric
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double CurrentValue { get; set; }
    public double PreviousValue { get; set; }
    public double TargetValue { get; set; }
    public string Unit { get; set; } = string.Empty;
    public TrendDirection Trend { get; set; }
    public double PercentageChange { get; set; }
    public bool IsOnTarget { get; set; }
}

public class ClientAchievement
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime AchievementDate { get; set; }
    public string Impact { get; set; } = string.Empty;
    public List<string> AffectedASINs { get; set; } = new();
}

public class ClientIssue
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueSeverity Severity { get; set; }
    public DateTime IdentifiedDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ResolutionPlan { get; set; } = string.Empty;
    public DateTime? ExpectedResolution { get; set; }
}

public enum IssueSeverity
{
    Low,
    Medium,
    High,
    Critical
}

public class ClientForecast
{
    public DateTime NextMilestoneDate { get; set; }
    public int ExpectedCompletionsNextPeriod { get; set; }
    public DateTime? EstimatedProjectCompletion { get; set; }
    public double ExpectedCompletionPercentage { get; set; }
    public List<string> RiskFactors { get; set; } = new();
    public List<string> Opportunities { get; set; } = new();
}