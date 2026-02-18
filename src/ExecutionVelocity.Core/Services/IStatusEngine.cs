using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.Services;

public interface IStatusEngine
{
    Task UpdateASINStatusAsync(ASIN asin);
    Task UpdateClusterStatusAsync(Cluster cluster);
    Task UpdatePortfolioStatusAsync(Portfolio portfolio);
    Task<List<ASIN>> GetBlockedASINsAsync(string entityId, EntityType entityType);
    Task<List<ASIN>> GetOnTrackASINsAsync(string entityId, EntityType entityType);
    Task<List<ASIN>> GetDelayedASINsAsync(string entityId, EntityType entityType);
    Task<List<ASIN>> GetCompletedASINsAsync(string entityId, EntityType entityType);
    Task<ExecutionStatus> CalculateASINStatusAsync(ASIN asin);
    Task<ExecutionStatus> CalculateClusterStatusAsync(Cluster cluster);
    Task<ExecutionStatus> CalculatePortfolioStatusAsync(Portfolio portfolio);
}