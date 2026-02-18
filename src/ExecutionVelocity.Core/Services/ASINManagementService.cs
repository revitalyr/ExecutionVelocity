using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Data;
using ExecutionVelocity.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExecutionVelocity.Core.Services;

public class ASINManagementService : IASINManagementService
{
    private readonly IServiceProvider _serviceProvider;

    public ASINManagementService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<List<ASIN>> GetAllASINsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.ASINs
            .Where(a => !a.IsArchived)
            .ToListAsync();
    }

    public async Task<ASIN?> GetASINByIdAsync(string asinId)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.ASINs
            .FirstOrDefaultAsync(a => a.Id == asinId && !a.IsArchived);
    }

    public async Task<List<ASIN>> GetASINsByClusterAsync(string clusterId)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.ASINs
            .Where(a => a.ClusterId == clusterId && !a.IsArchived)
            .ToListAsync();
    }

    public async Task<List<ASIN>> GetASINsByStatusAsync(ExecutionStatus status)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.ASINs
            .Where(a => a.Status == status && !a.IsArchived)
            .ToListAsync();
    }

    public async Task<List<ASIN>> GetASINsByWorkflowTypeAsync(WorkflowType workflowType)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asinIds = await context.WorkflowStatuses
            .Where(ws => ws.WorkflowType == workflowType)
            .Select(ws => ws.ASINId)
            .Distinct()
            .ToListAsync();

        return await context.ASINs
            .Where(a => asinIds.Contains(a.Id) && !a.IsArchived)
            .ToListAsync();
    }

    public async Task UpdateASINStatusAsync(string asinId, ExecutionStatus newStatus)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Id == asinId && !a.IsArchived);

        if (asin == null)
            throw new InvalidOperationException($"ASIN {asinId} not found");

        asin.UpdateStatus(newStatus);
        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINManagement,
            status: ExecutionStatus.InProgress,
            stage: 1,
            totalStages: 1,
            notes: $"Status updated to {newStatus}"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task ArchiveASINAsync(string asinId)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Id == asinId && !a.IsArchived);

        if (asin == null)
            throw new InvalidOperationException($"ASIN {asinId} not found");

        asin.Archive();
        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINManagement,
            status: ExecutionStatus.Done,
            stage: 1,
            totalStages: 1,
            notes: "ASIN archived"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task RestoreASINAsync(string asinId)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Id == asinId && a.IsArchived);

        if (asin == null)
            throw new InvalidOperationException($"ASIN {asinId} not found or not archived");

        asin.Restore();
        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINManagement,
            status: ExecutionStatus.Done,
            stage: 1,
            totalStages: 1,
            notes: "ASIN restored"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task<List<ASIN>> GetInactiveASINsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.ASINs
            .Where(a => a.Status == ExecutionStatus.Inactive && !a.IsArchived)
            .ToListAsync();
    }

    public async Task<List<ASIN>> GetASINsRequiringAttentionAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.ASINs
            .Where(a => (a.Status == ExecutionStatus.Error || a.Status == ExecutionStatus.Warning)
                     && !a.IsArchived)
            .ToListAsync();
    }

    public async Task GenerateASINReportAsync(string asinId, string reportType)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Id == asinId && !a.IsArchived);

        if (asin == null)
            throw new InvalidOperationException($"ASIN {asinId} not found");

        // In a real implementation, this would generate a report
        // For now, we'll just create a workflow status
        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINManagement,
            status: ExecutionStatus.Done,
            stage: 1,
            totalStages: 1,
            notes: $"Report {reportType} generated"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task<List<ASIN>> GetASINsByPerformanceMetricsAsync(decimal minConversionRate, decimal minClickThroughRate)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.ASINs
            .Where(a => a.ConversionRate >= minConversionRate
                     && a.ClickThroughRate >= minClickThroughRate
                     && !a.IsArchived)
            .ToListAsync();
    }
}