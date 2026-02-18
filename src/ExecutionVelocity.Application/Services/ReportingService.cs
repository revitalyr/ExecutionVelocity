using ExecutionVelocity.Core.DTOs;
using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.Extensions;
using ExecutionVelocity.Core.Services;
using ExecutionVelocity.Core.ValueObjects;
using AutoMapper;

namespace ExecutionVelocity.Application.Services;

public class ReportingService : IReportingService
{
    private readonly ISnapshotService _snapshotService;
    private readonly IVelocityEngine _velocityEngine;
    private readonly IBottleneckDetector _bottleneckDetector;
    private readonly IMapper _mapper;

    public ReportingService(
        ISnapshotService snapshotService,
        IVelocityEngine velocityEngine,
        IBottleneckDetector bottleneckDetector,
        IMapper mapper)
    {
        _snapshotService = snapshotService;
        _velocityEngine = velocityEngine;
        _bottleneckDetector = bottleneckDetector;
        _mapper = mapper;
    }

    public async Task<ExecutiveReportDTO> GenerateExecutiveReportAsync(string portfolioId, DateTime? reportDate = null)
    {
        var date = reportDate ?? DateTime.UtcNow;
        var report = new ExecutiveReportDTO
        {
            PortfolioId = portfolioId,
            ReportDate = date
        };

        // In a real implementation, you would fetch the portfolio from a repository
        // For now, we'll create a mock portfolio structure
        var portfolio = await GetPortfolioAsync(portfolioId);
        report.PortfolioName = portfolio?.Name ?? "Unknown Portfolio";

        // Generate overview
        report.Overview = await GenerateExecutiveOverviewAsync(portfolioId, date);

        // Generate workflow summaries
        report.WorkflowSummaries = await GenerateWorkflowSummariesAsync(portfolioId, date);

        // Get top performing clusters
        report.TopClusters = await GetTopClustersAsync(portfolioId, date, 5);

        // Get critical bottlenecks
        report.CriticalBottlenecks = await GetCriticalBottlenecksAsync(portfolioId);

        // Generate performance trends
        report.Trends = await GeneratePerformanceTrendsAsync(portfolioId, date);

        // Generate key insights
        report.KeyInsights = await GenerateExecutiveInsightsAsync(report);

        return report;
    }

    public async Task<ClusterReportDTO> GenerateClusterReportAsync(string clusterId, DateTime? reportDate = null)
    {
        var date = reportDate ?? DateTime.UtcNow;
        var report = new ClusterReportDTO
        {
            ClusterId = clusterId,
            ReportDate = date
        };

        // Get cluster details
        var cluster = await GetClusterAsync(clusterId);
        if (cluster == null) throw new ArgumentException($"Cluster {clusterId} not found");

        report.ClusterName = cluster.Name;
        report.PortfolioId = cluster.PortfolioId;
        report.PortfolioName = (await GetPortfolioAsync(cluster.PortfolioId))?.Name ?? "Unknown Portfolio";

        // Generate overview
        report.Overview = await GenerateClusterOverviewAsync(cluster, date);

        // Generate ASIN performances
        report.ASINPerformances = await GenerateASINPerformancesAsync(cluster.ASINs, date);

        // Generate workflow analyses
        report.WorkflowAnalyses = await GenerateWorkflowAnalysesAsync(cluster, date);

        // Get active bottlenecks
        report.ActiveBottlenecks = await GetActiveBottlenecksAsync(clusterId);

        // Generate burn-up chart
        report.BurnUpData = await GenerateBurnUpChartAsync(clusterId, date);

        // Generate recommendations
        report.Recommendations = await GenerateClusterRecommendationsAsync(cluster);

        return report;
    }

