using ExecutionVelocity.Core.Data;
using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExecutionVelocity.Core.Services;

public class ASINMatchingService : IASINMatchingService
{
    private readonly IServiceProvider _serviceProvider;

    public ASINMatchingService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<ASIN?> MatchASINByGTINAsync(string gtin)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.GTIN == gtin);

        if (asin != null)
        {
            var workflowStatus = new WorkflowStatus(
                id: Guid.NewGuid().ToString(),
                asinId: asin.Id,
                workflowType: WorkflowType.ASINMatching,
                status: ExecutionStatus.InProgress,
                stage: 1,
                totalStages: 2,
                notes: "ASIN matched by GTIN"
            );

            context.WorkflowStatuses.Add(workflowStatus);
            await context.SaveChangesAsync();
        }

        return asin;
    }

    public async Task<ASIN?> MatchASINByTitleAsync(string title)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

        if (asin != null)
        {
            var workflowStatus = new WorkflowStatus(
                id: Guid.NewGuid().ToString(),
                asinId: asin.Id,
                workflowType: WorkflowType.ASINMatching,
                status: ExecutionStatus.InProgress,
                stage: 1,
                totalStages: 2,
                notes: "ASIN matched by title"
            );

            context.WorkflowStatuses.Add(workflowStatus);
            await context.SaveChangesAsync();
        }

        return asin;
    }

    public async Task<ASIN?> MatchASINByBrandAndTitleAsync(string brand, string title)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => (a.Brand != null && a.Brand.Contains(brand, StringComparison.OrdinalIgnoreCase))
                                   && a.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

        if (asin != null)
        {
            var workflowStatus = new WorkflowStatus(
                id: Guid.NewGuid().ToString(),
                asinId: asin.Id,
                workflowType: WorkflowType.ASINMatching,
                status: ExecutionStatus.InProgress,
                stage: 1,
                totalStages: 2,
                notes: "ASIN matched by brand and title"
            );

            context.WorkflowStatuses.Add(workflowStatus);
            await context.SaveChangesAsync();
        }

        return asin;
    }

    public async Task<List<ASIN>> SearchASINsAsync(string searchTerm)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asins = await context.ASINs
            .Where(a => a.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                     || (a.Brand != null && a.Brand.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                     || (a.GTIN != null && a.GTIN.Contains(searchTerm)))
            .ToListAsync();

        foreach (var asin in asins)
        {
            var workflowStatus = new WorkflowStatus(
                id: Guid.NewGuid().ToString(),
                asinId: asin.Id,
                workflowType: WorkflowType.ASINMatching,
                status: ExecutionStatus.InProgress,
                stage: 1,
                totalStages: 2,
                notes: "ASIN found in search"
            );

            context.WorkflowStatuses.Add(workflowStatus);
        }

        await context.SaveChangesAsync();

        return asins;
    }

    public async Task<bool> ValidateASINMatchAsync(string gtin, string asinValue)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.GTIN == gtin && a.Value == asinValue);

        return asin != null;
    }

    public async Task<List<ASIN>> GetSimilarASINsAsync(string asinValue)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Value == asinValue);

        if (asin == null)
            return new List<ASIN>();

        var similarASINs = await context.ASINs
            .Where(a => a.Brand == asin.Brand
                     && a.Condition == asin.Condition
                     && a.Value != asinValue)
            .ToListAsync();

        return similarASINs;
    }

    public async Task<List<ASIN>> GetASINsByConditionAsync(string condition)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asins = await context.ASINs
            .Where(a => a.Condition == condition)
            .ToListAsync();

        return asins;
    }
}