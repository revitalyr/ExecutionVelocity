using ClosedXML.Excel;
using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.Extensions;
using ExecutionVelocity.Core.Services;
using ExecutionVelocity.Core.ValueObjects;
using System.Globalization;

namespace ExecutionVelocity.Infrastructure.Services;

public class ExcelService : IStorageService
{
    public async Task<ExcelImportResult> ImportASINDataAsync(string filePath)
    {
        var result = new ExcelImportResult();
        var startTime = DateTime.UtcNow;

        try
        {
            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheets.FirstOrDefault();
            
            if (worksheet == null)
            {
                result.Errors.Add("No worksheet found in the Excel file");
                result.Success = false;
                return result;
            }

            var rows = worksheet.RowsUsed().Skip(1); // Skip header row
            result.RecordsProcessed = rows.Count();

            foreach (var row in rows)
            {
                try
                {
                    var asin = ParseASINFromRow(row);
                    if (asin != null)
                    {
                        // In a real implementation, you would save to repository
                        result.RecordsImported++;
                    }
                }
                catch (Exception ex)
                {
                    result.RecordsFailed++;
                    result.Errors.Add($"Row {row.RowNumber()}: {ex.Message}");
                }
            }

            result.Success = result.RecordsFailed == 0;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Errors.Add($"Failed to process Excel file: {ex.Message}");
        }
        finally
        {
            result.ProcessingTime = DateTime.UtcNow - startTime;
        }

        return result;
    }

    public async Task<ExcelImportResult> ImportWorkflowDataAsync(string filePath)
    {
        var result = new ExcelImportResult();
        var startTime = DateTime.UtcNow;

        try
        {
            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheets.FirstOrDefault();
            
            if (worksheet == null)
            {
                result.Errors.Add("No worksheet found in the Excel file");
                result.Success = false;
                return result;
            }

            var rows = worksheet.RowsUsed().Skip(1); // Skip header row
            result.RecordsProcessed = rows.Count();

            foreach (var row in rows)
            {
                try
                {
                    var workflowStatus = ParseWorkflowStatusFromRow(row);
                    if (workflowStatus != null)
                    {
                        // In a real implementation, you would save to repository
                        result.RecordsImported++;
                    }
                }
                catch (Exception ex)
                {
                    result.RecordsFailed++;
                    result.Errors.Add($"Row {row.RowNumber()}: {ex.Message}");
                }
            }

            result.Success = result.RecordsFailed == 0;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Errors.Add($"Failed to process Excel file: {ex.Message}");
        }
        finally
        {
            result.ProcessingTime = DateTime.UtcNow - startTime;
        }

        return result;
    }

    public async Task<byte[]> ExportASINsToExcelAsync(IEnumerable<ASIN> asins)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("ASINs");

        // Create headers
        worksheet.Cell(1, 1).Value = "ASIN ID";
        worksheet.Cell(1, 2).Value = "ASIN Value";
        worksheet.Cell(1, 3).Value = "Title";
        worksheet.Cell(1, 4).Value = "Cluster ID";
        worksheet.Cell(1, 5).Value = "Portfolio ID";
        worksheet.Cell(1, 6).Value = "Created Date";
        worksheet.Cell(1, 7).Value = "Updated Date";
        worksheet.Cell(1, 8).Value = "Overall Progress";
        worksheet.Cell(1, 9).Value = "Is Complete";
        worksheet.Cell(1, 10).Value = "Is Blocked";
        worksheet.Cell(1, 11).Value = "Listing Status";
        worksheet.Cell(1, 12).Value = "Listing Progress";
        worksheet.Cell(1, 13).Value = "PPC Status";
        worksheet.Cell(1, 14).Value = "PPC Progress";

        // Add data
        var row = 2;
        foreach (var asin in asins)
        {
            worksheet.Cell(row, 1).Value = asin.Id;
            worksheet.Cell(row, 2).Value = asin.Value;
            worksheet.Cell(row, 3).Value = asin.Title;
            worksheet.Cell(row, 4).Value = asin.ClusterId;
            worksheet.Cell(row, 5).Value = asin.PortfolioId;
            worksheet.Cell(row, 6).Value = asin.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
            worksheet.Cell(row, 7).Value = asin.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss");
            worksheet.Cell(row, 8).Value = asin.GetOverallProgress();
            worksheet.Cell(row, 9).Value = asin.IsComplete();
            worksheet.Cell(row, 10).Value = asin.IsBlocked();

            var listingStatus = asin.GetWorkflowStatus(WorkflowType.ListingOptimization);
            worksheet.Cell(row, 11).Value = listingStatus?.Status.ToString() ?? "Not Started";
            worksheet.Cell(row, 12).Value = listingStatus?.GetProgressPercentage() ?? 0;

            var ppcStatus = asin.GetWorkflowStatus(WorkflowType.PPCAdvertising);
            worksheet.Cell(row, 13).Value = ppcStatus?.Status.ToString() ?? "Not Started";
            worksheet.Cell(row, 14).Value = ppcStatus?.GetProgressPercentage() ?? 0;

            row++;
        }

