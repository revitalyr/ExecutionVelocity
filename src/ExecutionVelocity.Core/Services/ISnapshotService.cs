using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.ValueObjects;

namespace ExecutionVelocity.Core.Services;

public interface ISnapshotService
{
    Task<ASINSnapshot> CreateASINSnapshotAsync(ASIN asin, DateTime snapshotDate);
    Task<ClusterSnapshot> CreateClusterSnapshotAsync(Cluster cluster, DateTime snapshotDate);
    Task<PortfolioSnapshot> CreatePortfolioSnapshotAsync(Portfolio portfolio, DateTime snapshotDate);
    Task<List<ASINSnapshot>> CreateASINSnapshotsAsync(IEnumerable<ASIN> asins, DateTime snapshotDate);
    Task<List<ClusterSnapshot>> CreateClusterSnapshotsAsync(IEnumerable<Cluster> clusters, DateTime snapshotDate);
    Task<List<PortfolioSnapshot>> CreatePortfolioSnapshotsAsync(IEnumerable<Portfolio> portfolios, DateTime snapshotDate);
    Task<IEnumerable<ASINSnapshot>> GetASINSnapshotsAsync(string asinId, DateTime fromDate, DateTime toDate);
    Task<IEnumerable<ClusterSnapshot>> GetClusterSnapshotsAsync(string clusterId, DateTime fromDate, DateTime toDate);
    Task<IEnumerable<PortfolioSnapshot>> GetPortfolioSnapshotsAsync(string portfolioId, DateTime fromDate, DateTime toDate);
    Task<SnapshotComparison> CompareSnapshotsAsync<T>(T current, T previous) where T : Snapshot;
}
