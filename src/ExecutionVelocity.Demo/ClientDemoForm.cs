using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.Extensions;
using ExecutionVelocity.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace ExecutionVelocity.DemoGUI;

public partial class ClientDemoForm : Form
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ClientDemoForm> _logger;
    private readonly List<ASIN> _asins = new();
    private readonly List<Cluster> _clusters = new();
    private readonly List<Portfolio> _portfolios = new();

    private TabControl tabControl;
    private TabPage overviewTab;
    private TabPage portfolioTab;
    private TabPage performanceTab;
    private TabPage insightsTab;

    // Overview controls
    private Panel overviewPanel;
    private Label lblWelcome;
    private Label lblSystemStatus;
    private Control lblTotalProjects;
    private Control lblActiveWorkflows;
    private Control lblCompletionRate;
    private ProgressBar mainProgressBar;

    // Portfolio controls
    private Panel portfolioPanel;
    private DataGridView portfolioGrid;
    private Button btnRefreshPortfolio;
    private Label lblPortfolioMetrics;

    // Performance controls
    private Panel performancePanel;
    // private Chart performanceChart;  // Chart control commented out - DataVisualization not available in .NET 6+
    private DataGridView performanceGrid;
    private ComboBox cmbTimeRange;

    // Insights controls
    private Panel insightsPanel;
    private RichTextBox txtInsights;
    private Button btnGenerateInsights;
    private Panel metricsPanel;

    public ClientDemoForm(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _logger = serviceProvider.GetRequiredService<ILogger<ClientDemoForm>>();
        
        InitializeComponent();
        LoadClientDemoData();
        SetupProfessionalStyling();
    }

    private void InitializeComponent()
    {
        Text = "Execution Velocity Reporting System - Client Demo";
        Size = new Size(1400, 900);
        StartPosition = FormStartPosition.CenterScreen;
        Icon = SystemIcons.Application;
        BackColor = Color.FromArgb(240, 240, 245);

        CreateTabControl();
        CreateOverviewTab();
        CreatePortfolioTab();
        CreatePerformanceTab();
        CreateInsightsTab();
    }

    private void CreateTabControl()
    {
        tabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            BackColor = Color.White,
            Appearance = TabAppearance.FlatButtons,
            ItemSize = new Size(120, 40)
        };

        overviewTab = new TabPage("📊 Overview");
        portfolioTab = new TabPage("📁 Portfolio");
        performanceTab = new TabPage("📈 Performance");
        insightsTab = new TabPage("💡 Insights");

        tabControl.TabPages.Add(overviewTab);
        tabControl.TabPages.Add(portfolioTab);
        tabControl.TabPages.Add(performanceTab);
        tabControl.TabPages.Add(insightsTab);

        Controls.Add(tabControl);
    }

    private void CreateOverviewTab()
    {
        overviewPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30),
            BackColor = Color.White
        };

        // Welcome Section
        lblWelcome = new Label
        {
            Text = "🚀 Welcome to Execution Velocity Reporting System",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            Location = new Point(30, 20),
            AutoSize = true,
            ForeColor = Color.FromArgb(0, 120, 215)
        };

        lblSystemStatus = new Label
        {
            Text = "✅ System Status: Operational | Last Updated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            Font = new Font("Segoe UI", 11F),
            Location = new Point(30, 60),
            AutoSize = true,
            ForeColor = Color.FromArgb(40, 167, 69)
        };

        // Key Metrics Panel
        var metricsContainer = new Panel
        {
            Location = new Point(30, 100),
            Size = new Size(1300, 200),
            BorderStyle = BorderStyle.None,
            BackColor = Color.White
        };

        lblTotalProjects = CreateMetricCard("Total Projects", "2", "📁", Color.FromArgb(52, 152, 219), 20, 20);
        lblActiveWorkflows = CreateMetricCard("Active Workflows", "6", "⚡", Color.FromArgb(46, 204, 113), 340, 20);
        lblCompletionRate = CreateMetricCard("Completion Rate", "67%", "✅", Color.FromArgb(155, 89, 182), 660, 20);
        
        metricsContainer.Controls.AddRange(new Control[] { lblTotalProjects, lblActiveWorkflows, lblCompletionRate });

        // Progress Section
        var progressSection = new Panel
        {
            Location = new Point(30, 320),
            Size = new Size(1300, 100),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(248, 249, 250)
        };

        var progressLabel = new Label
        {
            Text = "Overall Portfolio Progress",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Location = new Point(20, 20),
            AutoSize = true
        };

        mainProgressBar = new ProgressBar
        {
            Location = new Point(20, 50),
            Size = new Size(1260, 30),
            Style = ProgressBarStyle.Continuous,
            Value = 67
        };

        progressSection.Controls.AddRange(new Control[] { progressLabel, mainProgressBar });

        // Recent Activity
        var activityPanel = new Panel
        {
            Location = new Point(30, 440),
            Size = new Size(1300, 350),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };

        var activityLabel = new Label
        {
            Text = "📊 Recent Activity & Achievements",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Location = new Point(20, 15),
            AutoSize = true
        };

        var activityGrid = CreateActivityGrid();
        activityPanel.Controls.AddRange(new Control[] { activityLabel, activityGrid });

        overviewPanel.Controls.AddRange(new Control[] 
        { 
            lblWelcome, lblSystemStatus, metricsContainer, 
            progressSection, activityPanel 
        });

        overviewTab.Controls.Add(overviewPanel);
    }

    private Panel CreateMetricCard(string title, string value, string icon, Color color, int x, int y)
    {
        var card = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(300, 150),
            BorderStyle = BorderStyle.None,
            BackColor = color,
            Cursor = Cursors.Hand
        };

        var iconLabel = new Label
        {
            Text = icon,
            Font = new Font("Segoe UI", 32F),
            Location = new Point(20, 20),
            AutoSize = true,
            ForeColor = Color.White
        };

        var titleLabel = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 12F),
            Location = new Point(20, 70),
            AutoSize = true,
            ForeColor = Color.White
        };

        var valueLabel = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            Location = new Point(20, 95),
            AutoSize = true,
            ForeColor = Color.White
        };

        card.Controls.AddRange(new Control[] { iconLabel, titleLabel, valueLabel });
        return card;
    }

    private DataGridView CreateActivityGrid()
    {
        var grid = new DataGridView
        {
            Location = new Point(20, 50),
            Size = new Size(1260, 280),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None
        };

        grid.Columns.Add("Date", "Date");
        grid.Columns.Add("Activity", "Activity");
        grid.Columns.Add("Impact", "Impact");
        grid.Columns.Add("Status", "Status");

        // Add sample data
        grid.Rows.Add(DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd"), "New ASIN Added: Wireless Headphones Pro", "High", "✅ Completed");
        grid.Rows.Add(DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"), "Cluster Performance Review", "Medium", "📊 In Progress");
        grid.Rows.Add(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), "Bottleneck Resolution: Programming Guide", "High", "🎯 Resolved");
        grid.Rows.Add(DateTime.Now.ToString("yyyy-MM-dd"), "Executive Report Generated", "Medium", "📈 Generated");

        // Style the grid
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 245);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

        return grid;
    }

    private void CreatePortfolioTab()
    {
        portfolioPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30),
            BackColor = Color.White
        };

        var titleLabel = new Label
        {
            Text = "📁 Portfolio Overview",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            Location = new Point(20, 20),
            AutoSize = true,
            ForeColor = Color.FromArgb(44, 62, 80)
        };

        lblPortfolioMetrics = new Label
        {
            Text = "Total Value: $2.4M | Active Projects: 2 | Completion Rate: 67%",
            Font = new Font("Segoe UI", 12F),
            Location = new Point(20, 60),
            AutoSize = true,
            ForeColor = Color.FromArgb(52, 73, 94)
        };

        btnRefreshPortfolio = new Button
        {
            Text = "🔄 Refresh Data",
            Location = new Point(1150, 55),
            Size = new Size(120, 35),
            BackColor = Color.FromArgb(52, 152, 219),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F)
        };

        portfolioGrid = new DataGridView
        {
            Location = new Point(20, 100),
            Size = new Size(1300, 600),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            BackgroundColor = Color.White
        };

        SetupPortfolioGrid();

        portfolioPanel.Controls.AddRange(new Control[] { titleLabel, lblPortfolioMetrics, btnRefreshPortfolio, portfolioGrid });
        portfolioTab.Controls.Add(portfolioPanel);
    }

    private void SetupPortfolioGrid()
    {
        portfolioGrid.Columns.Add("PortfolioName", "Portfolio Name");
        portfolioGrid.Columns.Add("ClusterCount", "Clusters");
        portfolioGrid.Columns.Add("ASINCount", "Total ASINs");
        portfolioGrid.Columns.Add("CompletedASINs", "Completed");
        portfolioGrid.Columns.Add("CompletionRate", "Completion %");
        portfolioGrid.Columns.Add("TotalValue", "Portfolio Value");
        portfolioGrid.Columns.Add("Status", "Status");
        portfolioGrid.Columns.Add("LastUpdated", "Last Updated");

        // Add sample data
        portfolioGrid.Rows.Add("Tech Portfolio", 2, 3, 2, "66.7", "$1.8M", "🟢 On Track", DateTime.Now.ToString("yyyy-MM-dd"));
        portfolioGrid.Rows.Add("Retail Portfolio", 1, 2, 1, "50.0", "$600K", "🟡 Needs Attention", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"));

        portfolioGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        portfolioGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        portfolioGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 245);
        portfolioGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
    }

    private void CreatePerformanceTab()
    {
        performancePanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30),
            BackColor = Color.White
        };

        var titleLabel = new Label
        {
            Text = "📈 Performance Analytics",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            Location = new Point(20, 20),
            AutoSize = true,
            ForeColor = Color.FromArgb(44, 62, 80)
        };

        var timeRangeLabel = new Label
        {
            Text = "Time Range:",
            Location = new Point(20, 60),
            AutoSize = true,
            Font = new Font("Segoe UI", 11F)
        };

        cmbTimeRange = new ComboBox
        {
            Location = new Point(120, 57),
            Size = new Size(150, 30),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F)
        };
        cmbTimeRange.Items.AddRange(new[] { "Last 7 Days", "Last 30 Days", "Last Quarter", "Last Year" });
        cmbTimeRange.SelectedIndex = 1;

        // Performance Chart (placeholder)
        var chartPanel = new Panel
        {
            Location = new Point(20, 100),
            Size = new Size(850, 400),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(248, 249, 250)
        };

        var chartLabel = new Label
        {
            Text = "📊 Velocity & Completion Trends\n\n🔹 Velocity: 85% (↑ 12% from last month)\n🔹 Completion Rate: 67% (↑ 8% from last month)\n🔹 Average Cycle Time: 4.2 days (↓ 1.1 days from last month)",
            Font = new Font("Segoe UI", 12F),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
        };
        chartPanel.Controls.Add(chartLabel);

        // Performance Metrics Grid
        performanceGrid = new DataGridView
        {
            Location = new Point(890, 100),
            Size = new Size(430, 400),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            BackgroundColor = Color.White
        };

        SetupPerformanceGrid();

        performancePanel.Controls.AddRange(new Control[] 
        { 
            titleLabel, timeRangeLabel, cmbTimeRange, chartPanel, performanceGrid 
        });

        performanceTab.Controls.Add(performancePanel);
    }

    private void SetupPerformanceGrid()
    {
        performanceGrid.Columns.Add("Metric", "Metric");
        performanceGrid.Columns.Add("Current", "Current");
        performanceGrid.Columns.Add("Target", "Target");
        performanceGrid.Columns.Add("Variance", "Variance");
        performanceGrid.Columns.Add("Trend", "Trend");

        performanceGrid.Rows.Add("Velocity", "85%", "80%", "+5%", "📈 Up");
        performanceGrid.Rows.Add("Completion Rate", "67%", "70%", "-3%", "📉 Down");
        performanceGrid.Rows.Add("Cycle Time", "4.2 days", "5.0 days", "-0.8 days", "📈 Improved");
        performanceGrid.Rows.Add("Throughput", "12/week", "10/week", "+20%", "📈 Up");
        performanceGrid.Rows.Add("Quality Score", "94%", "90%", "+4%", "📈 Up");

        performanceGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        performanceGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        performanceGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 245);
        performanceGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
    }

    private void CreateInsightsTab()
    {
        insightsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30),
            BackColor = Color.White
        };

        var titleLabel = new Label
        {
            Text = "💡 AI-Powered Insights & Recommendations",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            Location = new Point(20, 20),
            AutoSize = true,
            ForeColor = Color.FromArgb(44, 62, 80)
        };

        btnGenerateInsights = new Button
        {
            Text = "🔮 Generate New Insights",
            Location = new Point(1150, 15),
            Size = new Size(150, 40),
            BackColor = Color.FromArgb(155, 89, 182),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold)
        };

        // Key Insights Panel
        metricsPanel = new Panel
        {
            Location = new Point(20, 70),
            Size = new Size(1300, 150),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(248, 249, 250)
        };

        var insightsTitle = new Label
        {
            Text = "🎯 Key Insights for This Week",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Location = new Point(20, 15),
            AutoSize = true
        };

        var insight1 = CreateInsightCard("🚀 High Velocity", "Electronics cluster showing 25% above average velocity", Color.FromArgb(46, 204, 113), 20, 50);
        var insight2 = CreateInsightCard("⚠️ Bottleneck Alert", "PPC workflow in Books cluster needs attention", Color.FromArgb(241, 196, 15), 440, 50);
        var insight3 = CreateInsightCard("📈 Trend Analysis", "Completion rate improving by 8% monthly", Color.FromArgb(52, 152, 219), 860, 50);

        metricsPanel.Controls.AddRange(new Control[] { insightsTitle, insight1, insight2, insight3 });

        // Detailed Insights Text
        txtInsights = new RichTextBox
        {
            Location = new Point(20, 240),
            Size = new Size(1300, 500),
            Font = new Font("Segoe UI", 11F),
            ReadOnly = true,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        LoadSampleInsights();

        insightsPanel.Controls.AddRange(new Control[] { titleLabel, btnGenerateInsights, metricsPanel, txtInsights });
        insightsTab.Controls.Add(insightsPanel);
    }

    private Panel CreateInsightCard(string title, string description, Color color, int x, int y)
    {
        var card = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(400, 80),
            BorderStyle = BorderStyle.None,
            BackColor = color
        };

        var titleLabel = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Location = new Point(15, 10),
            AutoSize = true,
            ForeColor = Color.White
        };

        var descLabel = new Label
        {
            Text = description,
            Font = new Font("Segoe UI", 10F),
            Location = new Point(15, 35),
            Size = new Size(370, 30),
            ForeColor = Color.White
        };

        card.Controls.AddRange(new Control[] { titleLabel, descLabel });
        return card;
    }

    private void LoadSampleInsights()
    {
        txtInsights.Clear();
        txtInsights.AppendText("📊 EXECUTIVE SUMMARY\n");
        txtInsights.AppendText("═".PadRight(80, '═') + "\n\n");
        txtInsights.AppendText("📈 PERFORMANCE HIGHLIGHTS\n");
        txtInsights.AppendText("• Overall portfolio velocity increased by 12% compared to last month\n");
        txtInsights.AppendText("• Completion rate improved from 59% to 67% (8% improvement)\n");
        txtInsights.AppendText("• Average cycle time reduced by 1.1 days (20% improvement)\n\n");
        
        txtInsights.AppendText("🎯 KEY ACHIEVEMENTS\n");
        txtInsights.AppendText("• Wireless Headphones Pro completed listing optimization ahead of schedule\n");
        txtInsights.AppendText("• Bottleneck in Programming Guide successfully resolved\n");
        txtInsights.AppendText("• Electronics cluster achieved 100% weekly target\n\n");
        
        txtInsights.AppendText("⚠️ AREAS REQUIRING ATTENTION\n");
        txtInsights.AppendText("• Books cluster PPC workflow showing 40% below average velocity\n");
        txtInsights.AppendText("• Smart Watch Ultra requires additional resources for completion\n");
        txtInsights.AppendText("• Cross-workflow dependencies causing delays in 2 ASINs\n\n");
        
        txtInsights.AppendText("💡 RECOMMENDATIONS\n");
        txtInsights.AppendText("1. Allocate additional resources to Books cluster PPC workflow\n");
        txtInsights.AppendText("2. Implement automated dependency tracking for cross-workflow items\n");
        txtInsights.AppendText("3. Schedule weekly velocity reviews for at-risk ASINs\n");
        txtInsights.AppendText("4. Consider workflow optimization for Smart Watch Ultra\n\n");
        
        txtInsights.AppendText("🔮 PREDICTIVE ANALYSIS\n");
        txtInsights.AppendText("• Expected completion rate by month-end: 72%\n");
        txtInsights.AppendText("• Projected velocity improvement: +15%\n");
        txtInsights.AppendText("• Risk of missing quarterly targets: 15%\n");
    }

    private void LoadClientDemoData()
    {
        try
        {
            // Create sample portfolio
            var portfolio = new Portfolio("portfolio-1", "Tech Portfolio");
            portfolio.UpdateDescription("Technology and electronics products");
            _portfolios.Add(portfolio);

            // Create sample clusters
            var cluster1 = new Cluster("cluster-1", "Electronics", portfolio.Id);
            cluster1.UpdateDescription("Consumer electronics and gadgets");
            var cluster2 = new Cluster("cluster-2", "Books", portfolio.Id);
            cluster2.UpdateDescription("Technical books and guides");

            // Create sample ASINs
            var asin1 = new ASIN("asin-1", "B08N5WRWNW", cluster1.Id, portfolio.Id, "Wireless Headphones Pro");
            var asin2 = new ASIN("asin-2", "B07XJ8C8F5", cluster1.Id, portfolio.Id, "Smart Watch Ultra");
            var asin3 = new ASIN("asin-3", "B08Z5V7R2T", cluster2.Id, portfolio.Id, "Programming Guide C#");

            // Add workflow statuses with realistic data
            asin1.AddWorkflowStatus(new WorkflowStatus("ws-1", asin1.Id, WorkflowType.ListingOptimization, ExecutionStatus.Done, 5, 5));
            asin1.AddWorkflowStatus(new WorkflowStatus("ws-2", asin1.Id, WorkflowType.PPCAdvertising, ExecutionStatus.InProgress, 3, 4));

            asin2.AddWorkflowStatus(new WorkflowStatus("ws-3", asin2.Id, WorkflowType.ListingOptimization, ExecutionStatus.InProgress, 3, 5));
            asin2.AddWorkflowStatus(new WorkflowStatus("ws-4", asin2.Id, WorkflowType.PPCAdvertising, ExecutionStatus.Backlog, 0, 4));

            asin3.AddWorkflowStatus(new WorkflowStatus("ws-5", asin3.Id, WorkflowType.ListingOptimization, ExecutionStatus.Done, 5, 5));
            asin3.AddWorkflowStatus(new WorkflowStatus("ws-6", asin3.Id, WorkflowType.PPCAdvertising, ExecutionStatus.InProgress, 2, 4));

            // Add ASINs to clusters
            cluster1.AddASIN(asin1);
            cluster1.AddASIN(asin2);
            cluster2.AddASIN(asin3);

            // Add clusters to portfolio
            portfolio.AddCluster(cluster1);
            portfolio.AddCluster(cluster2);

            _clusters.AddRange(new[] { cluster1, cluster2 });
            _asins.AddRange(new[] { asin1, asin2, asin3 });

            _logger.LogInformation("Client demo data loaded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading client demo data");
            MessageBox.Show($"Error loading demo data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetupProfessionalStyling()
    {
        // Apply professional styling to all tabs
        foreach (TabPage tab in tabControl.TabPages)
        {
            tab.BackColor = Color.White;
            tab.Padding = new Padding(20);
        }

        // Set tab colors
        tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControl.DrawItem += (sender, e) =>
        {
            var tabRect = tabControl.GetTabRect(e.Index);
            var tabText = tabControl.TabPages[e.Index].Text;
            
            using (var brush = new SolidBrush(e.Index == tabControl.SelectedIndex ? Color.FromArgb(52, 152, 219) : Color.FromArgb(149, 165, 166)))
            using (var font = new Font("Segoe UI", 10F))
            {
                e.Graphics.DrawString(tabText, font, brush, tabRect.X + 10, tabRect.Y + 8);
            }
        };
    }
}