    public async Task<ASINReportDTO> GenerateASINReportAsync(string asinId, DateTime? reportDate = null)
    {
        var date = reportDate ?? DateTime.UtcNow;
        var report = new ASINReportDTO
        {
            ASINId = asinId,
            ReportDate = date
        };

        // Get ASIN details
        var asin = await GetASINAsync(asinId);
        if (asin == null) throw new ArgumentException($"ASIN {asinId} not found");

        report.ASINValue = asin.Value;
        report.Title = asin.Title;
        report.ClusterId = asin.ClusterId;
        report.ClusterName = (await GetClusterAsync(asin.ClusterId))?.Name ?? "Unknown Cluster";
        report.PortfolioId = asin.PortfolioId;
        report.PortfolioName = (await GetPortfolioAsync(asin.PortfolioId))?.Name ?? "Unknown Portfolio";

        // Generate overview
        report.Overview = await GenerateASINOverviewAsync(asin, date);

        // Generate workflow details
        report.WorkflowDetails = await GenerateWorkflowDetailsAsync(asin, date);

        // Generate milestones
        report.Milestones = await GenerateMilestonesAsync(asin, date);

        // Generate timeline
        report.Timeline = await GenerateTimelineAsync(asin, date);

        // Generate issues and recommendations
        report.Issues = await GenerateASINIssuesAsync(asin);
        report.Recommendations = await GenerateASINRecommendationsAsync(asin);

        return report;
    }

    public async Task<ClientReportDTO> GenerateClientReportAsync(string portfolioId, string clientName, DateTime periodStart, DateTime periodEnd)
    {
        var report = new ClientReportDTO
        {
            PortfolioId = portfolioId,
            ClientName = clientName,
            ReportingPeriodStart = periodStart,
            ReportingPeriodEnd = periodEnd,
            ReportDate = DateTime.UtcNow
        };

        // Get portfolio details
        var portfolio = await GetPortfolioAsync(portfolioId);
        report.PortfolioName = portfolio?.Name ?? "Unknown Portfolio";

        // Generate client overview
        report.Overview = await GenerateClientOverviewAsync(portfolioId, periodStart, periodEnd);

        // Generate key metrics
        report.KeyMetrics = await GenerateClientMetricsAsync(portfolioId, periodStart, periodEnd);

        // Generate achievements
        report.Achievements = await GenerateClientAchievementsAsync(portfolioId, periodStart, periodEnd);

        // Generate issues
        report.Issues = await GenerateClientIssuesAsync(portfolioId, periodStart, periodEnd);

        // Generate forecast
        report.Forecast = await GenerateClientForecastAsync(portfolioId, periodEnd);

        // Generate next steps
        report.NextSteps = await GenerateClientNextStepsAsync(portfolioId);

        return report;
    }

    public async Task<byte[]> ExportReportToPDFAsync<T>(T report) where T : class
    {
        // In a real implementation, you would use a PDF generation library like iTextSharp or PdfSharp
        // For now, return a placeholder
        await Task.Delay(100); // Simulate work
        return Array.Empty<byte>();
    }

    public async Task<byte[]> ExportReportToExcelAsync<T>(T report) where T : class
    {
        // In a real implementation, you would use a library like ClosedXML or EPPlus
        // For now, return a placeholder
        await Task.Delay(100); // Simulate work
        return Array.Empty<byte>();
    }

    public async Task<List<ReportSummary>> GetAvailableReportsAsync(string portfolioId)
    {
        // In a real implementation, this would query a database for available reports
        await Task.Delay(50);
        return new List<ReportSummary>();
    }

    public async Task<ReportMetadata> GetReportMetadataAsync(string reportId)
    {
        // In a real implementation, this would query a database for report metadata
        await Task.Delay(50);
        throw new NotImplementedException("Report metadata retrieval not implemented");
    }

    // Helper methods - these would typically interact with repositories
    private async Task<Portfolio?> GetPortfolioAsync(string portfolioId)
    {
        // Placeholder - would fetch from repository
        await Task.Delay(10);
        return new Portfolio(portfolioId, "Sample Portfolio");
    }

    private async Task<Cluster?> GetClusterAsync(string clusterId)
    {
        // Placeholder - would fetch from repository
        await Task.Delay(10);
        return new Cluster(clusterId, "Sample Cluster", "sample-portfolio");
    }

    private async Task<ASIN?> GetASINAsync(string asinId)
    {
        // Placeholder - would fetch from repository
        await Task.Delay(10);
        return new ASIN(asinId, asinId, "sample-cluster", "sample-portfolio", "Sample ASIN");
    }

