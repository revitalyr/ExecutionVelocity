using ExecutionVelocity.Core.Entities;

namespace ExecutionVelocity.Core.Services;

public interface IASINMatchingService
{
    Task<ASIN?> MatchASINByGTINAsync(string gtin);
    Task<ASIN?> MatchASINByTitleAsync(string title);
    Task<ASIN?> MatchASINByBrandAndTitleAsync(string brand, string title);
    Task<List<ASIN>> SearchASINsAsync(string searchTerm);
    Task<bool> ValidateASINMatchAsync(string gtin, string asinValue);
    Task<List<ASIN>> GetSimilarASINsAsync(string asinValue);
    Task<List<ASIN>> GetASINsByConditionAsync(string condition);
}