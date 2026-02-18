namespace ExecutionVelocity.Core.Entities;

public class Cluster
{
    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string PortfolioId { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation properties
    public Portfolio? Portfolio { get; private set; }
    public ICollection<ASIN> ASINs { get; private set; } = new List<ASIN>();

    public Cluster(string id, string name, string portfolioId)
    {
        Id = id;
        Name = name;
        PortfolioId = portfolioId;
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

    public int GetASINCount()
    {
        return ASINs.Count;
    }

    public int GetCompletedASINCount()
    {
        return ASINs.Count(a => a.IsComplete());
    }

    public int GetBlockedASINCount()
    {
        return ASINs.Count(a => a.IsBlocked());
    }

    public void AddASIN(ASIN asin)
    {
        ASINs.Add(asin);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveASIN(ASIN asin)
    {
        ASINs.Remove(asin);
        UpdatedAt = DateTime.UtcNow;
    }
}