using System;
using System.Windows.Forms;

namespace MunicipalServicesAppPOE
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            // Disable the buttons for non-implemented features (Requirement 2)
            btnLocalEvents.Enabled = false;
            btnRequestStatus.Enabled = false;
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            // Load event code can go here if needed
        }

        private void btnReportIssue_Click(object sender, EventArgs e)
        {
            // Open the Report Issues form
            ReportIssueForm reportForm = new ReportIssueForm();
            reportForm.Show();
            this.Hide(); // Hide the main menu
        }

        private void btnLocalEvents_Click(object sender, EventArgs e)
        {
            // This will be implemented later
            MessageBox.Show("This feature is coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRequestStatus_Click(object sender, EventArgs e)
        {
            // This will be implemented later
            MessageBox.Show("This feature is coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}