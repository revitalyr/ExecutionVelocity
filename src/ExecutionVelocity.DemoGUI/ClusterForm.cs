using ExecutionVelocity.Core.Entities;

namespace ExecutionVelocity.DemoGUI;

public partial class ClusterForm : Form
{
    private TextBox txtName;
    private TextBox txtDescription;
    private ComboBox cmbPortfolio;
    private Button btnOK;
    private Button btnCancel;

    private Cluster? _cluster;

    public ClusterForm()
    {
        InitializeComponent();
    }

    public ClusterForm(Cluster cluster) : this()
    {
        _cluster = cluster;
        LoadClusterData();
    }

    private void InitializeComponent()
    {
        Text = "Add/Edit Cluster";
        Size = new Size(400, 250);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        CreateControls();
    }

    private void CreateControls()
    {
        var lblName = new Label { Text = "Cluster Name:", Location = new Point(20, 20), AutoSize = true };
        txtName = new TextBox { Location = new Point(140, 20), Size = new Size(220, 25) };

        var lblPortfolio = new Label { Text = "Portfolio:", Location = new Point(20, 60), AutoSize = true };
        cmbPortfolio = new ComboBox 
        { 
            Location = new Point(140, 60), 
            Size = new Size(220, 25), 
            DropDownStyle = ComboBoxStyle.DropDownList 
        };
        cmbPortfolio.Items.AddRange(new[] { "Demo Portfolio", "Portfolio A", "Portfolio B" });

        var lblDescription = new Label { Text = "Description:", Location = new Point(20, 100), AutoSize = true };
        txtDescription = new TextBox 
        { 
            Location = new Point(140, 100), 
            Size = new Size(220, 60), 
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        };

        btnOK = new Button 
        { 
            Text = "OK", 
            Location = new Point(200, 180), 
            Size = new Size(80, 30),
            DialogResult = DialogResult.OK
        };
        btnOK.Click += BtnOK_Click;

        btnCancel = new Button 
        { 
            Text = "Cancel", 
            Location = new Point(290, 180), 
            Size = new Size(80, 30),
            DialogResult = DialogResult.Cancel
        };
        btnCancel.Click += (s, e) => Close();

        Controls.AddRange(new Control[] 
        { 
            lblName, txtName, lblPortfolio, cmbPortfolio, 
            lblDescription, txtDescription, btnOK, btnCancel 
        });

        AcceptButton = btnOK;
        CancelButton = btnCancel;
    }

    private void LoadClusterData()
    {
        if (_cluster != null)
        {
            txtName.Text = _cluster.Name;
            txtDescription.Text = _cluster.Description;
            // In a real app, you'd select the appropriate portfolio
            cmbPortfolio.SelectedIndex = 0;
        }
    }

    private void BtnOK_Click(object? sender, EventArgs e)
    {
        if (ValidateInput())
        {
            var clusterId = _cluster?.Id ?? Guid.NewGuid().ToString();
            var portfolioId = "portfolio-1"; // Simplified for demo

            var cluster = new Cluster(clusterId, txtName.Text.Trim(), portfolioId);
            cluster.UpdateDescription(txtDescription.Text.Trim());
            _cluster = cluster;

            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Cluster name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtName.Focus();
            return false;
        }

        if (cmbPortfolio.SelectedItem == null)
        {
            MessageBox.Show("Portfolio selection is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cmbPortfolio.Focus();
            return false;
        }

        return true;
    }

    public Cluster? GetCluster()
    {
        return _cluster;
    }
}
