// System.Windows.Forms.DataVisualization.Charting is not available in .NET 6+
// This is a placeholder implementation
using System.Drawing;

namespace ExecutionVelocity.Demo;

public class Chart : Panel
{
    // private readonly System.Windows.Forms.DataVisualization.Charting.Chart _chart;

    public Chart()
    {
        // _chart = new System.Windows.Forms.DataVisualization.Charting.Chart
        // {
        //     Dock = DockStyle.Fill,
        //     BackColor = Color.White
        // };
        //
        // Controls.Add(_chart);
        // InitializeChart();
        
        BackColor = Color.White;
    }

    // Charting functionality commented out - System.Windows.Forms.DataVisualization.Charting
    // is not available in .NET 6+
    /*
    private void InitializeChart()
    {
        // Create chart area
        var chartArea = new ChartArea
        {
            Name = "MainArea",
            BackColor = Color.White,
            AxisX = { 
                Title = "Time Period",
                MajorGrid = { LineColor = Color.LightGray },
                LabelStyle = { Font = new Font("Segoe UI", 9F) }
            },
            AxisY = { 
                Title = "Performance (%)",
                MajorGrid = { LineColor = Color.LightGray },
                LabelStyle = { Font = new Font("Segoe UI", 9F) }
            }
        };

        _chart.ChartAreas.Add(chartArea);

        // Create velocity series
        var velocitySeries = new Series
        {
            Name = "Velocity",
            ChartType = SeriesChartType.Line,
            Color = Color.FromArgb(52, 152, 219),
            BorderWidth = 3,
            MarkerStyle = MarkerStyle.Circle,
            MarkerSize = 8,
            MarkerColor = Color.FromArgb(52, 152, 219)
        };

        // Create completion series
        var completionSeries = new Series
        {
            Name = "Completion Rate",
            ChartType = SeriesChartType.Line,
            Color = Color.FromArgb(46, 204, 113),
            BorderWidth = 3,
            MarkerStyle = MarkerStyle.Circle,
            MarkerSize = 8,
            MarkerColor = Color.FromArgb(46, 204, 113)
        };

        _chart.Series.Add(velocitySeries);
        _chart.Series.Add(completionSeries);

        // Add legend
        _chart.Legends.Add(new Legend
        {
            Docking = Docking.Top,
            Alignment = StringAlignment.Center,
            Font = new Font("Segoe UI", 10F),
            BackColor = Color.White
        });

        // Load sample data
        LoadSampleData();
    }

    private void LoadSampleData()
    {
        var velocitySeries = _chart.Series["Velocity"];
        var completionSeries = _chart.Series["Completion Rate"];

        // Sample data points for last 6 months
        var months = new[] { "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        var velocityData = new[] { 65, 68, 72, 78, 82, 85 };
        var completionData = new[] { 45, 48, 52, 58, 62, 67 };

        for (int i = 0; i < months.Length; i++)
        {
            velocitySeries.Points.AddXY(months[i], velocityData[i]);
            completionSeries.Points.AddXY(months[i], completionData[i]);
        }
    }

    public void UpdateData(string[] labels, double[] velocityData, double[] completionData)
    {
        var velocitySeries = _chart.Series["Velocity"];
        var completionSeries = _chart.Series["Completion Rate"];

        velocitySeries.Points.Clear();
        completionSeries.Points.Clear();

        for (int i = 0; i < labels.Length; i++)
        {
            velocitySeries.Points.AddXY(labels[i], velocityData[i]);
            completionSeries.Points.AddXY(labels[i], completionData[i]);
        }

        _chart.Refresh();
    }
    */
}