    private async Task<ExecutiveOverview> GenerateExecutiveOverviewAsync(string portfolioId, DateTime date)
    {
        var toDate = date;
        var fromDate = toDate.AddDays(-30);

        var velocity = await _velocityEngine.CalculatePortfolioVelocityAsync(portfolioId, fromDate, toDate);
        var snapshots = await _snapshotService.GetPortfolioSnapshotsAsync(portfolioId, fromDate, toDate);
        var latestSnapshot = snapshots.OrderByDescending(s => s.SnapshotDate).FirstOrDefault();

        return new ExecutiveOverview
        {
            TotalASINs = latestSnapshot?.TotalASINs ?? 0,
            CompletedASINs = latestSnapshot?.CompletedASINs ?? 0,
            CompletionPercentage = latestSnapshot?.CompletionPercentage ?? 0,
            BlockedASINs = latestSnapshot?.BlockedASINs ?? 0,
            AverageVelocity = velocity.AverageVelocity,
            Throughput = velocity.Throughput,
            AverageCycleTime = velocity.AverageCycleTime,
            TotalClusters = latestSnapshot?.TotalClusters ?? 0,
            CompletedClusters = latestSnapshot?.CompletedClusters ?? 0
        };
    }

    private async Task<List<WorkflowSummary>> GenerateWorkflowSummariesAsync(string portfolioId, DateTime date)
    {
        var summaries = new List<WorkflowSummary>();
        var toDate = date;
        var fromDate = toDate.AddDays(-30);

        foreach (WorkflowType workflowType in Enum.GetValues<WorkflowType>())
        {
            var velocity = await _velocityEngine.CalculateWorkflowVelocityAsync(workflowType, portfolioId, fromDate, toDate);
            
            summaries.Add(new WorkflowSummary
            {
                WorkflowType = workflowType,
                TotalItems = (int)(velocity.TotalItems),
                CompletedItems = (int)(velocity.CompletedItems),
                InProgressItems = (int)(velocity.WorkInProcess),
                BlockedItems = (int)(velocity.BlockedItems),
                CompletionPercentage = velocity.Efficiency,
                Velocity = velocity.AverageVelocity,
                IsBottleneck = velocity.BlockedItems > 0,
                Status = velocity.BlockedItems > 0 ? "Blocked" : velocity.AverageVelocity > 0.5 ? "Healthy" : "Slow"
            });
        }

        return summaries;
    }

    private async Task<List<ClusterPerformance>> GetTopClustersAsync(string portfolioId, DateTime date, int topCount)
    {
        // Placeholder implementation
        await Task.Delay(10);
        return new List<ClusterPerformance>();
    }

    private async Task<List<BottleneckAlert>> GetCriticalBottlenecksAsync(string portfolioId)
    {
        return await _bottleneckDetector.GetActiveBottlenecksAsync(portfolioId, EntityType.Portfolio);
    }

    private async Task<PerformanceTrends> GeneratePerformanceTrendsAsync(string portfolioId, DateTime date)
    {
        var trends = new PerformanceTrends();
        var velocityTrends = await _velocityEngine.CalculateVelocityTrendsAsync(portfolioId, EntityType.Portfolio, TrendPeriod.Daily);

        trends.VelocityTrend = velocityTrends.Select(t => new TrendDataPoint
        {
            Date = t.StartDate,
            Value = t.Velocity,
            Label = $"Velocity: {t.Velocity:F2}"
        }).ToList();

        trends.ThroughputTrend = velocityTrends.Select(t => new TrendDataPoint
        {
            Date = t.StartDate,
            Value = t.Throughput,
            Label = $"Throughput: {t.Throughput:F2}"
        }).ToList();

        trends.OverallTrend = velocityTrends.LastOrDefault()?.Direction ?? TrendDirection.Stable;
        trends.PercentageChange = velocityTrends.LastOrDefault()?.PercentChange ?? 0;

        return trends;
    }

    private async Task<List<string>> GenerateExecutiveInsightsAsync(ExecutiveReportDTO report)
    {
        var insights = new List<string>();

        if (report.Overview.CompletionPercentage < 50)
        {
            insights.Add($"Overall completion is at {report.Overview.CompletionPercentage:F1}%, which is below target");
        }

        if (report.Overview.BlockedASINs > report.Overview.TotalASINs * 0.2)
        {
            insights.Add($"{report.Overview.BlockedASINs} ASINs are blocked, requiring immediate attention");
        }

        if (report.Overview.AverageVelocity < 0.3)
        {
            insights.Add("Average velocity is below optimal levels");
        }

        var criticalBottlenecks = report.CriticalBottlenecks.Count(b => b.Severity == ExecutionVelocity.Core.ValueObjects.BottleneckSeverity.Critical);
        if (criticalBottlenecks > 0)
        {
            insights.Add($"{criticalBottlenecks} critical bottlenecks need immediate resolution");
        }

        return insights;
    }

