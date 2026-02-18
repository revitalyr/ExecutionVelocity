using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.ValueObjects;

namespace ExecutionVelocity.Core.Services;

public interface IASINWorkflowService
{
    Task ExecuteASINCreationWorkflowAsync(ASINCreationRequest request);
    Task ExecuteASINMatchingWorkflowAsync(string asinValue);
    Task ExecuteASINOptimizationWorkflowAsync(string asinValue);
    Task ExecuteASINManagementWorkflowAsync(string asinId);
    Task<List<WorkflowStatus>> GetWorkflowStatusesAsync(string asinId);
    Task<List<WorkflowStatus>> GetWorkflowStatusesByTypeAsync(WorkflowType workflowType);
    Task<List<WorkflowStatus>> GetWorkflowStatusesByStatusAsync(ExecutionStatus status);
    Task CancelWorkflowAsync(string workflowId);
    Task ResumeWorkflowAsync(string workflowId);
    Task<List<WorkflowStatus>> GetFailedWorkflowsAsync();
    Task<List<WorkflowStatus>> GetPendingWorkflowsAsync();
    Task<List<WorkflowStatus>> GetCompletedWorkflowsAsync();
    Task GenerateWorkflowReportAsync(string workflowId, string reportType);
}