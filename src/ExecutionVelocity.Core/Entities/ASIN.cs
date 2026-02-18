using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.Entities;

public class ASIN
{
    public string Id { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string ClusterId { get; private set; } = string.Empty;
    public string PortfolioId { get; private set; } = string.Empty;
public string Title { get; private set; } = string.Empty;
public string? Brand { get; private set; }
public string? Description { get; private set; }
public string? GTIN { get; private set; }
public string? Condition { get; private set; }
public decimal? Price { get; private set; }
public int? Quantity { get; private set; }
public bool IsActive { get; private set; } = true;
public bool IsSuppressed { get; private set; } = false;
public bool IsArchived { get; private set; } = false;
public ExecutionStatus Status { get; private set; } = ExecutionStatus.NotStarted;
public DateTime CreatedAt { get; private set; }
public DateTime UpdatedAt { get; private set; }
public DateTime? LastInventoryCheck { get; private set; }
public DateTime? LastPerformanceCheck { get; private set; }
public decimal ConversionRate { get; private set; } = 0.0m;
public decimal ClickThroughRate { get; private set; } = 0.0m;

    // Navigation properties
    public Cluster? Cluster { get; private set; }
    public Portfolio? Portfolio { get; private set; }
public ICollection<WorkflowStatus> WorkflowStatuses { get; private set; } = new List<WorkflowStatus>();
    public ICollection<ASINImage> Images { get; private set; } = new List<ASINImage>();
    public ICollection<ASINKeyword> Keywords { get; private set; } = new List<ASINKeyword>();

    public ASIN(string id, string value, string clusterId, string portfolioId, string title)
    {
        Id = id;
        Value = value;
        ClusterId = clusterId;
        PortfolioId = portfolioId;
        Title = title;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateTitle(string title)
    {
        Title = title;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCluster(string clusterId)
    {
        ClusterId = clusterId;
        UpdatedAt = DateTime.UtcNow;
    }

public void AddWorkflowStatus(WorkflowStatus workflowStatus)
    {
        WorkflowStatuses.Add(workflowStatus);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateProductDetails(string? brand, string? description, string? gtin, string? condition, decimal? price, int? quantity)
    {
        Brand = brand;
        Description = description;
        GTIN = gtin;
        Condition = condition;
        Price = price;
        Quantity = quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetSuppressed(bool isSuppressed)
    {
        IsSuppressed = isSuppressed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(ExecutionStatus status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        IsArchived = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Restore()
    {
        IsArchived = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateInventoryCheck(DateTime checkDate)
    {
        LastInventoryCheck = checkDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePerformanceCheck(DateTime checkDate)
    {
        LastPerformanceCheck = checkDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddImage(ASINImage image)
    {
        Images.Add(image);
        UpdatedAt = DateTime.UtcNow;
    }

public void AddKeyword(ASINKeyword keyword)
    {
        Keywords.Add(keyword);
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsComplete()
    {
        return WorkflowStatuses.All(ws => ws.IsComplete());
    }

    public bool IsBlocked()
    {
        return WorkflowStatuses.Any(ws => ws.IsBlocked());
    }
}
