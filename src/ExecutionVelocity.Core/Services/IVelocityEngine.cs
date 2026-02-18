using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.ValueObjects;
using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.Services;

public interface IVelocityEngine
{
    Task<VelocityMetrics> CalculatePortfolioVelocityAsync(string portfolioId, DateTime fromDate, DateTime toDate);
    Task<VelocityMetrics> CalculateClusterVelocityAsync(string clusterId, DateTime fromDate, DateTime toDate);
    Task<VelocityMetrics> CalculateASINVelocityAsync(string asinId, DateTime fromDate, DateTime toDate);
    Task<VelocityMetrics> CalculateWorkflowVelocityAsync(WorkflowType workflowType, string entityId, DateTime fromDate, DateTime toDate);
Task<List<VelocityMetrics>> CalculateVelocityTrendsAsync(string entityId, ExecutionVelocity.Core.Enums.EntityType entityType, TrendPeriod trendPeriod);
    Task<BurnUpData> GenerateBurnUpDataAsync(string entityId, ExecutionVelocity.Core.Enums.EntityType entityType, DateTime fromDate, DateTime toDate);
}