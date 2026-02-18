using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.ValueObjects;

public enum BottleneckType
{
    ResourceConstraint,
    ProcessInefficiency,
    DependencyBlockage,
    SkillGap,
    TechnicalIssue,
    ExternalBlockage
}

public enum BottleneckSeverity
{
    Low,
    Medium,
    High,
    Critical
}

public class BottleneckAnalysis
{
    public string EntityId { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public DateTime AnalysisDate { get; set; }
    public bool HasBottlenecks { get; set; }
    public List<Bottleneck> Bottlenecks { get; set; } = new();
    public BottleneckSummary Summary { get; set; } = new();
    public List<string> Insights { get; set; } = new();
}

public class Bottleneck
{
    public string Id { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public WorkflowType? WorkflowType { get; set; }
    public BottleneckType Type { get; set; }
    public BottleneckSeverity Severity { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Impact { get; set; } = string.Empty;
    public DateTime DetectedDate { get; set; }
    public TimeSpan Duration { get; set; }
}

public class BottleneckSummary
{
    public int TotalBottlenecks { get; set; }
    public int HighBottlenecks { get; set; }
    public int LowBottlenecks { get; set; }
    public WorkflowType? PrimaryBottleneckWorkflow { get; set; }
    public BottleneckType MostCommonType { get; set; }
    public double OverallImpactScore { get; set; }
    public TimeSpan AverageResolutionTime { get; set; }
}

public class BottleneckAlert
{
    public string Id { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public WorkflowType? WorkflowType { get; set; }
    public BottleneckType Type { get; set; }
    public BottleneckSeverity Severity { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public bool IsAcknowledged { get; set; }
    public DateTime? AcknowledgedDate { get; set; }
    public string? AcknowledgedBy { get; set; }
    public Dictionary<string, object> Context { get; set; } = new();
}

public class BottleneckPrediction
{
    public string EntityId { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public DateTime PredictionDate { get; set; }
    public DateTime LookaheadDate { get; set; }
    public double Probability { get; set; }
    public DateTime ExpectedDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public List<string> Indicators { get; set; } = new();
}

public class BottleneckRecommendation
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RecommendationType Type { get; set; }
    public RecommendationPriority Priority { get; set; }
    public string TargetEntityId { get; set; } = string.Empty;
    public WorkflowType? TargetWorkflow { get; set; }
    public List<string> Actions { get; set; } = new();
    public Dictionary<string, object> ExpectedImpact { get; set; } = new();
    public TimeSpan EstimatedEffort { get; set; }
    public List<string> Prerequisites { get; set; } = new();
}

public enum RecommendationType
{
    ProcessImprovement,
    ResourceReallocation,
    WorkflowOptimization,
    ToolEnhancement,
    Training
}

public enum RecommendationPriority
{
    Low,
    Medium,
    High,
    Critical
}
