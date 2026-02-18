namespace ExecutionVelocity.Core.Entities;

public class ASINKeyword
{
    public string Id { get; private set; } = string.Empty;
    public string ASINId { get; private set; } = string.Empty;
    public string Keyword { get; private set; } = string.Empty;
    public int SearchVolume { get; private set; }
    public int Competition { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation properties
    public ASIN? ASIN { get; private set; }

    public ASINKeyword(string id, string asinId, string keyword, int searchVolume, int competition)
    {
        Id = id;
        ASINId = asinId;
        Keyword = keyword;
        SearchVolume = searchVolume;
        Competition = competition;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateKeyword(string keyword)
    {
        Keyword = keyword;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateMetrics(int searchVolume, int competition)
    {
        SearchVolume = searchVolume;
        Competition = competition;
        UpdatedAt = DateTime.UtcNow;
    }
}