    private async Task<ClusterOverview> GenerateClusterOverviewAsync(Cluster cluster, DateTime date)
    {
        var toDate = date;
        var fromDate = toDate.AddDays(-30);

        var velocity = await _velocityEngine.CalculateClusterVelocityAsync(cluster.Id, fromDate, toDate);
        var snapshots = await _snapshotService.GetClusterSnapshotsAsync(cluster.Id, fromDate, toDate);
        var latestSnapshot = snapshots.OrderByDescending(s => s.SnapshotDate).FirstOrDefault();

        return new ClusterOverview
        {
            TotalASINs = cluster.GetASINCount(),
            CompletedASINs = cluster.GetCompletedASINCount(),
            CompletionPercentage = cluster.GetASINCount() > 0 ? 
                (double)cluster.GetCompletedASINCount() / cluster.GetASINCount() * 100 : 0,
            BlockedASINs = cluster.ASINs.Count(a => a.IsBlocked()),
            AverageVelocity = velocity.AverageVelocity,
            AverageCycleTime = velocity.AverageCycleTime,
            PrimaryBottleneck = latestSnapshot != null && !string.IsNullOrEmpty(latestSnapshot.BottleneckWorkflow) 
                ? Enum.TryParse<WorkflowType>(latestSnapshot.BottleneckWorkflow, out var wt) ? wt : (WorkflowType?)null 
                : null,
            EstimatedCompletion = DateTime.UtcNow.AddDays(Math.Ceiling((100 - (cluster.GetASINCount() > 0 ? 
                (double)cluster.GetCompletedASINCount() / cluster.GetASINCount() * 100 : 0)) / (velocity.AverageVelocity * 100)))
        };
    }

    private async Task<List<ASINPerformance>> GenerateASINPerformancesAsync(IEnumerable<ASIN> asins, DateTime date)
    {
        var performances = new List<ASINPerformance>();
        var asinList = asins.ToList();

        for (int i = 0; i < asinList.Count; i++)
        {
            var asin = asinList[i];
            var performance = new ASINPerformance
            {
                ASINId = asin.Id,
                ASINValue = asin.Value,
                Title = asin.Title,
                OverallProgress = asin.GetOverallProgress(),
                WorkflowStatuses = asin.WorkflowStatuses.ToList(),
                IsBlocked = asin.IsBlocked(),
                IsOnTrack = asin.GetOverallProgress() > 50 && !asin.IsBlocked(),
                PerformanceRating = GetPerformanceRating(asin),
                Rank = i + 1
            };

            performances.Add(performance);
        }

        return performances.OrderByDescending(p => p.OverallProgress).ToList();
    }

    private async Task<List<WorkflowAnalysis>> GenerateWorkflowAnalysesAsync(Cluster cluster, DateTime date)
    {
        var analyses = new List<WorkflowAnalysis>();

        foreach (WorkflowType workflowType in Enum.GetValues<WorkflowType>())
        {
            var workflowASINs = cluster.ASINs.Where(a => a.WorkflowStatuses.Any(ws => ws.WorkflowType == workflowType)).ToList();
            var completedCount = workflowASINs.Count(a => a.GetWorkflowStatus(workflowType)?.IsComplete() == true);
            var inProgressCount = workflowASINs.Count(a => a.GetWorkflowStatus(workflowType)?.IsActive() == true);
            var blockedCount = workflowASINs.Count(a => a.GetWorkflowStatus(workflowType)?.IsBlocked() == true);

            analyses.Add(new WorkflowAnalysis
            {
                WorkflowType = workflowType,
                TotalASINs = workflowASINs.Count,
                CompletedASINs = completedCount,
                InProgressASINs = inProgressCount,
                BlockedASINs = blockedCount,
                Velocity = workflowASINs.Any() ? workflowASINs.Average(a => a.GetWorkflowStatus(workflowType)?.GetProgressPercentage() ?? 0) / 100 : 0,
                AverageCycleTime = TimeSpan.FromDays(3), // Placeholder
                IsBottleneck = blockedCount > workflowASINs.Count * 0.2,
                BottleneckReason = blockedCount > workflowASINs.Count * 0.2 ? "High number of blocked items" : ""
            });
        }

        return analyses;
    }

