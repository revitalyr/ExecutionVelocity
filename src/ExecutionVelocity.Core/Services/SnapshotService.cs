using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.ValueObjects;
using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.Services;

public class SnapshotService : ISnapshotService
{
    public async Task<ASINSnapshot> CreateASINSnapshotAsync(ASIN asin, DateTime snapshotDate)
    {
        var snapshot = new ASINSnapshot(
            Guid.NewGuid().ToString(),
            asin.Id,
            asin.Value,
            asin.Title,
            asin.ClusterId,
            asin.PortfolioId,
            snapshotDate
        );

        snapshot.UpdateMetrics(
            asin.WorkflowStatuses.Count,
            asin.WorkflowStatuses.Count(ws => ws.IsComplete()),
            asin.WorkflowStatuses.Count(ws => ws.IsBlocked()),
            asin.WorkflowStatuses.Average(ws => ws.GetProgressPercentage()),
            0.0,
            TimeSpan.Zero
        );

        snapshot.UpdateWorkflowProgress(
            asin.WorkflowStatuses.Count(ws => ws.IsComplete()),
            asin.WorkflowStatuses.Count,
            asin.WorkflowStatuses.Select(ws => ws.WorkflowType.ToString()).ToList()
        );

        return await Task.FromResult(snapshot);
    }

    public async Task<ClusterSnapshot> CreateClusterSnapshotAsync(Cluster cluster, DateTime snapshotDate)
    {
        var snapshot = new ClusterSnapshot(
            Guid.NewGuid().ToString(),
            cluster.Id,
            cluster.Name,
            snapshotDate
        );

        snapshot.UpdateMetrics(
            cluster.GetASINCount(),
            cluster.GetCompletedASINCount(),
            cluster.GetBlockedASINCount(),
            cluster.GetASINCount() > 0 ? (double)cluster.GetCompletedASINCount() / cluster.GetASINCount() * 100 : 0,
            0.0,
            TimeSpan.Zero
        );

        snapshot.UpdateBottleneckInfo(
            cluster.ASINs.FirstOrDefault(a => a.IsBlocked())?.WorkflowStatuses.FirstOrDefault(ws => ws.IsBlocked())?.WorkflowType.ToString() ?? string.Empty,
            cluster.ASINs.Where(a => a.IsBlocked()).Select(a => a.Id).ToList()
        );

        return await Task.FromResult(snapshot);
    }

    public async Task<PortfolioSnapshot> CreatePortfolioSnapshotAsync(Portfolio portfolio, DateTime snapshotDate)
    {
        var snapshot = new PortfolioSnapshot(
            Guid.NewGuid().ToString(),
            portfolio.Id,
            portfolio.Name,
            snapshotDate
        );

        snapshot.UpdateMetrics(
            portfolio.GetASINCount(),
            portfolio.GetCompletedASINCount(),
            portfolio.GetBlockedASINCount(),
            portfolio.GetASINCount() > 0 ? (double)portfolio.GetCompletedASINCount() / portfolio.GetASINCount() * 100 : 0,
            0.0,
            TimeSpan.Zero
        );

        snapshot.UpdateClusterMetrics(
            portfolio.GetClusterCount(),
            portfolio.Clusters.Count(c => c.GetASINCount() == c.GetCompletedASINCount()),
            portfolio.Clusters.Where(c => c.GetASINCount() > 0 && (double)c.GetCompletedASINCount() / c.GetASINCount() * 100 > 80).Select(c => c.Name).ToList(),
            portfolio.Clusters.Where(c => c.GetBlockedASINCount() > 0).Select(c => c.Name).ToList()
        );

        return await Task.FromResult(snapshot);
    }

    public async Task<List<ASINSnapshot>> CreateASINSnapshotsAsync(IEnumerable<ASIN> asins, DateTime snapshotDate)
    {
        var snapshots = new List<ASINSnapshot>();
        foreach (var asin in asins)
        {
            snapshots.Add(await CreateASINSnapshotAsync(asin, snapshotDate));
        }
        return snapshots;
    }

    public async Task<List<ClusterSnapshot>> CreateClusterSnapshotsAsync(IEnumerable<Cluster> clusters, DateTime snapshotDate)
    {
        var snapshots = new List<ClusterSnapshot>();
        foreach (var cluster in clusters)
        {
            snapshots.Add(await CreateClusterSnapshotAsync(cluster, snapshotDate));
        }
        return snapshots;
    }

    public async Task<List<PortfolioSnapshot>> CreatePortfolioSnapshotsAsync(IEnumerable<Portfolio> portfolios, DateTime snapshotDate)
    {
        var snapshots = new List<PortfolioSnapshot>();
        foreach (var portfolio in portfolios)
        {
            snapshots.Add(await CreatePortfolioSnapshotAsync(portfolio, snapshotDate));
        }
        return snapshots;
    }

    public async Task<IEnumerable<ASINSnapshot>> GetASINSnapshotsAsync(string asinId, DateTime fromDate, DateTime toDate)
    {
        // In a real implementation, this would query a database
        await Task.Delay(10);
        return new List<ASINSnapshot>();
    }

    public async Task<IEnumerable<ClusterSnapshot>> GetClusterSnapshotsAsync(string clusterId, DateTime fromDate, DateTime toDate)
    {
        // In a real implementation, this would query a database
        await Task.Delay(10);
        return new List<ClusterSnapshot>();
    }

    public async Task<IEnumerable<PortfolioSnapshot>> GetPortfolioSnapshotsAsync(string portfolioId, DateTime fromDate, DateTime toDate)
    {
        // In a real implementation, this would query a database
        await Task.Delay(10);
        return new List<PortfolioSnapshot>();
    }

    public async Task<SnapshotComparison> CompareSnapshotsAsync<T>(T current, T previous) where T : Snapshot
    {
        var comparison = new SnapshotComparison
        {
            EntityId = current.EntityId,
            EntityName = current.EntityName,
            ComparisonDate = current.SnapshotDate,
            PreviousDate = previous.SnapshotDate,
            TotalASINs = current.TotalASINs - previous.TotalASINs,
            CompletedASINs = current.CompletedASINs - previous.CompletedASINs,
            BlockedASINs = current.BlockedASINs - previous.BlockedASINs,
            CompletionPercentage = current.CompletionPercentage - previous.CompletionPercentage,
            Velocity = current.Velocity - previous.Velocity,
            AverageCycleTime = current.AverageCycleTime - previous.AverageCycleTime,
            NewASINs = 0, // Would need actual implementation
            RemovedASINs = 0, // Would need actual implementation
            ChangedASINs = 0 // Would need actual implementation
        };

        return await Task.FromResult(comparison);
    }
}