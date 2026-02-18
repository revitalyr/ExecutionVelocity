using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.ValueObjects;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;

namespace ExecutionVelocity.Core.Services;

public class ASINCreationService : IASINCreationService
{
    private readonly IServiceProvider _serviceProvider;

    public ASINCreationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<ASIN> CreateASINAsync(string gtin, string title, string brand, string description, string condition)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        if (await CheckForDuplicateASINAsync(gtin))
            throw new InvalidOperationException($"ASIN with GTIN {gtin} already exists");

        var asin = new ASIN(
            id: Guid.NewGuid().ToString(),
            value: GenerateASINValue(),
            clusterId: string.Empty,
            portfolioId: string.Empty,
            title: title
        );

        asin.UpdateProductDetails(brand, description, gtin, condition, null, null);

        context.ASINs.Add(asin);
        await context.SaveChangesAsync();

        var workflowStatus = new WorkflowStatus(
            id: Guid.NewGuid().ToString(),
            asinId: asin.Id,
            workflowType: WorkflowType.ASINCreation,
            status: ExecutionStatus.InProgress,
            stage: 1,
            totalStages: 3,
            notes: "ASIN creation initiated"
        );

        context.WorkflowStatuses.Add(workflowStatus);
        await context.SaveChangesAsync();

        return asin;
    }

    public async Task<ASIN> CreateASINWithImagesAsync(string gtin, string title, string brand, string description, string condition, List<string> imageUrls)
    {
        var asin = await CreateASINAsync(gtin, title, brand, description, condition);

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

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();
        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        return asin;
    }

    public async Task<ASIN> CreateASINWithKeywordsAsync(string gtin, string title, string brand, string description, string condition, List<string> keywords)
    {
        var asin = await CreateASINAsync(gtin, title, brand, description, condition);

        foreach (var keyword in keywords)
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

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();
        context.ASINs.Update(asin);
        await context.SaveChangesAsync();

        return asin;
    }

    public async Task<ASIN> CreateASINWithFullDetailsAsync(string gtin, string title, string brand, string description, string condition, List<string> imageUrls, List<string> keywords)
    {
        var asin = await CreateASINWithImagesAsync(gtin, title, brand, description, condition, imageUrls);
        return await CreateASINWithKeywordsAsync(gtin, title, brand, description, condition, keywords);
    }

    public async Task<List<ASIN>> CreateASINsBulkAsync(List<ASINCreationRequest> requests)
    {
        var results = new List<ASIN>();

        foreach (var request in requests)
        {
            try
            {
                var asin = await CreateASINWithFullDetailsAsync(
                    gtin: request.GTIN,
                    title: request.Title,
                    brand: request.Brand,
                    description: request.Description,
                    condition: request.Condition,
                    imageUrls: request.ImageUrls,
                    keywords: request.Keywords
                );
                results.Add(asin);
            }
            catch
            {
                // Log error and continue with next request
            }
        }

        return results;
    }

    public async Task<ASIN?> SearchAndMatchASINAsync(string gtin)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var existingASIN = await context.ASINs
            .FirstOrDefaultAsync(a => a.GTIN == gtin);

        if (existingASIN != null)
        {
            var workflowStatus = new WorkflowStatus(
                id: Guid.NewGuid().ToString(),
                asinId: existingASIN.Id,
                workflowType: WorkflowType.ASINMatching,
                status: ExecutionStatus.InProgress,
                stage: 1,
                totalStages: 2,
                notes: "ASIN matching initiated"
            );

            context.WorkflowStatuses.Add(workflowStatus);
            await context.SaveChangesAsync();
        }

        return existingASIN;
    }

    public async Task<bool> ValidateASINCreationLimitsAsync(string sellerId)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        var weeklyLimit = 100; // Configurable limit
        var currentWeek = GetWeekNumber(DateTime.UtcNow);

        var weeklyCount = await context.ASINs
            .CountAsync(a => a.CreatedAt >= GetStartOfWeek(currentWeek) 
                           && a.CreatedAt < GetEndOfWeek(currentWeek));

        return weeklyCount < weeklyLimit;
    }

    public async Task<bool> CheckForDuplicateASINAsync(string gtin)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExecutionVelocityDbContext>();

        return await context.ASINs.AnyAsync(a => a.GTIN == gtin);
    }

    private string GenerateASINValue()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 10)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private int GetWeekNumber(DateTime date)
    {
        var culture = System.Globalization.CultureInfo.CurrentCulture;
        return culture.Calendar.GetWeekOfYear(
            date,
            culture.DateTimeFormat.CalendarWeekRule,
            culture.DateTimeFormat.FirstDayOfWeek);
    }

    private DateTime GetStartOfWeek(int weekNumber)
    {
        var currentYear = DateTime.UtcNow.Year;
        var jan1 = new DateTime(currentYear, 1, 1);
        var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
        var firstMonday = jan1.AddDays(daysOffset);
        var cal = CultureInfo.CurrentCulture.Calendar;
        var weekNum = cal.GetWeekOfYear(jan1, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

        return firstMonday.AddDays((weekNumber - weekNum) * 7);
    }

    private DateTime GetEndOfWeek(int weekNumber)
    {
        return GetStartOfWeek(weekNumber).AddDays(6);
    }
}