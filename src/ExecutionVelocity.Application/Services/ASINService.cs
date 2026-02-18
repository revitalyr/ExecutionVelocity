using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Services;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.ValueObjects;
using ExecutionVelocity.Core;

namespace ExecutionVelocity.Application.Services;

public class ASINService
{
    private readonly IASINCreationService _asinCreationService;
    private readonly IASINMatchingService _asinMatchingService;
    private readonly IASINOptimizationService _asinOptimizationService;
    private readonly IASINManagementService _asinManagementService;
    private readonly IASINWorkflowService _asinWorkflowService;

    public ASINService(
        IASINCreationService asinCreationService,
        IASINMatchingService asinMatchingService,
        IASINOptimizationService asinOptimizationService,
        IASINManagementService asinManagementService,
        IASINWorkflowService asinWorkflowService)
    {
        _asinCreationService = asinCreationService;
        _asinMatchingService = asinMatchingService;
        _asinOptimizationService = asinOptimizationService;
        _asinManagementService = asinManagementService;
        _asinWorkflowService = asinWorkflowService;
    }

public async Task<ASIN> CreateASINAsync(ASINCreationRequest request)
{
    var asin = await _asinCreationService.CreateASINAsync(
        request.GTIN,
        request.Title,
        request.Brand,
        request.Description,
        request.Condition
    );
    return asin ?? throw new InvalidOperationException("Failed to create ASIN");
}

    public async Task<ASIN?> MatchASINByGTINAsync(string gtin)
    {
        return await _asinMatchingService.MatchASINByGTINAsync(gtin);
    }

    public async Task OptimizeASINContentAsync(string asinValue, string title, string description, List<string> bulletPoints, List<string> searchTerms)
    {
        await _asinOptimizationService.OptimizeASINContentAsync(asinValue, title, description, bulletPoints, searchTerms);
    }

    public async Task UpdateASINStatusAsync(string asinId, ExecutionStatus newStatus)
    {
        await _asinManagementService.UpdateASINStatusAsync(asinId, newStatus);
    }

    public async Task ArchiveASINAsync(string asinId)
    {
        await _asinManagementService.ArchiveASINAsync(asinId);
    }

    public async Task RestoreASINAsync(string asinId)
    {
        await _asinManagementService.RestoreASINAsync(asinId);
    }

    public async Task ExecuteCreationWorkflowAsync(ASINCreationRequest request)
    {
        await _asinWorkflowService.ExecuteASINCreationWorkflowAsync(request);
    }

    public async Task ExecuteMatchingWorkflowAsync(string asinValue)
    {
        await _asinWorkflowService.ExecuteASINMatchingWorkflowAsync(asinValue);
    }

    public async Task ExecuteOptimizationWorkflowAsync(string asinValue)
    {
        await _asinWorkflowService.ExecuteASINOptimizationWorkflowAsync(asinValue);
    }

    public async Task ExecuteManagementWorkflowAsync(string asinId)
    {
        await _asinWorkflowService.ExecuteASINManagementWorkflowAsync(asinId);
    }

    public async Task<List<WorkflowStatus>> GetWorkflowStatusesAsync(string asinId)
    {
        return await _asinWorkflowService.GetWorkflowStatusesAsync(asinId);
    }

    public async Task<List<WorkflowStatus>> GetFailedWorkflowsAsync()
    {
        return await _asinWorkflowService.GetFailedWorkflowsAsync();
    }

    public async Task<List<WorkflowStatus>> GetPendingWorkflowsAsync()
    {
        return await _asinWorkflowService.GetPendingWorkflowsAsync();
    }

    public async Task<List<WorkflowStatus>> GetCompletedWorkflowsAsync()
    {
        return await _asinWorkflowService.GetCompletedWorkflowsAsync();
    }

    public async Task CancelWorkflowAsync(string workflowId)
    {
        await _asinWorkflowService.CancelWorkflowAsync(workflowId);
    }

    public async Task ResumeWorkflowAsync(string workflowId)
    {
        await _asinWorkflowService.ResumeWorkflowAsync(workflowId);
    }

    public async Task GenerateWorkflowReportAsync(string workflowId, string reportType)
    {
        await _asinWorkflowService.GenerateWorkflowReportAsync(workflowId, reportType);
    }
}