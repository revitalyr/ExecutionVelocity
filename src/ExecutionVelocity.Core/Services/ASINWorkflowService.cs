using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.ValueObjects;
using ExecutionVelocity.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExecutionVelocity.Core.Services;

public class ASINWorkflowService : IASINWorkflowService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IASINCreationService _asinCreationService;
    private readonly IASINMatchingService _asinMatchingService;
    private readonly IASINOptimizationService _asinOptimizationService;
    private readonly IASINManagementService _asinManagementService;

    public ASINWorkflowService(
        IServiceProvider serviceProvider,
        IASINCreationService asinCreationService,
        IASINMatchingService asinMatchingService,
        IASINOptimizationService asinOptimizationService,
        IASINManagementService asinManagementService)
    {
        _serviceProvider = serviceProvider;
        _asinCreationService = asinCreationService;
        _asinMatchingService = asinMatchingService;
        _asinOptimizationService = asinOptimizationService;
        _asinManagementService = asinManagementService;
    }

    public async Task ExecuteASINCreationWorkflowAsync(ASINCreationRequest request)
    {
        var workflowId = Guid.NewGuid().ToString();
        var workflowStatus = new WorkflowStatus(
            id: workflowId,
            asinId: null,
            workflowType: WorkflowType.ASINCreation,
            status: ExecutionStatus.InProgress,
            stage: 1,
            totalStages: 3,
            notes: "ASIN creation workflow started"
        );

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();
        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();

        try
        {
            var asin = await _asinCreationService.CreateASINWithFullDetailsAsync(
                request.GTIN,
                request.Title,
                request.Brand,
                request.Description,
                request.Condition,
                request.ImageUrls,
                request.Keywords
            );

            workflowStatus.UpdateStage(2, workflowStatus.TotalStages);
            workflowStatus.UpdateStatus(ExecutionStatus.InProgress, "ASIN created successfully");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();

            await _asinMatchingService.MatchASINByGTINAsync(request.GTIN);

            workflowStatus.UpdateStage(3, workflowStatus.TotalStages);
            workflowStatus.UpdateStatus(ExecutionStatus.Done, "ASIN matching completed");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            workflowStatus.UpdateStatus(ExecutionStatus.Error, $"Workflow failed: {ex.Message}");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();
            throw;
        }
    }

    public async Task ExecuteASINMatchingWorkflowAsync(string asinValue)
    {
        var workflowId = Guid.NewGuid().ToString();
        var workflowStatus = new WorkflowStatus(
            id: workflowId,
            asinId: null,
            workflowType: WorkflowType.ASINMatching,
            status: ExecutionStatus.InProgress,
            stage: 1,
            totalStages: 2,
            notes: "ASIN matching workflow started"
        );

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();
        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();

        try
        {
            var asin = await _asinMatchingService.MatchASINByGTINAsync(asinValue);

            workflowStatus.UpdateStage(2, workflowStatus.TotalStages);
            workflowStatus.UpdateStatus(ExecutionStatus.Done, "ASIN matched successfully");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            workflowStatus.UpdateStatus(ExecutionStatus.Error, $"Workflow failed: {ex.Message}");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();
            throw;
        }
    }

    public async Task ExecuteASINOptimizationWorkflowAsync(string asinValue)
    {
        var workflowId = Guid.NewGuid().ToString();
        var workflowStatus = new WorkflowStatus(
            id: workflowId,
            asinId: null,
            workflowType: WorkflowType.ASINOptimization,
            status: ExecutionStatus.InProgress,
            stage: 1,
            totalStages: 3,
            notes: "ASIN optimization workflow started"
        );

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();
        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();

        try
        {
            var asin = await _asinMatchingService.MatchASINByGTINAsync(asinValue);

            workflowStatus.UpdateStage(2, workflowStatus.TotalStages);
            workflowStatus.UpdateStatus(ExecutionStatus.InProgress, "ASIN matched successfully");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();

            if (asin == null)
                throw new InvalidOperationException($"ASIN {asinValue} not found for optimization");

            await _asinOptimizationService.OptimizeASINContentAsync(
                asinValue: asin.Value,
                title: asin.Title,
                description: asin.Description ?? string.Empty,
                bulletPoints: new List<string>(),
                searchTerms: new List<string>()
            );

            workflowStatus.UpdateStage(3, workflowStatus.TotalStages);
            workflowStatus.UpdateStatus(ExecutionStatus.Done, "ASIN optimization completed");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            workflowStatus.UpdateStatus(ExecutionStatus.Error, $"Workflow failed: {ex.Message}");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();
            throw;
        }
    }

    public async Task ExecuteASINManagementWorkflowAsync(string asinId)
    {
        var workflowId = Guid.NewGuid().ToString();
        var workflowStatus = new WorkflowStatus(
            id: workflowId,
            asinId: asinId,
            workflowType: WorkflowType.ASINManagement,
            status: ExecutionStatus.InProgress,
            stage: 1,
            totalStages: 2,
            notes: "ASIN management workflow started"
        );

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();
        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();

        try
        {
            var asin = await _asinManagementService.GetASINByIdAsync(asinId);

            workflowStatus.UpdateStage(2, workflowStatus.TotalStages);
            workflowStatus.UpdateStatus(ExecutionStatus.Done, "ASIN management completed");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            workflowStatus.UpdateStatus(ExecutionStatus.Error, $"Workflow failed: {ex.Message}");
            context.WorkflowStatuses.Update(workflowStatus);
            await context.SaveChangesAsync();
            throw;
        }
    }

    public async Task<List<WorkflowStatus>> GetWorkflowStatusesAsync(string asinId)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.WorkflowStatuses
            .Where(ws => ws.ASINId == asinId)
            .OrderByDescending(ws => ws.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<WorkflowStatus>> GetWorkflowStatusesByTypeAsync(WorkflowType workflowType)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.WorkflowStatuses
            .Where(ws => ws.WorkflowType == workflowType)
            .OrderByDescending(ws => ws.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<WorkflowStatus>> GetWorkflowStatusesByStatusAsync(ExecutionStatus status)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.WorkflowStatuses
            .Where(ws => ws.Status == status)
            .OrderByDescending(ws => ws.CreatedAt)
            .ToListAsync();
    }

    public async Task CancelWorkflowAsync(string workflowId)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var workflow = await context.WorkflowStatuses
            .FirstOrDefaultAsync(ws => ws.Id == workflowId);

        if (workflow == null)
            throw new InvalidOperationException($"Workflow {workflowId} not found");

        workflow.UpdateStatus(ExecutionStatus.Canceled);
        context.WorkflowStatuses.Update(workflow);
        await context.SaveChangesAsync();
    }

    public async Task ResumeWorkflowAsync(string workflowId)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var workflow = await context.WorkflowStatuses
            .FirstOrDefaultAsync(ws => ws.Id == workflowId);

        if (workflow == null)
            throw new InvalidOperationException($"Workflow {workflowId} not found");

        workflow.UpdateStatus(ExecutionStatus.InProgress);
        context.WorkflowStatuses.Update(workflow);
        await context.SaveChangesAsync();
    }

    public async Task<List<WorkflowStatus>> GetFailedWorkflowsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.WorkflowStatuses
            .Where(ws => ws.Status == ExecutionStatus.Error)
            .OrderByDescending(ws => ws.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<WorkflowStatus>> GetPendingWorkflowsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.WorkflowStatuses
            .Where(ws => ws.Status == ExecutionStatus.Pending)
            .OrderByDescending(ws => ws.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<WorkflowStatus>> GetCompletedWorkflowsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.WorkflowStatuses
            .Where(ws => ws.Status == ExecutionStatus.Done)
            .OrderByDescending(ws => ws.CreatedAt)
            .ToListAsync();
    }

    public async Task GenerateWorkflowReportAsync(string workflowId, string reportType)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var workflow = await context.WorkflowStatuses
            .FirstOrDefaultAsync(ws => ws.Id == workflowId);

        if (workflow == null)
            throw new InvalidOperationException($"Workflow {workflowId} not found");

        // In a real implementation, this would generate a report
        // For now, we'll just create a workflow status
        var reportStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: workflow.ASINId,
            workflowType: WorkflowType.ASINManagement,
            status: ExecutionStatus.Done,
            stage: 1,
            totalStages: 1,
            notes: $"Report {reportType} generated for workflow {workflowId}"
        );

        context.WorkflowStatuses.Add(reportStatus);
        await context.SaveChangesAsync();
    }
}