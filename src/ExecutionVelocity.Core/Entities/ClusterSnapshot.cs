namespace ExecutionVelocity.Core.Entities;

public class ClusterSnapshot : Snapshot
{
    public string ClusterId { get; private set; } = string.Empty;
    public string ClusterName { get; private set; } = string.Empty;
    public string BottleneckWorkflow { get; private set; } = string.Empty;
    public List<string> BottleneckASINs { get; private set; } = new();

    // Navigation properties
    public Cluster? Cluster { get; private set; }

    public ClusterSnapshot(string id, string clusterId, string clusterName, DateTime snapshotDate)
        : base(id, clusterId, clusterName, snapshotDate)
    {
        ClusterId = clusterId;
        ClusterName = clusterName;
    }

    public void UpdateBottleneckInfo(string bottleneckWorkflow, List<string> bottleneckASINs)
    {
        BottleneckWorkflow = bottleneckWorkflow;
        BottleneckASINs = bottleneckASINs;
    }
}