    private async Task<List<BottleneckAlert>> GetActiveBottlenecksAsync(string clusterId)
    {
        return await _bottleneckDetector.GetActiveBottlenecksAsync(clusterId, EntityType.Cluster);
    }

    private async Task<BurnUpChart> GenerateBurnUpChartAsync(string clusterId, DateTime date)
    {
        var fromDate = date.AddDays(-30);
        var burnUpData = await _velocityEngine.GenerateBurnUpDataAsync(clusterId, EntityType.Cluster, fromDate, date);

        return new BurnUpChart
        {
            DataPoints = burnUpData.Points.Select(dp => new ExecutionVelocity.Core.DTOs.BurnUpDataPoint
            {
                Date = dp.Date,
                CompletedWork = dp.CompletedWork,
                TotalWork = dp.TotalWork,
                ProgressPercentage = dp.ProgressPercentage
            }).ToList(),
            TotalScope = burnUpData.TotalItems,
            CurrentCompleted = burnUpData.CompletedItems,
            StartDate = burnUpData.PeriodStart,
            EndDate = burnUpData.PeriodEnd
        };
    }

    private async Task<List<string>> GenerateClusterRecommendationsAsync(Cluster cluster)
    {
        var analysis = await _bottleneckDetector.AnalyzeClusterBottlenecksAsync(cluster);
        var recommendations = await _bottleneckDetector.GenerateRecommendationsAsync(analysis);

        return recommendations.Select(r => r.Title).ToList();
    }

    private async Task<ASINOverview> GenerateASINOverviewAsync(ASIN asin, DateTime date)
    {
        return new ASINOverview
        {
            OverallProgress = asin.GetOverallProgress(),
            IsComplete = asin.IsComplete(),
            IsBlocked = asin.IsBlocked(),
            IsOnTrack = asin.GetOverallProgress() > 50 && !asin.IsBlocked(),
            EstimatedCompletion = DateTime.UtcNow.AddDays(Math.Ceiling((100 - asin.GetOverallProgress()) / 10)),
            TotalElapsedTime = DateTime.UtcNow - asin.CreatedAt,
            CriticalPath = DetermineCriticalPath(asin),
            Status = asin.IsComplete() ? "Complete" : asin.IsBlocked() ? "Blocked" : "In Progress"
        };
    }

    private async Task<List<WorkflowDetail>> GenerateWorkflowDetailsAsync(ASIN asin, DateTime date)
    {
        var details = new List<WorkflowDetail>();

        foreach (var workflowStatus in asin.WorkflowStatuses)
        {
            details.Add(new WorkflowDetail
            {
                WorkflowType = workflowStatus.WorkflowType,
                CurrentStatus = workflowStatus.Status,
                CurrentStage = workflowStatus.Stage,
                TotalStages = workflowStatus.TotalStages,
                ProgressPercentage = workflowStatus.GetProgressPercentage(),
                StatusStartDate = workflowStatus.StatusDate,
                TimeInCurrentStatus = workflowStatus.GetTimeInCurrentStatus(),
                IsOnCriticalPath = workflowStatus.WorkflowType == WorkflowType.ListingOptimization
            });
        }

        return details;
    }

    private async Task<List<Milestone>> GenerateMilestonesAsync(ASIN asin, DateTime date)
    {
        var milestones = new List<Milestone>();

        foreach (var workflowStatus in asin.WorkflowStatuses)
        {
            if (workflowStatus.IsComplete())
            {
                milestones.Add(new Milestone
                {
                    Name = $"{workflowStatus.WorkflowType} Completion",
                    ActualDate = workflowStatus.StatusDate,
                    IsCompleted = true
                });
            }
        }

        return milestones.OrderBy(m => m.ActualDate).ToList();
    }

    private async Task<Timeline> GenerateTimelineAsync(ASIN asin, DateTime date)
    {
        var events = new List<TimelineEvent>();

        foreach (var workflowStatus in asin.WorkflowStatuses)
        {
            events.Add(new TimelineEvent
            {
                Date = workflowStatus.CreatedAt,
                EventType = "Workflow Started",
                Description = $"{workflowStatus.WorkflowType} workflow initiated",
                WorkflowType = workflowStatus.WorkflowType
            });

            if (workflowStatus.LastStatusChange.HasValue)
            {
                events.Add(new TimelineEvent
                {
                    Date = workflowStatus.LastStatusChange.Value,
                    EventType = "Status Change",
                    Description = $"Status changed to {workflowStatus.Status}",
                    WorkflowType = workflowStatus.WorkflowType
                });
            }
        }

        return new Timeline
        {
            StartDate = asin.CreatedAt,
            Events = events.OrderBy(e => e.Date).ToList(),
            ProgressPercentage = asin.GetOverallProgress()
        };
    }

