using System.Collections.Generic;

namespace ExecutionVelocity.Core.ValueObjects;

public class ASINCreationRequest
{
    public string GTIN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;
    public List<string> ImageUrls { get; set; } = new List<string>();
    public List<string> Keywords { get; set; } = new List<string>();
}
