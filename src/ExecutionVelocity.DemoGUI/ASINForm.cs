using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using ExecutionVelocity.Core.Extensions;

namespace ExecutionVelocity.DemoGUI;

public partial class ASINForm : Form
{
    private TextBox txtASIN;
    private TextBox txtTitle;
    private ComboBox cmbCluster;
    private ComboBox cmbPortfolio;
    private Button btnOK;
    private Button btnCancel;
    private Label lblListingStatus;
    private ComboBox cmbListingStatus;
    private Label lblListingStage;
    private NumericUpDown numListingStage;
    private Label lblPPCStatus;
    private ComboBox cmbPPCStatus;
    private Label lblPPCStage;
    private NumericUpDown numPPCStage;

    private ASIN? _asin;

    public ASINForm()
    {
        InitializeComponent();
    }

    public ASINForm(ASIN asin) : this()
    {
        _asin = asin;
        LoadASINData();
    }

    private void InitializeComponent()
    {
        Text = "Add/Edit ASIN";
        Size = new Size(500, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        CreateControls();
    }

    private void CreateControls()
    {
        // ASIN Information
        var lblASIN = new Label { Text = "ASIN:", Location = new Point(20, 20), AutoSize = true };
        txtASIN = new TextBox { Location = new Point(120, 20), Size = new Size(200, 25) };

        var lblTitle = new Label { Text = "Title:", Location = new Point(20, 60), AutoSize = true };
        txtTitle = new TextBox { Location = new Point(120, 60), Size = new Size(350, 25) };

        var lblPortfolio = new Label { Text = "Portfolio:", Location = new Point(20, 100), AutoSize = true };
        cmbPortfolio = new ComboBox { Location = new Point(120, 100), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbPortfolio.Items.AddRange(new[] { "Demo Portfolio", "Portfolio A", "Portfolio B" });

        var lblCluster = new Label { Text = "Cluster:", Location = new Point(20, 140), AutoSize = true };
        cmbCluster = new ComboBox { Location = new Point(120, 140), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbCluster.Items.AddRange(new[] { "Electronics", "Books", "Clothing", "Home & Kitchen" });

        // Workflow Statuses
        var groupWorkflow = new GroupBox
        {
            Text = "Workflow Statuses",
            Location = new Point(20, 180),
            Size = new Size(450, 150)
        };

        // Listing Optimization
        lblListingStatus = new Label { Text = "Listing Status:", Location = new Point(20, 30), AutoSize = true };
        cmbListingStatus = new ComboBox 
        { 
            Location = new Point(130, 30), 
            Size = new Size(150, 25), 
            DropDownStyle = ComboBoxStyle.DropDownList 
        };
        cmbListingStatus.Items.AddRange(Enum.GetNames<ExecutionStatus>());

        lblListingStage = new Label { Text = "Stage:", Location = new Point(300, 30), AutoSize = true };
        numListingStage = new NumericUpDown 
        { 
            Location = new Point(350, 30), 
            Size = new Size(60, 25), 
            Minimum = 0, 
            Maximum = 10 
        };

        // PPC Advertising
        lblPPCStatus = new Label { Text = "PPC Status:", Location = new Point(20, 70), AutoSize = true };
        cmbPPCStatus = new ComboBox 
        { 
            Location = new Point(130, 70), 
            Size = new Size(150, 25), 
            DropDownStyle = ComboBoxStyle.DropDownList 
        };
        cmbPPCStatus.Items.AddRange(Enum.GetNames<ExecutionStatus>());

        lblPPCStage = new Label { Text = "Stage:", Location = new Point(300, 70), AutoSize = true };
        numPPCStage = new NumericUpDown 
        { 
            Location = new Point(350, 70), 
            Size = new Size(60, 25), 
            Minimum = 0, 
            Maximum = 10 
        };

        groupWorkflow.Controls.AddRange(new Control[] 
        { 
            lblListingStatus, cmbListingStatus, lblListingStage, numListingStage,
            lblPPCStatus, cmbPPCStatus, lblPPCStage, numPPCStage 
        });

        // Buttons
        btnOK = new Button 
        { 
            Text = "OK", 
            Location = new Point(280, 350), 
            Size = new Size(80, 30),
            DialogResult = DialogResult.OK
        };
        btnOK.Click += BtnOK_Click;

        btnCancel = new Button 
        { 
            Text = "Cancel", 
            Location = new Point(370, 350), 
            Size = new Size(80, 30),
            DialogResult = DialogResult.Cancel
        };
        btnCancel.Click += (s, e) => Close();

        // Add controls to form
        Controls.AddRange(new Control[] 
        { 
            lblASIN, txtASIN, lblTitle, txtTitle, 
            lblPortfolio, cmbPortfolio, lblCluster, cmbCluster,
            groupWorkflow, btnOK, btnCancel 
        });

        AcceptButton = btnOK;
        CancelButton = btnCancel;
    }

    private void LoadASINData()
    {
        if (_asin != null)
        {
            txtASIN.Text = _asin.Value;
            txtTitle.Text = _asin.Title;
            
            var listingStatus = _asin.GetWorkflowStatus(WorkflowType.ListingOptimization);
            if (listingStatus != null)
            {
                cmbListingStatus.SelectedItem = listingStatus.Status.ToString();
                numListingStage.Value = listingStatus.Stage;
            }

            var ppcStatus = _asin.GetWorkflowStatus(WorkflowType.PPCAdvertising);
            if (ppcStatus != null)
            {
                cmbPPCStatus.SelectedItem = ppcStatus.Status.ToString();
                numPPCStage.Value = ppcStatus.Stage;
            }
        }
    }

    private void BtnOK_Click(object? sender, EventArgs e)
    {
        if (ValidateInput())
        {
            var asinId = _asin?.Id ?? Guid.NewGuid().ToString();
            var portfolioId = "portfolio-1"; // Simplified for demo
            var clusterId = "cluster-1"; // Simplified for demo

            _asin = new ASIN(asinId, txtASIN.Text.Trim(), clusterId, portfolioId, txtTitle.Text.Trim());

            // Add workflow statuses
            if (Enum.TryParse<ExecutionStatus>(cmbListingStatus.SelectedItem?.ToString(), out var listingStatus))
            {
                var listingWorkflow = new WorkflowStatus(
                    Guid.NewGuid().ToString(),
                    _asin.Id,
                    WorkflowType.ListingOptimization,
                    listingStatus,
                    (int)numListingStage.Value,
                    5 // Default total stages
                );
                _asin.AddWorkflowStatus(listingWorkflow);
            }

            if (Enum.TryParse<ExecutionStatus>(cmbPPCStatus.SelectedItem?.ToString(), out var ppcStatus))
            {
                var ppcWorkflow = new WorkflowStatus(
                    Guid.NewGuid().ToString(),
                    _asin.Id,
                    WorkflowType.PPCAdvertising,
                    ppcStatus,
                    (int)numPPCStage.Value,
                    4 // Default total stages
                );
                _asin.AddWorkflowStatus(ppcWorkflow);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtASIN.Text))
        {
            MessageBox.Show("ASIN is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtASIN.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            MessageBox.Show("Title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return false;
        }

        if (cmbListingStatus.SelectedItem == null)
        {
            MessageBox.Show("Listing status is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cmbListingStatus.Focus();
            return false;
        }

        if (cmbPPCStatus.SelectedItem == null)
        {
            MessageBox.Show("PPC status is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cmbPPCStatus.Focus();
            return false;
        }

        return true;
    }

    public ASIN? GetASIN()
    {
        return _asin;
    }
}
