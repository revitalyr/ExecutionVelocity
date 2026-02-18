using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.Extensions;
using ExecutionVelocity.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExecutionVelocity.DemoGUI;

public partial class MainForm : Form
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MainForm> _logger;
    private readonly List<ASIN> _asins = new();
    private readonly List<Cluster> _clusters = new();
    private readonly List<Portfolio> _portfolios = new();

    private TabControl tabControl;
    private TabPage dashboardTab;
    private TabPage asinsTab;
    private TabPage clustersTab;
    private TabPage reportsTab;

    // Dashboard controls
    private Panel dashboardPanel;
    private Label lblTotalASINsValue;
    private Label lblCompletedASINsValue;
    private Label lblCompletionRateValue;
    private Label lblAverageVelocityValue;
    private ProgressBar progressBar;

    // ASINs tab controls
    private DataGridView asinsGrid;
    private Button btnAddASIN;
    private Button btnRefreshASINs;
    private TextBox txtSearchASIN;

    // Clusters tab controls
    private DataGridView clustersGrid;
    private Button btnAddCluster;
    private Button btnRefreshClusters;

    // Reports tab controls
    private ComboBox cmbReportType;
    private ComboBox cmbEntity;
    private Button btnGenerateReport;
    private RichTextBox txtReportOutput;

    public MainForm(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _logger = serviceProvider.GetRequiredService<ILogger<MainForm>>();
        
        InitializeComponent();
        LoadSampleData();
    }

    private void InitializeComponent()
    {
        Text = "Execution Velocity Reporting System - Demo GUI";
        Size = new Size(1200, 800);
        StartPosition = FormStartPosition.CenterScreen;
        Icon = SystemIcons.Application;

        CreateTabControl();
        CreateDashboardTab();
        CreateASINsTab();
        CreateClustersTab();
        CreateReportsTab();
    }

    private void CreateTabControl()
    {
        tabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F)
        };

        dashboardTab = new TabPage("Dashboard");
        asinsTab = new TabPage("ASINs");
        clustersTab = new TabPage("Clusters");
        reportsTab = new TabPage("Reports");

        tabControl.TabPages.Add(dashboardTab);
        tabControl.TabPages.Add(asinsTab);
        tabControl.TabPages.Add(clustersTab);
        tabControl.TabPages.Add(reportsTab);

        Controls.Add(tabControl);
    }

    private void CreateDashboardTab()
    {
        dashboardPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20)
        };

        // Title
        var titleLabel = new Label
        {
            Text = "Execution Velocity Dashboard",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            Location = new Point(20, 20),
            AutoSize = true
        };
        dashboardPanel.Controls.Add(titleLabel);

        // Metrics Panel
        var metricsPanel = new Panel
        {
            Location = new Point(20, 70),
            Size = new Size(1100, 200),
            BorderStyle = BorderStyle.FixedSingle
        };

        // Metric Labels
        var pnlTotalASINs = CreateMetricPanel("Total ASINs:", "0", 20, 20, out lblTotalASINsValue);
        var pnlCompletedASINs = CreateMetricPanel("Completed ASINs:", "0", 20, 60, out lblCompletedASINsValue);
        var pnlCompletionRate = CreateMetricPanel("Completion Rate:", "0%", 20, 100, out lblCompletionRateValue);
        var pnlAverageVelocity = CreateMetricPanel("Average Velocity:", "0.0", 20, 140, out lblAverageVelocityValue);

        metricsPanel.Controls.AddRange(new Control[] { pnlTotalASINs, pnlCompletedASINs, pnlCompletionRate, pnlAverageVelocity });

        // Progress Bar
        progressBar = new ProgressBar
        {
            Location = new Point(20, 250),
            Size = new Size(1100, 30),
            Style = ProgressBarStyle.Continuous
        };

        // Chart Area (placeholder)
        var chartPanel = new Panel
        {
            Location = new Point(20, 300),
            Size = new Size(1100, 400),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.LightGray
        };

        var chartLabel = new Label
        {
            Text = "Velocity Chart (Demo - Integration with real charting library needed)",
            Font = new Font("Segoe UI", 12F),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        chartPanel.Controls.Add(chartLabel);

        dashboardPanel.Controls.AddRange(new Control[] { metricsPanel, progressBar, chartPanel });
        dashboardTab.Controls.Add(dashboardPanel);
    }

    private Panel CreateMetricPanel(string title, string value, int x, int y, out Label valueLabel)
    {
        var panel = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(250, 30),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };

        var titleLabel = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 9F),
            Location = new Point(10, 5),
            AutoSize = true
        };

        valueLabel = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Location = new Point(150, 5),
            AutoSize = true,
            ForeColor = Color.Blue
        };

        panel.Controls.AddRange(new Control[] { titleLabel, valueLabel });
        return panel;
    }

    private void CreateASINsTab()
    {
        // Search Panel
        var searchPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(10)
        };

        txtSearchASIN = new TextBox
        {
            Location = new Point(10, 15),
            Size = new Size(300, 25),
            Font = new Font("Segoe UI", 9F)
        };

        btnAddASIN = new Button
        {
            Text = "Add ASIN",
            Location = new Point(330, 15),
            Size = new Size(120, 25),
            BackColor = Color.LightGreen,
            FlatStyle = FlatStyle.Flat
        };
        btnAddASIN.Click += BtnAddASIN_Click;

        btnRefreshASINs = new Button
        {
            Text = "Refresh",
            Location = new Point(470, 15),
            Size = new Size(100, 25),
            BackColor = Color.LightBlue,
            FlatStyle = FlatStyle.Flat
        };
        btnRefreshASINs.Click += BtnRefreshASINs_Click;

        searchPanel.Controls.AddRange(new Control[] { txtSearchASIN, btnAddASIN, btnRefreshASINs });

        // Grid
        asinsGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        SetupASINsGrid();

        asinsTab.Controls.AddRange(new Control[] { searchPanel, asinsGrid });
    }

    private void SetupASINsGrid()
    {
        asinsGrid.Columns.Add("ASIN", "ASIN");
        asinsGrid.Columns.Add("Title", "Title");
        asinsGrid.Columns.Add("Cluster", "Cluster");
        asinsGrid.Columns.Add("Progress", "Progress %");
        asinsGrid.Columns.Add("ListingStatus", "Listing Status");
        asinsGrid.Columns.Add("PPCStatus", "PPC Status");
        asinsGrid.Columns.Add("IsBlocked", "Blocked");

        asinsGrid.Columns["Progress"].DefaultCellStyle.Format = "F1";
        asinsGrid.Columns["IsBlocked"].DefaultCellStyle.ForeColor = Color.Red;
    }

    private void CreateClustersTab()
    {
        // Button Panel
        var buttonPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(10)
        };

        btnAddCluster = new Button
        {
            Text = "Add Cluster",
            Location = new Point(10, 15),
            Size = new Size(140, 25),
            BackColor = Color.LightGreen,
            FlatStyle = FlatStyle.Flat
        };
        btnAddCluster.Click += BtnAddCluster_Click;

        btnRefreshClusters = new Button
        {
            Text = "Refresh",
            Location = new Point(170, 15),
            Size = new Size(100, 25),
            BackColor = Color.LightBlue,
            FlatStyle = FlatStyle.Flat
        };
        btnRefreshClusters.Click += BtnRefreshClusters_Click;

        buttonPanel.Controls.AddRange(new Control[] { btnAddCluster, btnRefreshClusters });

        // Grid
        clustersGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        SetupClustersGrid();

        clustersTab.Controls.AddRange(new Control[] { buttonPanel, clustersGrid });
    }

    private void SetupClustersGrid()
    {
        clustersGrid.Columns.Add("Name", "Cluster Name");
        clustersGrid.Columns.Add("TotalASINs", "Total ASINs");
        clustersGrid.Columns.Add("CompletedASINs", "Completed ASINs");
        clustersGrid.Columns.Add("CompletionRate", "Completion %");
        clustersGrid.Columns.Add("AverageVelocity", "Avg Velocity");
        clustersGrid.Columns.Add("Status", "Status");

        clustersGrid.Columns["CompletionRate"].DefaultCellStyle.Format = "F1";
        clustersGrid.Columns["AverageVelocity"].DefaultCellStyle.Format = "F2";
    }

    private void CreateReportsTab()
    {
        // Control Panel
        var controlPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 100,
            Padding = new Padding(20)
        };

        var lblReportType = new Label
        {
            Text = "Report Type:",
            Location = new Point(20, 15),
            AutoSize = true
        };

        cmbReportType = new ComboBox
        {
            Location = new Point(120, 12),
            Size = new Size(200, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbReportType.Items.AddRange(new[] { "Executive Report", "Cluster Report", "ASIN Report", "Client Report" });
        cmbReportType.SelectedIndex = 0;

        var lblEntity = new Label
        {
            Text = "Entity:",
            Location = new Point(350, 15),
            AutoSize = true
        };

        cmbEntity = new ComboBox
        {
            Location = new Point(420, 12),
            Size = new Size(200, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        btnGenerateReport = new Button
        {
            Text = "Generate Report",
            Location = new Point(650, 12),
            Size = new Size(150, 25),
            BackColor = Color.Orange,
            FlatStyle = FlatStyle.Flat
        };
        btnGenerateReport.Click += BtnGenerateReport_Click;

        controlPanel.Controls.AddRange(new Control[] { lblReportType, cmbReportType, lblEntity, cmbEntity, btnGenerateReport });

        // Report Output
        txtReportOutput = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 9F),
            ReadOnly = true,
            ScrollBars = RichTextBoxScrollBars.Vertical
        };

        reportsTab.Controls.AddRange(new Control[] { controlPanel, txtReportOutput });
    }

    private void LoadSampleData()
    {
        try
        {
            // Create sample portfolio
            var portfolio = new Portfolio("portfolio-1", "Demo Portfolio");
            _portfolios.Add(portfolio);

            // Create sample clusters
            var cluster1 = new Cluster("cluster-1", "Electronics", portfolio.Id);
            cluster1.UpdateDescription("Consumer electronics products");
            var cluster2 = new Cluster("cluster-2", "Books", portfolio.Id);
            cluster2.UpdateDescription("Books and media products");

            // Create sample ASINs
            var asin1 = new ASIN("asin-1", "B08N5WRWNW", cluster1.Id, portfolio.Id, "Wireless Headphones Pro");
            var asin2 = new ASIN("asin-2", "B07XJ8C8F5", cluster1.Id, portfolio.Id, "Smart Watch Ultra");
            var asin3 = new ASIN("asin-3", "B08Z5V7R2T", cluster2.Id, portfolio.Id, "Programming Guide C#");

            // Add workflow statuses
            asin1.AddWorkflowStatus(new WorkflowStatus("ws-1", asin1.Id, WorkflowType.ListingOptimization, ExecutionStatus.Done, 5, 5));
            asin1.AddWorkflowStatus(new WorkflowStatus("ws-2", asin1.Id, WorkflowType.PPCAdvertising, ExecutionStatus.InProgress, 3, 4));

            asin2.AddWorkflowStatus(new WorkflowStatus("ws-3", asin2.Id, WorkflowType.ListingOptimization, ExecutionStatus.InProgress, 3, 5));
            asin2.AddWorkflowStatus(new WorkflowStatus("ws-4", asin2.Id, WorkflowType.PPCAdvertising, ExecutionStatus.Backlog, 0, 4));

            asin3.AddWorkflowStatus(new WorkflowStatus("ws-5", asin3.Id, WorkflowType.ListingOptimization, ExecutionStatus.Review, 4, 5));
            asin3.AddWorkflowStatus(new WorkflowStatus("ws-6", asin3.Id, WorkflowType.PPCAdvertising, ExecutionStatus.Blocked, 2, 4));

            // Add ASINs to clusters
            cluster1.AddASIN(asin1);
            cluster1.AddASIN(asin2);
            cluster2.AddASIN(asin3);

            // Add clusters to portfolio
            portfolio.AddCluster(cluster1);
            portfolio.AddCluster(cluster2);

            _clusters.AddRange(new[] { cluster1, cluster2 });
            _asins.AddRange(new[] { asin1, asin2, asin3 });

            // Update UI
            UpdateDashboard();
            RefreshASINsGrid();
            RefreshClustersGrid();
            UpdateReportEntities();

            _logger.LogInformation("Sample data loaded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading sample data");
            MessageBox.Show($"Error loading sample data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateDashboard()
    {
        var totalASINs = _asins.Count;
        var completedASINs = _asins.Count(a => a.IsComplete());
        var completionRate = totalASINs > 0 ? (double)completedASINs / totalASINs * 100 : 0;
        var avgVelocity = _asins.Any() ? _asins.Average(a => a.GetOverallProgress()) : 0;

        lblTotalASINsValue.Text = totalASINs.ToString();
        lblCompletedASINsValue.Text = completedASINs.ToString();
        lblCompletionRateValue.Text = $"{completionRate:F1}%";
        lblAverageVelocityValue.Text = $"{avgVelocity:F2}";

        progressBar.Value = (int)completionRate;
    }

    private void RefreshASINsGrid()
    {
        asinsGrid.Rows.Clear();
        
        foreach (var asin in _asins)
        {
            var listingStatus = asin.GetWorkflowStatus(WorkflowType.ListingOptimization);
            var ppcStatus = asin.GetWorkflowStatus(WorkflowType.PPCAdvertising);
            
            asinsGrid.Rows.Add(
                asin.Value,
                asin.Title,
                _clusters.FirstOrDefault(c => c.Id == asin.ClusterId)?.Name ?? "Unknown",
                asin.GetOverallProgress().ToString("F1"),
                listingStatus?.Status.ToString() ?? "Not Started",
                ppcStatus?.Status.ToString() ?? "Not Started",
                asin.IsBlocked() ? "Yes" : "No"
            );
        }

        // Color code blocked rows
        foreach (DataGridViewRow row in asinsGrid.Rows)
        {
            if (row.Cells["IsBlocked"].Value?.ToString() == "Yes")
            {
                row.DefaultCellStyle.BackColor = Color.LightCoral;
            }
        }
    }

    private void RefreshClustersGrid()
    {
        clustersGrid.Rows.Clear();
        
        foreach (var cluster in _clusters)
        {
            var clusterASINs = _asins.Where(a => a.ClusterId == cluster.Id).ToList();
            var completedASINs = clusterASINs.Count(a => a.IsComplete());
            var completionRate = clusterASINs.Any() ? (double)completedASINs / clusterASINs.Count * 100 : 0;
            var avgVelocity = clusterASINs.Any() ? clusterASINs.Average(a => a.GetOverallProgress()) : 0;

            clustersGrid.Rows.Add(
                cluster.Name,
                clusterASINs.Count,
                completedASINs,
                completionRate.ToString("F1"),
                avgVelocity.ToString("F2"),
                GetClusterStatus(completionRate)
            );
        }
    }

    private string GetClusterStatus(double completionRate)
    {
        return completionRate switch
        {
            >= 80 => "Excellent",
            >= 60 => "Good",
            >= 40 => "Fair",
            _ => "Poor"
        };
    }

    private void UpdateReportEntities()
    {
        cmbEntity.Items.Clear();
        
        switch (cmbReportType.SelectedItem?.ToString())
        {
            case "Executive Report":
                cmbEntity.Items.AddRange(_portfolios.Select(p => p.Name).ToArray());
                break;
            case "Cluster Report":
                cmbEntity.Items.AddRange(_clusters.Select(c => c.Name).ToArray());
                break;
            case "ASIN Report":
                cmbEntity.Items.AddRange(_asins.Select(a => a.Value).ToArray());
                break;
            case "Client Report":
                cmbEntity.Items.AddRange(_portfolios.Select(p => p.Name).ToArray());
                break;
        }

        if (cmbEntity.Items.Count > 0)
            cmbEntity.SelectedIndex = 0;
    }

    // Event Handlers
    private void BtnAddASIN_Click(object? sender, EventArgs e)
    {
        var form = new ASINForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            var newASIN = form.GetASIN();
            if (newASIN != null)
            {
                _asins.Add(newASIN);
                RefreshASINsGrid();
                UpdateDashboard();
                UpdateReportEntities();
            }
        }
    }

    private void BtnRefreshASINs_Click(object? sender, EventArgs e)
    {
        RefreshASINsGrid();
        UpdateDashboard();
    }

    private void BtnAddCluster_Click(object? sender, EventArgs e)
    {
        var form = new ClusterForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            var newCluster = form.GetCluster();
            if (newCluster != null)
            {
                _clusters.Add(newCluster);
                RefreshClustersGrid();
                UpdateReportEntities();
            }
        }
    }

    private void BtnRefreshClusters_Click(object? sender, EventArgs e)
    {
        RefreshClustersGrid();
    }

    private async void BtnGenerateReport_Click(object? sender, EventArgs e)
    {
        try
        {
            btnGenerateReport.Enabled = false;
            btnGenerateReport.Text = "Generating...";

            var reportType = cmbReportType.SelectedItem?.ToString();
            var entity = cmbEntity.SelectedItem?.ToString();

            txtReportOutput.Clear();
            txtReportOutput.AppendText($"Generating {reportType} for {entity}...\n\n");
            txtReportOutput.AppendText($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n");
            txtReportOutput.AppendText(new string('-', 50) + "\n\n");

            // Simulate report generation
            await Task.Delay(1000);

            switch (reportType)
            {
                case "Executive Report":
                    GenerateExecutiveReport(entity ?? "");
                    break;
                case "Cluster Report":
                    GenerateClusterReport(entity ?? "");
                    break;
                case "ASIN Report":
                    GenerateASINReport(entity ?? "");
                    break;
                case "Client Report":
                    GenerateClientReport(entity ?? "");
                    break;
            }

            txtReportOutput.AppendText($"\nReport generation completed!");
            txtReportOutput.AppendText($"\nExport options: PDF | Excel | Email");

            _logger.LogInformation($"Generated {reportType} for {entity}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating report");
            MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGenerateReport.Enabled = true;
            btnGenerateReport.Text = "Generate Report";
        }
    }

    private void GenerateExecutiveReport(string portfolioName)
    {
        var portfolio = _portfolios.FirstOrDefault(p => p.Name == portfolioName);
        if (portfolio == null) return;

        txtReportOutput.AppendText("EXECUTIVE DASHBOARD REPORT\n");
        txtReportOutput.AppendText(new string('-', 50) + "\n\n");

        var portfolioASINs = _asins.Where(a => a.PortfolioId == portfolio.Id).ToList();
        var completedASINs = portfolioASINs.Count(a => a.IsComplete());
        var completionRate = portfolioASINs.Any() ? (double)completedASINs / portfolioASINs.Count * 100 : 0;

        txtReportOutput.AppendText($"Portfolio: {portfolio.Name}\n");
        txtReportOutput.AppendText($"Total ASINs: {portfolioASINs.Count}\n");
        txtReportOutput.AppendText($"Completed ASINs: {completedASINs}\n");
        txtReportOutput.AppendText($"Completion Rate: {completionRate:F1}%\n");
        txtReportOutput.AppendText($"Average Velocity: {portfolioASINs.DefaultIfEmpty().Average(a => a.GetOverallProgress()):F2}\n\n");

        txtReportOutput.AppendText("CLUSTER PERFORMANCE\n");
        txtReportOutput.AppendText(new string('-', 30) + "\n");

        foreach (var cluster in _clusters.Where(c => c.PortfolioId == portfolio.Id))
        {
            var clusterASINs = _asins.Where(a => a.ClusterId == cluster.Id).ToList();
            var clusterCompleted = clusterASINs.Count(a => a.IsComplete());
            var clusterRate = clusterASINs.Any() ? (double)clusterCompleted / clusterASINs.Count * 100 : 0;

            txtReportOutput.AppendText($"\n{cluster.Name}: {clusterRate:F1}% ({clusterCompleted}/{clusterASINs.Count})");
        }

        txtReportOutput.AppendText($"\n\nCRITICAL ISSUES\n");
        txtReportOutput.AppendText(new string('-', 30) + "\n");
        
        var blockedASINs = portfolioASINs.Where(a => a.IsBlocked()).ToList();
        if (blockedASINs.Any())
        {
            txtReportOutput.AppendText($"[!] {blockedASINs.Count} ASINs are blocked:\n");
            foreach (var asin in blockedASINs)
            {
                txtReportOutput.AppendText($"   - {asin.Value} - {asin.Title}\n");
            }
        }
        else
        {
            txtReportOutput.AppendText("[OK] No critical issues detected\n");
        }
    }

    private void GenerateClusterReport(string clusterName)
    {
        var cluster = _clusters.FirstOrDefault(c => c.Name == clusterName);
        if (cluster == null) return;

        txtReportOutput.AppendText($"CLUSTER REPORT: {cluster.Name}\n");
        txtReportOutput.AppendText(new string('-', 50) + "\n\n");

        var clusterASINs = _asins.Where(a => a.ClusterId == cluster.Id).ToList();
        var completedASINs = clusterASINs.Count(a => a.IsComplete());
        var completionRate = clusterASINs.Any() ? (double)completedASINs / clusterASINs.Count * 100 : 0;

        txtReportOutput.AppendText($"Total ASINs: {clusterASINs.Count}\n");
        txtReportOutput.AppendText($"Completed ASINs: {completedASINs}\n");
        txtReportOutput.AppendText($"Completion Rate: {completionRate:F1}%\n");
        txtReportOutput.AppendText($"Average Velocity: {clusterASINs.DefaultIfEmpty().Average(a => a.GetOverallProgress()):F2}\n\n");

        txtReportOutput.AppendText("ASIN DETAILS\n");
        txtReportOutput.AppendText(new string('-', 80) + "\n");

        foreach (var asin in clusterASINs.OrderByDescending(a => a.GetOverallProgress()))
        {
            var listingStatus = asin.GetWorkflowStatus(WorkflowType.ListingOptimization);
            var ppcStatus = asin.GetWorkflowStatus(WorkflowType.PPCAdvertising);

            txtReportOutput.AppendText($"\n{asin.Value} - {asin.Title}\n");
            txtReportOutput.AppendText($"   Progress: {asin.GetOverallProgress():F1}%\n");
            txtReportOutput.AppendText($"   Listing: {listingStatus?.Status.ToString() ?? "Not Started"} ({listingStatus?.GetProgressPercentage():F1}%)\n");
            txtReportOutput.AppendText($"   PPC: {ppcStatus?.Status.ToString() ?? "Not Started"} ({ppcStatus?.GetProgressPercentage():F1}%)\n");
            
            if (asin.IsBlocked())
            {
                txtReportOutput.AppendText($"   [!] STATUS: BLOCKED\n");
            }
            else if (asin.IsComplete())
            {
                txtReportOutput.AppendText($"   [OK] STATUS: COMPLETE\n");
            }
        }
    }

    private void GenerateASINReport(string asinValue)
    {
        var asin = _asins.FirstOrDefault(a => a.Value == asinValue);
        if (asin == null) return;

        txtReportOutput.AppendText($"ASIN REPORT: {asin.Value}\n");
        txtReportOutput.AppendText(new string('-', 50) + "\n\n");

        txtReportOutput.AppendText($"Title: {asin.Title}\n");
        txtReportOutput.AppendText($"Cluster: {_clusters.FirstOrDefault(c => c.Id == asin.ClusterId)?.Name ?? "Unknown"}\n");
        txtReportOutput.AppendText($"Overall Progress: {asin.GetOverallProgress():F1}%\n");
        txtReportOutput.AppendText($"Status: {(asin.IsComplete() ? "Complete" : asin.IsBlocked() ? "Blocked" : "In Progress")}\n\n");

        txtReportOutput.AppendText("WORKFLOW DETAILS\n");
        txtReportOutput.AppendText(new string('-', 40) + "\n");

        foreach (var workflowStatus in asin.WorkflowStatuses)
        {
            txtReportOutput.AppendText($"\n{workflowStatus.WorkflowType}:\n");
            txtReportOutput.AppendText($"   Status: {workflowStatus.Status}\n");
            txtReportOutput.AppendText($"   Stage: {workflowStatus.Stage}/{workflowStatus.TotalStages}\n");
            txtReportOutput.AppendText($"   Progress: {workflowStatus.GetProgressPercentage():F1}%\n");
            txtReportOutput.AppendText($"   Time in Status: {workflowStatus.GetTimeInCurrentStatus().Days:F1} days\n");
        }

        if (asin.IsBlocked())
        {
            txtReportOutput.AppendText($"\nBLOCKAGE ANALYSIS\n");
            txtReportOutput.AppendText(new string('-', 40) + "\n");
            txtReportOutput.AppendText("This ASIN requires immediate attention to resolve bottlenecks.\n");
            txtReportOutput.AppendText("Recommended actions:\n");
            txtReportOutput.AppendText("   - Review workflow dependencies\n");
            txtReportOutput.AppendText("   - Check resource allocation\n");
            txtReportOutput.AppendText("   - Escalate if needed\n");
        }
    }

    private void GenerateClientReport(string portfolioName)
    {
        var portfolio = _portfolios.FirstOrDefault(p => p.Name == portfolioName);
        if (portfolio == null) return;

        txtReportOutput.AppendText($"CLIENT REPORT: {portfolioName}\n");
        txtReportOutput.AppendText(new string('-', 50) + "\n\n");

        txtReportOutput.AppendText($"Reporting Period: {DateTime.Now.AddDays(-30):yyyy-MM-dd} to {DateTime.Now:yyyy-MM-dd}\n");
        txtReportOutput.AppendText($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n");

        var portfolioASINs = _asins.Where(a => a.PortfolioId == portfolio.Id).ToList();
        var completedASINs = portfolioASINs.Count(a => a.IsComplete());
        var newCompletions = portfolioASINs.Count(a => a.IsComplete() && a.UpdatedAt > DateTime.Now.AddDays(-7));
        var completionRate = portfolioASINs.Any() ? (double)completedASINs / portfolioASINs.Count * 100 : 0;

        txtReportOutput.AppendText("KEY METRICS\n");
        txtReportOutput.AppendText(new string('-', 30) + "\n");
        txtReportOutput.AppendText($"Total Portfolio ASINs: {portfolioASINs.Count}\n");
        txtReportOutput.AppendText($"Completed This Period: {newCompletions}\n");
        txtReportOutput.AppendText($"Overall Completion Rate: {completionRate:F1}%\n");
        txtReportOutput.AppendText($"Average Velocity: {portfolioASINs.DefaultIfEmpty().Average(a => a.GetOverallProgress()):F1}%\n\n");

        txtReportOutput.AppendText("ACHIEVEMENTS\n");
        txtReportOutput.AppendText(new string('-', 30) + "\n");
        txtReportOutput.AppendText($"* {newCompletions} ASINs completed this week\n");
        txtReportOutput.AppendText($"* {(completionRate > 50 ? "On track" : "Behind schedule")} for quarterly goals\n");
        txtReportOutput.AppendText($"* {portfolioASINs.Count(a => !a.IsBlocked())} ASINs progressing normally\n\n");

        txtReportOutput.AppendText("ISSUES & RISKS\n");
        txtReportOutput.AppendText(new string('-', 30) + "\n");
        
        var blockedASINs = portfolioASINs.Where(a => a.IsBlocked()).ToList();
        if (blockedASINs.Any())
        {
            txtReportOutput.AppendText($"* {blockedASINs.Count} ASINs currently blocked\n");
            txtReportOutput.AppendText($"* PPC workflow showing highest bottleneck rate\n");
        }
        else
        {
            txtReportOutput.AppendText("* No critical issues identified\n");
        }

        txtReportOutput.AppendText($"\nNEXT STEPS\n");
        txtReportOutput.AppendText(new string('-', 30) + "\n");
        txtReportOutput.AppendText("* Focus on resolving PPC workflow bottlenecks\n");
        txtReportOutput.AppendText("* Accelerate listing optimization for top performers\n");
        txtReportOutput.AppendText("* Schedule weekly progress review\n");
        txtReportOutput.AppendText("* Plan resource allocation for next quarter\n");
    }
}