using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.ValueObjects;

namespace ExecutionVelocity.Core.Services;

public interface IBottleneckDetector
{
    Task<List<BottleneckAlert>> GetActiveBottlenecksAsync(string entityId, EntityType entityType);
    Task<BottleneckAnalysis> AnalyzeASINBottlenecksAsync(ASIN asin);
    Task<BottleneckAnalysis> AnalyzeClusterBottlenecksAsync(Cluster cluster);
    Task<BottleneckAnalysis> AnalyzePortfolioBottlenecksAsync(Portfolio portfolio);
    Task<List<BottleneckPrediction>> PredictBottlenecksAsync(string entityId, EntityType entityType, DateTime lookaheadDate);
    Task<List<BottleneckRecommendation>> GenerateRecommendationsAsync(BottleneckAnalysis analysis);
}