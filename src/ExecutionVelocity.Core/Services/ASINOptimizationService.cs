using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Data;
using ExecutionVelocity.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExecutionVelocity.Core.Services;

public class ASINOptimizationService : IASINOptimizationService
{
    private readonly IServiceProvider _serviceProvider;

    public ASINOptimizationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task OptimizeASINContentAsync(string asinValue, string title, string description, List<string> bulletPoints, List<string> searchTerms)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Value == asinValue);

        if (asin == null)
            throw new InvalidOperationException($"ASIN {asinValue} not found");

        asin.UpdateTitle(title);
        asin.UpdateDescription(description);

        foreach (var keyword in searchTerms)
        {
            var asinKeyword = new ASINKeyword(
                id: Guid.NewGuid().ToString(),
                asinId: asin.Id,
                keyword: keyword,
                searchVolume: 0,
                competition: 0
            );
            asin.AddKeyword(asinKeyword);
        }

        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINOptimization,
            status: ExecutionStatus.InProgress,
            stage: 1,
            totalStages: 3,
            notes: "ASIN content optimization initiated"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task AddAPlusContentAsync(string asinValue, string content)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Value == asinValue);

        if (asin == null)
            throw new InvalidOperationException($"ASIN {asinValue} not found");

        // In a real implementation, this would add A+ content to the ASIN
        // For now, we'll just update the description as a placeholder
        asin.UpdateDescription((asin.Description ?? "") + $"\n\nA+ Content:\n{content}");

        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINOptimization,
            status: ExecutionStatus.InProgress,
            stage: 2,
            totalStages: 3,
            notes: "A+ content added"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task OptimizeImagesAsync(string asinValue, List<string> imageUrls)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Value == asinValue);

        if (asin == null)
            throw new InvalidOperationException($"ASIN {asinValue} not found");

        foreach (var (url, index) in imageUrls.Select((url, index) => (url, index)))
        {
            var image = new ASINImage(
                id: Guid.NewGuid().ToString(),
                asinId: asin.Id,
                url: url,
                order: index
            );
            asin.AddImage(image);
        }

        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINOptimization,
            status: ExecutionStatus.InProgress,
            stage: 3,
            totalStages: 3,
            notes: "Images optimized"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task CreateParentChildRelationshipAsync(string parentAsinValue, List<string> childAsinValues)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var parentAsin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Value == parentAsinValue);

        if (parentAsin == null)
            throw new InvalidOperationException($"Parent ASIN {parentAsinValue} not found");

        foreach (var childAsinValue in childAsinValues)
        {
            var childAsin = await context.ASINs
                .FirstOrDefaultAsync(a => a.Value == childAsinValue);

            if (childAsin != null)
            {
                childAsin.UpdateCluster(parentAsin.ClusterId);
                context.ASINs.Update(childAsin);
            }
        }

        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: parentAsin.Id,
            workflowType: WorkflowType.ASINOptimization,
            status: ExecutionStatus.Done,
            stage: 1,
            totalStages: 1,
            notes: "Parent-child relationship created"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task UpdateBackendSearchTermsAsync(string asinValue, List<string> searchTerms)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Value == asinValue);

        if (asin == null)
            throw new InvalidOperationException($"ASIN {asinValue} not found");

        foreach (var keyword in searchTerms)
        {
            var asinKeyword = new ASINKeyword(
                id: Guid.NewGuid().ToString(),
                asinId: asin.Id,
                keyword: keyword,
                searchVolume: 0,
                competition: 0
            );
            asin.AddKeyword(asinKeyword);
        }

        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINOptimization,
            status: ExecutionStatus.Done,
            stage: 1,
            totalStages: 1,
            notes: "Backend search terms updated"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();
    }

    public async Task<bool> ValidateOptimizationChangesAsync(string asinValue)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Value == asinValue);

        if (asin == null)
            return false;

        // Basic validation - check if required fields are populated
        return !string.IsNullOrEmpty(asin.Title)
            && !string.IsNullOrEmpty(asin.Description)
            && asin.Images.Any()
            && asin.Keywords.Any();
    }

    public async Task<List<string>> GetOptimizationRecommendationsAsync(string asinValue)
    {
        var recommendations = new List<string>();

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var asin = await context.ASINs
            .FirstOrDefaultAsync(a => a.Value == asinValue);

        if (asin == null)
            return recommendations;

        if (string.IsNullOrEmpty(asin.Title) || asin.Title.Length < 60)
            recommendations.Add("Title should be at least 60 characters long");

        if (string.IsNullOrEmpty(asin.Description) || asin.Description.Length < 200)
            recommendations.Add("Description should be at least 200 characters long");

        if (!asin.Images.Any() || asin.Images.Count < 5)
            recommendations.Add("Should have at least 5 high-quality images");

        if (!asin.Keywords.Any() || asin.Keywords.Count < 10)
            recommendations.Add("Should have at least 10 relevant keywords");

        return recommendations;
    }
}