namespace ExecutionVelocity.Core.Entities;

public class Portfolio
{
    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation properties
    public ICollection<Cluster> Clusters { get; private set; } = new List<Cluster>();

    public Portfolio(string id, string name)
    {
        Id = id;
        Name = name;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateName(string name)
    {
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public int GetClusterCount()
    {
        return Clusters.Count;
    }

    public int GetASINCount()
    {
        return Clusters.Sum(c => c.GetASINCount());
    }

    public int GetCompletedASINCount()
    {
        return Clusters.Sum(c => c.GetCompletedASINCount());
    }

    public int GetBlockedASINCount()
    {
        return Clusters.Sum(c => c.GetBlockedASINCount());
    }

    public void AddCluster(Cluster cluster)
    {
        Clusters.Add(cluster);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveCluster(Cluster cluster)
    {
        Clusters.Remove(cluster);
        UpdatedAt = DateTime.UtcNow;
    }
}