using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.ValueObjects;

namespace ExecutionVelocity.Core.Services;

public interface IStorageService
{
    Task<ExcelImportResult> ImportASINDataAsync(string filePath);
    Task<ExcelImportResult> ImportWorkflowDataAsync(string filePath);
    Task<byte[]> ExportASINsToExcelAsync(IEnumerable<ASIN> asins);
    Task<byte[]> ExportClustersToExcelAsync(IEnumerable<Cluster> clusters);
    Task<byte[]> ExportPortfoliosToExcelAsync(IEnumerable<Portfolio> portfolios);
    Task<byte[]> ExportSnapshotsToExcelAsync<T>(IEnumerable<T> snapshots) where T : class;
    Task<byte[]> ExportReportToExcelAsync<T>(T report) where T : class;
    Task<List<string>> ValidateExcelFileAsync(string filePath);
    Task<ExcelTemplate> GenerateImportTemplateAsync(ExcelTemplateType templateType);
}