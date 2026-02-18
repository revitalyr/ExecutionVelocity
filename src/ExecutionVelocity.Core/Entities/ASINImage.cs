namespace ExecutionVelocity.Core.Entities;

public class ASINImage
{
    public string Id { get; private set; } = string.Empty;
    public string ASINId { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public int Order { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation properties
    public ASIN? ASIN { get; private set; }

    public ASINImage(string id, string asinId, string url, int order)
    {
        Id = id;
        ASINId = asinId;
        Url = url;
        Order = order;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUrl(string url)
    {
        Url = url;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateOrder(int order)
    {
        Order = order;
        UpdatedAt = DateTime.UtcNow;
    }
}