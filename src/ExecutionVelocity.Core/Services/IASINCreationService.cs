using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.ValueObjects;

namespace ExecutionVelocity.Core.Services;

public interface IASINCreationService
{
    Task<ASIN> CreateASINAsync(string gtin, string title, string brand, string description, string condition);
    Task<ASIN> CreateASINWithImagesAsync(string gtin, string title, string brand, string description, string condition, List<string> imageUrls);
    Task<ASIN> CreateASINWithKeywordsAsync(string gtin, string title, string brand, string description, string condition, List<string> keywords);
    Task<ASIN> CreateASINWithFullDetailsAsync(string gtin, string title, string brand, string description, string condition, List<string> imageUrls, List<string> keywords);
    Task<List<ASIN>> CreateASINsBulkAsync(List<ASINCreationRequest> requests);
    Task<ASIN?> SearchAndMatchASINAsync(string gtin);
    Task<bool> ValidateASINCreationLimitsAsync(string sellerId);
    Task<bool> CheckForDuplicateASINAsync(string gtin);
}