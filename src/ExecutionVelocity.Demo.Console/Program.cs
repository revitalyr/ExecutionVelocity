using System;
using System.Threading.Tasks;
using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.Extensions;
using ExecutionVelocity.Core.Services;
using ExecutionVelocity.Core.ValueObjects;

namespace ExecutionVelocity.DemoConsole;

/// <summary>
/// Interactive console demo for the Execution Velocity Reporting System.
/// Demonstrates core functionality including ASIN management, velocity calculations,
/// bottleneck detection, and reporting.
/// </summary>
class Program
{
    private static Portfolio? _portfolio;
    private static VelocityEngine? _velocityEngine;
    private static BottleneckDetector? _bottleneckDetector;

    static async Task Main(string[] args)
    {
        InitializeSystem();
        
        PrintHeader();
        
        bool running = true;
        while (running)
        {
            PrintMenu();
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    await DisplayPortfolioOverview();
                    break;
                case "2":
                    await DisplayClusterDetails();
                    break;
                case "3":
                    await DisplayASINDetails();
                    break;
                case "4":
                    await CalculateVelocityMetrics();
                    break;
                case "5":
                    await DetectBottlenecks();
                    break;
                case "6":
                    await GenerateReport();
                    break;
                case "7":
                    AddSampleData();
                    break;
                case "0":
                    running = false;
                    PrintGoodbye();
                    break;
                default:
                    PrintError("Invalid option. Please try again.");
                    break;
            }
            
            if (running)
            {
                PrintContinue();
            }
        }
    }

    static void InitializeSystem()
    {
        _portfolio = new Portfolio("portfolio-1", "Demo Portfolio");
        _velocityEngine = new VelocityEngine();
        _bottleneckDetector = new BottleneckDetector();
        
        // Add some initial sample data
        AddSampleData();
    }

    static void PrintHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================");
        Console.WriteLine("        EXECUTION VELOCITY REPORTING SYSTEM - DEMO             ");
        Console.WriteLine("                    Version 1.0.0                               ");
        Console.WriteLine("================================================================");
        Console.ResetColor();
        Console.WriteLine();
    }

    static void PrintMenu()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n-----------------------------------------------------------------");
        Console.WriteLine("                        MAIN MENU                                ");
        Console.WriteLine("-----------------------------------------------------------------");
        Console.ResetColor();
        Console.WriteLine("  1. Portfolio Overview                                         ");
        Console.WriteLine("  2. Cluster Details                                            ");
        Console.WriteLine("  3. ASIN Details                                               ");
        Console.WriteLine("  4. Velocity Metrics                                           ");
        Console.WriteLine("  5. Bottleneck Detection                                       ");
        Console.WriteLine("  6. Generate Report                                            ");
        Console.WriteLine("  7. Add Sample Data                                            ");
        Console.WriteLine("  0. Exit                                                       ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("-----------------------------------------------------------------");
        Console.ResetColor();
        Console.Write("\n  Select an option: ");
    }

    static async Task DisplayPortfolioOverview()
    {
        PrintSectionHeader("PORTFOLIO OVERVIEW");
        
        if (_portfolio == null)
        {
            PrintError("No portfolio loaded.");
            return;
        }

        Console.WriteLine($"\n  Portfolio: {_portfolio.Name}");
        Console.WriteLine($"  ID: {_portfolio.Id}");
        Console.WriteLine($"  Created: {_portfolio.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"  Last Updated: {_portfolio.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
        
        Console.WriteLine($"\n  Clusters: {_portfolio.Clusters.Count}");
        Console.WriteLine($"  Total ASINs: {_portfolio.GetASINCount()}");
        Console.WriteLine($"  Completed ASINs: {_portfolio.GetCompletedASINCount()}");
        Console.WriteLine($"  Blocked ASINs: {_portfolio.GetBlockedASINCount()}");
        
        var completionRate = _portfolio.GetASINCount() > 0 
            ? (double)_portfolio.GetCompletedASINCount() / _portfolio.GetASINCount() * 100 
            : 0;
        
        PrintMetric("Completion Rate", $"{completionRate:F1}%", completionRate >= 70 ? ConsoleColor.Green : ConsoleColor.Yellow);
        
        await Task.CompletedTask;
    }

    static async Task DisplayClusterDetails()
    {
        PrintSectionHeader("CLUSTER DETAILS");
        
        if (_portfolio == null || _portfolio.Clusters.Count == 0)
        {
            PrintError("No clusters available. Use option 7 to add sample data.");
            return;
        }

        foreach (var cluster in _portfolio.Clusters)
        {
            Console.WriteLine($"\n  +-- Cluster: {cluster.Name} ----------------------");
            Console.WriteLine($"  | ID: {cluster.Id}");
            Console.WriteLine($"  | ASINs: {cluster.GetASINCount()}");
            Console.WriteLine($"  | Completed: {cluster.GetCompletedASINCount()}");
            Console.WriteLine($"  | Blocked: {cluster.GetBlockedASINCount()}");
            
            var completionRate = cluster.GetASINCount() > 0 
                ? (double)cluster.GetCompletedASINCount() / cluster.GetASINCount() * 100 
                : 0;
            Console.WriteLine($"  | Completion: {completionRate:F1}%");
            Console.WriteLine("  +----------------------------------------------");
        }
        
        await Task.CompletedTask;
    }

    static async Task DisplayASINDetails()
    {
        PrintSectionHeader("ASIN DETAILS");
        
        if (_portfolio == null || _portfolio.Clusters.Count == 0)
        {
            PrintError("No ASINs available. Use option 7 to add sample data.");
            return;
        }

        foreach (var cluster in _portfolio.Clusters)
        {
            Console.WriteLine($"\n  Cluster: {cluster.Name}");
            Console.WriteLine("  " + new string('-', 50));
            
            foreach (var asin in cluster.ASINs)
            {
                var statusIcon = asin.IsComplete() ? "[DONE]" : asin.IsBlocked() ? "[BLOCK]" : "[PROG]";
                Console.WriteLine($"    {statusIcon} {asin.Value} - {asin.Title}");
                Console.WriteLine($"         Progress: {asin.GetOverallProgress()}%");
                Console.WriteLine($"         Status: {(asin.IsComplete() ? "Complete" : asin.IsBlocked() ? "Blocked" : "In Progress")}");
                
                foreach (var workflow in asin.WorkflowStatuses)
                {
                    var wfStatus = workflow.Status.ToString();
                    var wfProgress = workflow.GetProgressPercentage();
                    Console.WriteLine($"         +-- {workflow.WorkflowType}: {wfStatus} ({wfProgress}%)");
                }
            }
        }
        
        await Task.CompletedTask;
    }

    static async Task CalculateVelocityMetrics()
    {
        PrintSectionHeader("VELOCITY METRICS");
        
        if (_velocityEngine == null || _portfolio == null)
        {
            PrintError("System not initialized.");
            return;
        }

        var fromDate = DateTime.UtcNow.AddDays(-30);
        var toDate = DateTime.UtcNow;

        Console.WriteLine($"\n  Calculating metrics for period: {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}");
        Console.WriteLine();

        // Portfolio velocity
        var portfolioMetrics = await _velocityEngine.CalculatePortfolioVelocityAsync(
            _portfolio.Id, fromDate, toDate);
        
        Console.WriteLine("  Portfolio Velocity:");
        PrintMetric("  Average Velocity", $"{portfolioMetrics.AverageVelocity:F2}", ConsoleColor.Cyan);
        PrintMetric("  Throughput", $"{portfolioMetrics.Throughput} items", ConsoleColor.Cyan);
        PrintMetric("  Efficiency", $"{portfolioMetrics.Efficiency:F1}%", ConsoleColor.Cyan);
        PrintMetric("  Predictability", $"{portfolioMetrics.Predictability:F1}%", ConsoleColor.Cyan);

        // Cluster velocity
        foreach (var cluster in _portfolio.Clusters)
        {
            var clusterMetrics = await _velocityEngine.CalculateClusterVelocityAsync(
                cluster.Id, fromDate, toDate);
            
            Console.WriteLine($"\n  Cluster: {cluster.Name}");
            PrintMetric("  Velocity", $"{clusterMetrics.AverageVelocity:F2}", ConsoleColor.Yellow);
            PrintMetric("  Throughput", $"{clusterMetrics.Throughput} items", ConsoleColor.Yellow);
        }

        // Burn-up data
        var burnUpData = await _velocityEngine.GenerateBurnUpDataAsync(
            _portfolio.Id, EntityType.Portfolio, fromDate, toDate);
        
        Console.WriteLine("\n  Burn-Up Progress:");
        foreach (var point in burnUpData.Points)
        {
            var bar = GenerateProgressBar(point.ProgressPercentage, 20);
            Console.WriteLine($"     {point.Date:MM-dd}: [{bar}] {point.ProgressPercentage:F0}%");
        }
    }

    static async Task DetectBottlenecks()
    {
        PrintSectionHeader("BOTTLENECK DETECTION");
        
        if (_bottleneckDetector == null || _portfolio == null)
        {
            PrintError("System not initialized.");
            return;
        }

        var blockedCount = _portfolio.GetBlockedASINCount();
        
        if (blockedCount == 0)
        {
            PrintSuccess("No bottlenecks detected! All ASINs are progressing smoothly.");
            return;
        }

        Console.WriteLine($"\n  Detected {blockedCount} blocked ASIN(s):\n");

        foreach (var cluster in _portfolio.Clusters)
        {
            foreach (var asin in cluster.ASINs)
            {
                if (asin.IsBlocked())
                {
                    Console.WriteLine($"  [BLOCKED] {asin.Value} - {asin.Title}");
                    
                    var analysis = await _bottleneckDetector.AnalyzeASINBottlenecksAsync(asin);
                    
                    foreach (var insight in analysis.Insights)
                    {
                        Console.WriteLine($"     Insight: {insight}");
                    }
                    
                    var recommendations = await _bottleneckDetector.GenerateRecommendationsAsync(analysis);
                    foreach (var rec in recommendations)
                    {
                        Console.WriteLine($"     Recommendation: {rec.Title}: {rec.Description}");
                    }
                }
            }
        }
    }

    static async Task GenerateReport()
    {
        PrintSectionHeader("REPORT GENERATION");
        
        if (_portfolio == null)
        {
            PrintError("No portfolio loaded.");
            return;
        }

        Console.WriteLine("\n  Generating executive summary report...\n");

        await Task.Delay(500); // Simulate report generation

        Console.WriteLine("  ================================================================");
        Console.WriteLine("                EXECUTIVE SUMMARY REPORT                         ");
        Console.WriteLine("  ================================================================");
        Console.WriteLine($"  Portfolio: {_portfolio.Name}");
        Console.WriteLine($"  Report Date: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine("  ----------------------------------------------------------------");
        Console.WriteLine($"  Total ASINs: {_portfolio.GetASINCount()}");
        Console.WriteLine($"  Completed: {_portfolio.GetCompletedASINCount()}");
        Console.WriteLine($"  In Progress: {_portfolio.GetASINCount() - _portfolio.GetCompletedASINCount() - _portfolio.GetBlockedASINCount()}");
        Console.WriteLine($"  Blocked: {_portfolio.GetBlockedASINCount()}");
        
        var completionRate = _portfolio.GetASINCount() > 0 
            ? (double)_portfolio.GetCompletedASINCount() / _portfolio.GetASINCount() * 100 
            : 0;
        Console.WriteLine($"  Completion Rate: {completionRate:F1}%");
        Console.WriteLine("  ================================================================");
        
        PrintSuccess("\n  Report generated successfully!");
    }

    static void AddSampleData()
    {
        if (_portfolio == null) return;

        // Clear existing clusters if any
        if (_portfolio.Clusters.Count > 0)
        {
            Console.WriteLine("  Sample data already loaded.");
            return;
        }

        // Create clusters
        var electronicsCluster = new Cluster("cluster-1", "Electronics", _portfolio.Id);
        var booksCluster = new Cluster("cluster-2", "Books", _portfolio.Id);

        // Create ASINs for Electronics cluster
        var headphonesASIN = new ASIN("asin-1", "B08N5WRWNW", electronicsCluster.Id, _portfolio.Id, 
            "Wireless Headphones Pro");
        headphonesASIN.AddWorkflowStatus(new WorkflowStatus("ws-1", headphonesASIN.Id, 
            WorkflowType.ListingOptimization, ExecutionStatus.Done, 5, 5));
        headphonesASIN.AddWorkflowStatus(new WorkflowStatus("ws-2", headphonesASIN.Id, 
            WorkflowType.PPCAdvertising, ExecutionStatus.Done, 4, 4));

        var smartwatchASIN = new ASIN("asin-2", "B09J1Z7G1K", electronicsCluster.Id, _portfolio.Id, 
            "Smart Watch Ultra");
        smartwatchASIN.AddWorkflowStatus(new WorkflowStatus("ws-3", smartwatchASIN.Id, 
            WorkflowType.ListingOptimization, ExecutionStatus.InProgress, 3, 5));
        smartwatchASIN.AddWorkflowStatus(new WorkflowStatus("ws-4", smartwatchASIN.Id, 
            WorkflowType.PPCAdvertising, ExecutionStatus.NotStarted, 0, 4));

        electronicsCluster.AddASIN(headphonesASIN);
        electronicsCluster.AddASIN(smartwatchASIN);

        // Create ASINs for Books cluster
        var programmingBookASIN = new ASIN("asin-3", "B09B3WHKZ7", booksCluster.Id, _portfolio.Id, 
            "Advanced Programming Guide");
        programmingBookASIN.AddWorkflowStatus(new WorkflowStatus("ws-5", programmingBookASIN.Id, 
            WorkflowType.ListingOptimization, ExecutionStatus.Blocked, 2, 5));
        programmingBookASIN.AddWorkflowStatus(new WorkflowStatus("ws-6", programmingBookASIN.Id, 
            WorkflowType.PPCAdvertising, ExecutionStatus.NotStarted, 0, 4));

        var novelBookASIN = new ASIN("asin-4", "B08X7W4VQ8", booksCluster.Id, _portfolio.Id, 
            "Bestselling Novel Collection");
        novelBookASIN.AddWorkflowStatus(new WorkflowStatus("ws-7", novelBookASIN.Id, 
            WorkflowType.ListingOptimization, ExecutionStatus.Done, 5, 5));
        novelBookASIN.AddWorkflowStatus(new WorkflowStatus("ws-8", novelBookASIN.Id, 
            WorkflowType.PPCAdvertising, ExecutionStatus.InProgress, 2, 4));

        booksCluster.AddASIN(programmingBookASIN);
        booksCluster.AddASIN(novelBookASIN);

        // Add clusters to portfolio
        _portfolio.AddCluster(electronicsCluster);
        _portfolio.AddCluster(booksCluster);

        PrintSuccess("Sample data added successfully!");
        PrintInfo($"  Added 2 clusters with 4 ASINs to portfolio '{_portfolio.Name}'");
    }

    static void PrintSectionHeader(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  {title}");
        Console.WriteLine("  " + new string('=', 50));
        Console.ResetColor();
    }

    static void PrintMetric(string label, string value, ConsoleColor color)
    {
        Console.Write($"  {label}: ");
        Console.ForegroundColor = color;
        Console.WriteLine(value);
        Console.ResetColor();
    }

    static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  {message}");
        Console.ResetColor();
    }

    static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n  [ERROR] {message}");
        Console.ResetColor();
    }

    static void PrintInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"  {message}");
        Console.ResetColor();
    }

    static void PrintContinue()
    {
        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey(true);
    }

    static void PrintGoodbye()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n  ================================================================");
        Console.WriteLine("           Thank you for using Execution Velocity!               ");
        Console.WriteLine("                        Goodbye!                                 ");
        Console.WriteLine("  ================================================================");
        Console.ResetColor();
    }

    static string GenerateProgressBar(double percentage, int width)
    {
        var filled = (int)(percentage / 100 * width);
        var empty = width - filled;
        return new string('#', filled) + new string('-', empty);
    }
}