    private async Task<List<string>> GenerateASINIssuesAsync(ASIN asin)
    {
        var issues = new List<string>();

        if (asin.IsBlocked())
        {
            issues.Add("ASIN is currently blocked");
        }

        foreach (var workflowStatus in asin.WorkflowStatuses.Where(ws => ws.IsBlocked()))
        {
            issues.Add($"{workflowStatus.WorkflowType} workflow is blocked");
        }

        return issues;
    }

    private async Task<List<string>> GenerateASINRecommendationsAsync(ASIN asin)
    {
        var analysis = await _bottleneckDetector.AnalyzeASINBottlenecksAsync(asin);
        var recommendations = await _bottleneckDetector.GenerateRecommendationsAsync(analysis);

        return recommendations.Select(r => r.Title).ToList();
    }

    private async Task<ClientOverview> GenerateClientOverviewAsync(string portfolioId, DateTime periodStart, DateTime periodEnd)
    {
        // Placeholder implementation
        await Task.Delay(10);
        return new ClientOverview
        {
            TotalASINs = 100,
            NewASINsThisPeriod = 15,
            CompletedASINsThisPeriod = 8,
            TotalCompletedASINs = 45,
            CompletionPercentage = 45.0,
            OverallStatus = "On Track",
            PerformanceSummary = "Good progress with some bottlenecks in PPC workflow"
        };
    }

    private async Task<List<ClientMetric>> GenerateClientMetricsAsync(string portfolioId, DateTime periodStart, DateTime periodEnd)
    {
        // Placeholder implementation
        await Task.Delay(10);
        return new List<ClientMetric>();
    }

    private async Task<List<ClientAchievement>> GenerateClientAchievementsAsync(string portfolioId, DateTime periodStart, DateTime periodEnd)
    {
        // Placeholder implementation
        await Task.Delay(10);
        return new List<ClientAchievement>();
    }

    private async Task<List<ClientIssue>> GenerateClientIssuesAsync(string portfolioId, DateTime periodStart, DateTime periodEnd)
    {
        // Placeholder implementation
        await Task.Delay(10);
        return new List<ClientIssue>();
    }

    private async Task<ClientForecast> GenerateClientForecastAsync(string portfolioId, DateTime periodEnd)
    {
        // Placeholder implementation
        await Task.Delay(10);
        return new ClientForecast
        {
            NextMilestoneDate = periodEnd.AddDays(14),
            ExpectedCompletionsNextPeriod = 12,
            EstimatedProjectCompletion = periodEnd.AddDays(90),
            ExpectedCompletionPercentage = 65.0
        };
    }

    private async Task<List<string>> GenerateClientNextStepsAsync(string portfolioId)
    {
        // Placeholder implementation
        await Task.Delay(10);
        return new List<string>
        {
            "Resolve PPC workflow bottlenecks",
            "Accelerate listing optimization for top-performing clusters",
            "Schedule weekly progress reviews"
        };
    }

    private string GetPerformanceRating(ASIN asin)
    {
        var progress = asin.GetOverallProgress();
        if (asin.IsBlocked()) return "Blocked";
        if (progress >= 80) return "Excellent";
        if (progress >= 60) return "Good";
        if (progress >= 40) return "Fair";
        return "Poor";
    }

    private WorkflowType? DetermineCriticalPath(ASIN asin)
    {
        var listingStatus = asin.GetWorkflowStatus(WorkflowType.ListingOptimization);
        var ppcStatus = asin.GetWorkflowStatus(WorkflowType.PPCAdvertising);

        if (listingStatus?.IsComplete() == false && ppcStatus?.IsComplete() == true)
            return WorkflowType.ListingOptimization;
        
        if (ppcStatus?.IsComplete() == false && listingStatus?.IsComplete() == true)
            return WorkflowType.PPCAdvertising;

        return null;
    }
}