        // Format the worksheet
        worksheet.Columns().AdjustToContents();
        var range = worksheet.RangeUsed();
        if (range != null)
        {
            range.SetAutoFilter();
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportClustersToExcelAsync(IEnumerable<Cluster> clusters)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Clusters");

        // Create headers
        worksheet.Cell(1, 1).Value = "Cluster ID";
        worksheet.Cell(1, 2).Value = "Cluster Name";
        worksheet.Cell(1, 3).Value = "Portfolio ID";
        worksheet.Cell(1, 4).Value = "Description";
        worksheet.Cell(1, 5).Value = "Total ASINs";
        worksheet.Cell(1, 6).Value = "Completed ASINs";
        worksheet.Cell(1, 7).Value = "Completion Percentage";
        worksheet.Cell(1, 8).Value = "Created Date";
        worksheet.Cell(1, 9).Value = "Updated Date";

        // Add data
        var row = 2;
        foreach (var cluster in clusters)
        {
            worksheet.Cell(row, 1).Value = cluster.Id;
            worksheet.Cell(row, 2).Value = cluster.Name;
            worksheet.Cell(row, 3).Value = cluster.PortfolioId;
            worksheet.Cell(row, 4).Value = cluster.Description;
            worksheet.Cell(row, 5).Value = cluster.GetASINCount();
            worksheet.Cell(row, 6).Value = cluster.GetCompletedASINCount();
            worksheet.Cell(row, 7).Value = cluster.GetASINCount() > 0 ? 
                (double)cluster.GetCompletedASINCount() / cluster.GetASINCount() * 100 : 0;
            worksheet.Cell(row, 8).Value = cluster.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
            worksheet.Cell(row, 9).Value = cluster.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss");

            row++;
        }

        // Format the worksheet
        worksheet.Columns().AdjustToContents();
        var clusterRange = worksheet.RangeUsed();
        if (clusterRange != null)
        {
            clusterRange.SetAutoFilter();
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportPortfoliosToExcelAsync(IEnumerable<Portfolio> portfolios)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Portfolios");

        // Create headers
        worksheet.Cell(1, 1).Value = "Portfolio ID";
        worksheet.Cell(1, 2).Value = "Portfolio Name";
        worksheet.Cell(1, 3).Value = "Description";
        worksheet.Cell(1, 4).Value = "Total Clusters";
        worksheet.Cell(1, 5).Value = "Total ASINs";
        worksheet.Cell(1, 6).Value = "Completed ASINs";
        worksheet.Cell(1, 7).Value = "Completion Percentage";
        worksheet.Cell(1, 8).Value = "Created Date";
        worksheet.Cell(1, 9).Value = "Updated Date";

        // Add data
        var row = 2;
        foreach (var portfolio in portfolios)
        {
            worksheet.Cell(row, 1).Value = portfolio.Id;
            worksheet.Cell(row, 2).Value = portfolio.Name;
            worksheet.Cell(row, 3).Value = portfolio.Description;
            worksheet.Cell(row, 4).Value = portfolio.Clusters.Count;
            worksheet.Cell(row, 5).Value = portfolio.GetASINCount();
            worksheet.Cell(row, 6).Value = portfolio.GetCompletedASINCount();
            var totalASINs = portfolio.GetASINCount();
            worksheet.Cell(row, 7).Value = totalASINs > 0 ? (double)portfolio.GetCompletedASINCount() / totalASINs * 100 : 0;
            worksheet.Cell(row, 8).Value = portfolio.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
            worksheet.Cell(row, 9).Value = portfolio.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss");

            row++;
        }

        // Format the worksheet
        worksheet.Columns().AdjustToContents();
        var portfolioRange = worksheet.RangeUsed();
        if (portfolioRange != null)
        {
            portfolioRange.SetAutoFilter();
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportSnapshotsToExcelAsync<T>(IEnumerable<T> snapshots) where T : class
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Snapshots");

        // This is a generic implementation - you might want specific implementations for different snapshot types
        var properties = typeof(T).GetProperties();
        
        // Create headers
        for (int i = 0; i < properties.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = properties[i].Name;
        }

        // Add data
        var row = 2;
        foreach (var snapshot in snapshots)
        {
            for (int i = 0; i < properties.Length; i++)
            {
                var value = properties[i].GetValue(snapshot);
                worksheet.Cell(row, i + 1).Value = value?.ToString() ?? "";
            }
            row++;
        }

        // Format the worksheet
        worksheet.Columns().AdjustToContents();
        var snapshotRange = worksheet.RangeUsed();
        if (snapshotRange != null)
        {
            snapshotRange.SetAutoFilter();
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportReportToExcelAsync<T>(T report) where T : class
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Report");

        // This is a generic implementation for exporting reports
        // In a real implementation, you might want specific formatting for different report types
        var properties = typeof(T).GetProperties();
        
        // Create headers
        for (int i = 0; i < properties.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = properties[i].Name;
        }

        // Add data
        var row = 2;
        foreach (var property in properties)
        {
            var value = property.GetValue(report);
            worksheet.Cell(row, property.Name).Value = value?.ToString() ?? "";
        }

        // Format the worksheet
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<List<string>> ValidateExcelFileAsync(string filePath)
    {
        var validationErrors = new List<string>();

        try
        {
            using var workbook = new XLWorkbook(filePath);
            
            if (workbook.Worksheets.Count == 0)
            {
                validationErrors.Add("Excel file contains no worksheets");
                return validationErrors;
            }

            var worksheet = workbook.Worksheets.First();
            
            var lastRow = worksheet.LastRowUsed();
            if (lastRow == null || lastRow.RowNumber() <= 1)
            {
                validationErrors.Add("Worksheet contains no data rows");
            }

            // Check for required columns (this would depend on the expected format)
            var headerRow = worksheet.Row(1);
            var headers = new List<string>();
            
            for (int col = 1; col <= (headerRow.LastCellUsed()?.Address.ColumnNumber ?? 0); col++)
            {
                headers.Add(headerRow.Cell(col).GetString());
            }

            // Validate required headers based on file type or content
            if (!headers.Any())
            {
                validationErrors.Add("No header row found");
            }
        }
        catch (Exception ex)
        {
            validationErrors.Add($"Failed to validate Excel file: {ex.Message}");
        }

        return validationErrors;
    }

    public async Task<ExcelTemplate> GenerateImportTemplateAsync(ExcelTemplateType templateType)
    {
        var template = new ExcelTemplate();
        
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Data");

        switch (templateType)
        {
            case ExcelTemplateType.ASINImport:
                GenerateASINTemplate(worksheet, template);
                break;
            case ExcelTemplateType.WorkflowDataImport:
                GenerateWorkflowDataTemplate(worksheet, template);
                break;
            case ExcelTemplateType.ClusterImport:
                GenerateClusterTemplate(worksheet, template);
                break;
            case ExcelTemplateType.PortfolioImport:
                GeneratePortfolioTemplate(worksheet, template);
                break;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        template.Content = stream.ToArray();

        return template;
    }

    private void GenerateASINTemplate(IXLWorksheet worksheet, ExcelTemplate template)
    {
        template.Name = "ASIN Import Template";
        template.Description = "Template for importing ASIN data";
        
        // Headers
        worksheet.Cell(1, 1).Value = "ASIN Value *";
        worksheet.Cell(1, 2).Value = "Title *";
        worksheet.Cell(1, 3).Value = "Cluster ID *";
        worksheet.Cell(1, 4).Value = "Portfolio ID *";
        worksheet.Cell(1, 5).Value = "Description";

        // Sample data
        worksheet.Cell(2, 1).Value = "B08N5WRWNW";
        worksheet.Cell(2, 2).Value = "Sample Product Title";
        worksheet.Cell(2, 3).Value = "cluster-001";
        worksheet.Cell(2, 4).Value = "portfolio-001";
        worksheet.Cell(2, 5).Value = "Sample description";

        template.RequiredColumns = new List<string> { "ASIN Value", "Title", "Cluster ID", "Portfolio ID" };
        template.OptionalColumns = new List<string> { "Description" };
        template.Instructions = new List<string>
        {
            "* indicates required fields",
            "ASIN Value: The Amazon Standard Identification Number",
            "Title: Product title or description",
            "Cluster ID: Identifier for the cluster this ASIN belongs to",
            "Portfolio ID: Identifier for the portfolio this ASIN belongs to",
            "Description: Optional additional information about the ASIN"
        };
    }

    private void GenerateWorkflowDataTemplate(IXLWorksheet worksheet, ExcelTemplate template)
    {
        template.Name = "Workflow Data Import Template";
        template.Description = "Template for importing workflow status data";
        
        // Headers
        worksheet.Cell(1, 1).Value = "ASIN ID *";
        worksheet.Cell(1, 2).Value = "Workflow Type *";
        worksheet.Cell(1, 3).Value = "Status *";
        worksheet.Cell(1, 4).Value = "Stage";
        worksheet.Cell(1, 5).Value = "Total Stages";
        worksheet.Cell(1, 6).Value = "Notes";

        // Sample data
        worksheet.Cell(2, 1).Value = "asin-001";
        worksheet.Cell(2, 2).Value = "ListingOptimization";
        worksheet.Cell(2, 3).Value = "InProgress";
        worksheet.Cell(2, 4).Value = "2";
        worksheet.Cell(2, 5).Value = "5";
        worksheet.Cell(2, 6).Value = "Making good progress";

        template.RequiredColumns = new List<string> { "ASIN ID", "Workflow Type", "Status" };
        template.OptionalColumns = new List<string> { "Stage", "Total Stages", "Notes" };
        template.Instructions = new List<string>
        {
            "* indicates required fields",
            "ASIN ID: Unique identifier for the ASIN",
            "Workflow Type: Either 'ListingOptimization' or 'PPCAdvertising'",
            "Status: Current execution status (NotStarted, Backlog, InProgress, Review, Done, Live, Blocked, Stalled, OnHold)",
            "Stage: Current stage number (optional)",
            "Total Stages: Total number of stages (optional)",
            "Notes: Additional comments about the current status"
        };
    }

    private void GenerateClusterTemplate(IXLWorksheet worksheet, ExcelTemplate template)
    {
        template.Name = "Cluster Import Template";
        template.Description = "Template for importing cluster data";
        
        // Headers
        worksheet.Cell(1, 1).Value = "Cluster Name *";
        worksheet.Cell(1, 2).Value = "Portfolio ID *";
        worksheet.Cell(1, 3).Value = "Description";

        template.RequiredColumns = new List<string> { "Cluster Name", "Portfolio ID" };
        template.OptionalColumns = new List<string> { "Description" };
    }

    private void GeneratePortfolioTemplate(IXLWorksheet worksheet, ExcelTemplate template)
    {
        template.Name = "Portfolio Import Template";
        template.Description = "Template for importing portfolio data";
        
        // Headers
        worksheet.Cell(1, 1).Value = "Portfolio Name *";
        worksheet.Cell(1, 2).Value = "Description";

        template.RequiredColumns = new List<string> { "Portfolio Name" };
        template.OptionalColumns = new List<string> { "Description" };
    }

    private ASIN? ParseASINFromRow(IXLRow row)
    {
        try
        {
            var asinValue = row.Cell(1).GetString();
            var title = row.Cell(2).GetString();
            var clusterId = row.Cell(3).GetString();
            var portfolioId = row.Cell(4).GetString();

            if (string.IsNullOrWhiteSpace(asinValue) || string.IsNullOrWhiteSpace(title) || 
                string.IsNullOrWhiteSpace(clusterId) || string.IsNullOrWhiteSpace(portfolioId))
            {
                throw new InvalidOperationException("Required fields are missing");
            }

            var asin = new ASIN(
                Guid.NewGuid().ToString(),
                asinValue,
                clusterId,
                portfolioId,
                title
            );

            return asin;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to parse ASIN from row {row.RowNumber()}: {ex.Message}");
        }
    }

    private WorkflowStatus? ParseWorkflowStatusFromRow(IXLRow row)
    {
        try
        {
            var asinId = row.Cell(1).GetString();
            var workflowTypeStr = row.Cell(2).GetString();
            var statusStr = row.Cell(3).GetString();

            if (string.IsNullOrWhiteSpace(asinId) || string.IsNullOrWhiteSpace(workflowTypeStr) || 
                string.IsNullOrWhiteSpace(statusStr))
            {
                throw new InvalidOperationException("Required fields are missing");
            }

            if (!Enum.TryParse<WorkflowType>(workflowTypeStr, out var workflowType))
            {
                throw new InvalidOperationException($"Invalid workflow type: {workflowTypeStr}");
            }

            if (!Enum.TryParse<ExecutionStatus>(statusStr, out var status))
            {
                throw new InvalidOperationException($"Invalid status: {statusStr}");
            }

            var stage = row.Cell(4).GetString();
            var totalStages = row.Cell(5).GetString();
            var notes = row.Cell(6).GetString();

            var workflowStatus = new WorkflowStatus(
                Guid.NewGuid().ToString(),
                asinId,
                workflowType,
                status,
                int.TryParse(stage, out var s) ? s : 1,
                int.TryParse(totalStages, out var ts) ? ts : 5,
                string.IsNullOrWhiteSpace(notes) ? null : notes
            );

            return workflowStatus;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to parse workflow status from row {row.RowNumber()}: {ex.Message}");
        }
    }
}
