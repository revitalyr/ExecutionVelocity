using ExecutionVelocity.Core.DTOs;

namespace ExecutionVelocity.Application.Services;

public interface IReportingService
{
    Task<ExecutiveReportDTO> GenerateExecutiveReportAsync(string portfolioId, DateTime? reportDate = null);
    Task<ClusterReportDTO> GenerateClusterReportAsync(string clusterId, DateTime? reportDate = null);
    Task<ASINReportDTO> GenerateASINReportAsync(string asinId, DateTime? reportDate = null);
    Task<ClientReportDTO> GenerateClientReportAsync(string portfolioId, string clientName, DateTime periodStart, DateTime periodEnd);
    Task<byte[]> ExportReportToPDFAsync<T>(T report) where T : class;
    Task<byte[]> ExportReportToExcelAsync<T>(T report) where T : class;
    Task<List<ReportSummary>> GetAvailableReportsAsync(string portfolioId);
    Task<ReportMetadata> GetReportMetadataAsync(string reportId);
}

public class ReportSummary
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public DateTime GeneratedDate { get; set; }
    public DateTime ReportDate { get; set; }
    public string GeneratedBy { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string Format { get; set; } = string.Empty;
}

public class ReportMetadata
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public DateTime GeneratedDate { get; set; }
    public DateTime ReportDate { get; set; }
    public string GeneratedBy { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public long FileSize { get; set; }
    public string Format { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public bool IsScheduled { get; set; }
    public string? Schedule { get; set; }
}
