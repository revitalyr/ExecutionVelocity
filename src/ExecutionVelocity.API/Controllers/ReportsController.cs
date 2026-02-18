using Microsoft.AspNetCore.Mvc;
using ExecutionVelocity.Application.Services;
using ExecutionVelocity.Application.DTOs;

namespace ExecutionVelocity.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportingService _reportingService;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportingService reportingService, ILogger<ReportsController> logger)
    {
        _reportingService = reportingService;
        _logger = logger;
    }

    /// <summary>
    /// Generate an executive report for a portfolio
    /// </summary>
    /// <param name="portfolioId">The portfolio ID</param>
    /// <param name="reportDate">Optional report date (defaults to today)</param>
    /// <returns>Executive report data</returns>
    [HttpGet("executive/{portfolioId}")]
    public async Task<ActionResult<ExecutiveReportDTO>> GetExecutiveReport(
        string portfolioId, 
        [FromQuery] DateTime? reportDate = null)
    {
        try
        {
            var report = await _reportingService.GenerateExecutiveReportAsync(portfolioId, reportDate);
            return Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating executive report for portfolio {PortfolioId}", portfolioId);
            return StatusCode(500, "An error occurred while generating the report");
        }
    }

    /// <summary>
    /// Generate a cluster report
    /// </summary>
    /// <param name="clusterId">The cluster ID</param>
    /// <param name="reportDate">Optional report date (defaults to today)</param>
    /// <returns>Cluster report data</returns>
    [HttpGet("cluster/{clusterId}")]
    public async Task<ActionResult<ClusterReportDTO>> GetClusterReport(
        string clusterId, 
        [FromQuery] DateTime? reportDate = null)
    {
        try
        {
            var report = await _reportingService.GenerateClusterReportAsync(clusterId, reportDate);
            return Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating cluster report for cluster {ClusterId}", clusterId);
            return StatusCode(500, "An error occurred while generating the report");
        }
    }

    /// <summary>
    /// Generate an ASIN report
    /// </summary>
    /// <param name="asinId">The ASIN ID</param>
    /// <param name="reportDate">Optional report date (defaults to today)</param>
    /// <returns>ASIN report data</returns>
    [HttpGet("asin/{asinId}")]
    public async Task<ActionResult<ASINReportDTO>> GetASINReport(
        string asinId, 
        [FromQuery] DateTime? reportDate = null)
    {
        try
        {
            var report = await _reportingService.GenerateASINReportAsync(asinId, reportDate);
            return Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating ASIN report for ASIN {ASINId}", asinId);
            return StatusCode(500, "An error occurred while generating the report");
        }
    }

    /// <summary>
    /// Generate a client report
    /// </summary>
    /// <param name="portfolioId">The portfolio ID</param>
    /// <param name="clientName">The client name</param>
    /// <param name="periodStart">Start of reporting period</param>
    /// <param name="periodEnd">End of reporting period</param>
    /// <returns>Client report data</returns>
    [HttpGet("client/{portfolioId}")]
    public async Task<ActionResult<ClientReportDTO>> GetClientReport(
        string portfolioId,
        [FromQuery] string clientName,
        [FromQuery] DateTime periodStart,
        [FromQuery] DateTime periodEnd)
    {
        try
        {
            var report = await _reportingService.GenerateClientReportAsync(portfolioId, clientName, periodStart, periodEnd);
            return Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating client report for portfolio {PortfolioId}", portfolioId);
            return StatusCode(500, "An error occurred while generating the report");
        }
    }

    /// <summary>
    /// Export a report to PDF format
    /// </summary>
    /// <param name="reportType">Type of report (executive, cluster, asin, client)</param>
    /// <param name="entityId">The entity ID</param>
    /// <param name="clientName">Client name (only for client reports)</param>
    /// <param name="periodStart">Period start (only for client reports)</param>
    /// <param name="periodEnd">Period end (only for client reports)</param>
    /// <param name="reportDate">Report date (optional)</param>
    /// <returns>PDF file</returns>
    [HttpGet("export/pdf/{reportType}/{entityId}")]
    public async Task<IActionResult> ExportReportToPDF(
        string reportType,
        string entityId,
        [FromQuery] string? clientName = null,
        [FromQuery] DateTime? periodStart = null,
        [FromQuery] DateTime? periodEnd = null,
        [FromQuery] DateTime? reportDate = null)
    {
        try
        {
            object report = reportType.ToLower() switch
            {
                "executive" => await _reportingService.GenerateExecutiveReportAsync(entityId, reportDate),
                "cluster" => await _reportingService.GenerateClusterReportAsync(entityId, reportDate),
                "asin" => await _reportingService.GenerateASINReportAsync(entityId, reportDate),
                "client" when clientName != null && periodStart.HasValue && periodEnd.HasValue => 
                    await _reportingService.GenerateClientReportAsync(entityId, clientName, periodStart.Value, periodEnd.Value),
                _ => throw new ArgumentException($"Invalid report type: {reportType}")
            };

            var pdfBytes = await _reportingService.ExportReportToPDFAsync(report);
            
            return File(
                pdfBytes,
                "application/pdf",
                $"{reportType}_{entityId}_{DateTime.UtcNow:yyyyMMdd}.pdf"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting PDF report for {ReportType} {EntityId}", reportType, entityId);
            return StatusCode(500, "An error occurred while exporting the report");
        }
    }

    /// <summary>
    /// Export a report to Excel format
    /// </summary>
    /// <param name="reportType">Type of report (executive, cluster, asin, client)</param>
    /// <param name="entityId">The entity ID</param>
    /// <param name="clientName">Client name (only for client reports)</param>
    /// <param name="periodStart">Period start (only for client reports)</param>
    /// <param name="periodEnd">Period end (only for client reports)</param>
    /// <param name="reportDate">Report date (optional)</param>
    /// <returns>Excel file</returns>
    [HttpGet("export/excel/{reportType}/{entityId}")]
    public async Task<IActionResult> ExportReportToExcel(
        string reportType,
        string entityId,
        [FromQuery] string? clientName = null,
        [FromQuery] DateTime? periodStart = null,
        [FromQuery] DateTime? periodEnd = null,
        [FromQuery] DateTime? reportDate = null)
    {
        try
        {
            object report = reportType.ToLower() switch
            {
                "executive" => await _reportingService.GenerateExecutiveReportAsync(entityId, reportDate),
                "cluster" => await _reportingService.GenerateClusterReportAsync(entityId, reportDate),
                "asin" => await _reportingService.GenerateASINReportAsync(entityId, reportDate),
                "client" when clientName != null && periodStart.HasValue && periodEnd.HasValue => 
                    await _reportingService.GenerateClientReportAsync(entityId, clientName, periodStart.Value, periodEnd.Value),
                _ => throw new ArgumentException($"Invalid report type: {reportType}")
            };

            var excelBytes = await _reportingService.ExportReportToExcelAsync(report);
            
            return File(
                excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{reportType}_{entityId}_{DateTime.UtcNow:yyyyMMdd}.xlsx"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting Excel report for {ReportType} {EntityId}", reportType, entityId);
            return StatusCode(500, "An error occurred while exporting the report");
        }
    }

    /// <summary>
    /// Get list of available reports for a portfolio
    /// </summary>
    /// <param name="portfolioId">The portfolio ID</param>
    /// <returns>List of available reports</returns>
    [HttpGet("available/{portfolioId}")]
    public async Task<ActionResult<List<ReportSummary>>> GetAvailableReports(string portfolioId)
    {
        try
        {
            var reports = await _reportingService.GetAvailableReportsAsync(portfolioId);
            return Ok(reports);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available reports for portfolio {PortfolioId}", portfolioId);
            return StatusCode(500, "An error occurred while retrieving reports");
        }
    }

    /// <summary>
    /// Get metadata for a specific report
    /// </summary>
    /// <param name="reportId">The report ID</param>
    /// <returns>Report metadata</returns>
    [HttpGet("metadata/{reportId}")]
    public async Task<ActionResult<ReportMetadata>> GetReportMetadata(string reportId)
    {
        try
        {
            var metadata = await _reportingService.GetReportMetadataAsync(reportId);
            return Ok(metadata);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting report metadata for report {ReportId}", reportId);
            return StatusCode(500, "An error occurred while retrieving report metadata");
        }
    }
}
