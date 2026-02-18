using ExecutionVelocity.Core.Entities;

namespace ExecutionVelocity.Core.Services;

public interface IASINOptimizationService
{
    Task OptimizeASINContentAsync(string asinValue, string title, string description, List<string> bulletPoints, List<string> searchTerms);
    Task AddAPlusContentAsync(string asinValue, string content);
    Task OptimizeImagesAsync(string asinValue, List<string> imageUrls);
    Task CreateParentChildRelationshipAsync(string parentAsinValue, List<string> childAsinValues);
    Task UpdateBackendSearchTermsAsync(string asinValue, List<string> searchTerms);
    Task<bool> ValidateOptimizationChangesAsync(string asinValue);
    Task<List<string>> GetOptimizationRecommendationsAsync(string asinValue);
}