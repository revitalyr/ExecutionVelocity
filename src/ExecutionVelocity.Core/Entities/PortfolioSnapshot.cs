namespace ExecutionVelocity.Core.Entities;

public class PortfolioSnapshot : Snapshot
{
    public string PortfolioId { get; private set; } = string.Empty;
    public string PortfolioName { get; private set; } = string.Empty;
    public int TotalClusters { get; private set; }
    public int CompletedClusters { get; private set; }
    public List<string> TopPerformingClusters { get; private set; } = new();
    public List<string> BottleneckClusters { get; private set; } = new();

    // Navigation properties
    public Portfolio? Portfolio { get; private set; }

    public PortfolioSnapshot(string id, string portfolioId, string portfolioName, DateTime snapshotDate)
        : base(id, portfolioId, portfolioName, snapshotDate)
    {
        PortfolioId = portfolioId;
        PortfolioName = portfolioName;
    }

    public void UpdateClusterMetrics(int totalClusters, int completedClusters, List<string> topPerformingClusters, List<string> bottleneckClusters)
    {
        TotalClusters = totalClusters;
        CompletedClusters = completedClusters;
        TopPerformingClusters = topPerformingClusters;
        BottleneckClusters = bottleneckClusters;
    }
}