using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;

namespace ExecutionVelocity.Core.Services;

public interface IASINManagementService
{
    Task<List<ASIN>> GetAllASINsAsync();
    Task<ASIN?> GetASINByIdAsync(string asinId);
    Task<List<ASIN>> GetASINsByClusterAsync(string clusterId);
    Task<List<ASIN>> GetASINsByStatusAsync(ExecutionStatus status);
    Task<List<ASIN>> GetASINsByWorkflowTypeAsync(WorkflowType workflowType);
    Task UpdateASINStatusAsync(string asinId, ExecutionStatus newStatus);
    Task ArchiveASINAsync(string asinId);
    Task RestoreASINAsync(string asinId);
    Task<List<ASIN>> GetInactiveASINsAsync();
    Task<List<ASIN>> GetASINsRequiringAttentionAsync();
    Task GenerateASINReportAsync(string asinId, string reportType);
    Task<List<ASIN>> GetASINsByPerformanceMetricsAsync(decimal minConversionRate, decimal minClickThroughRate);
}