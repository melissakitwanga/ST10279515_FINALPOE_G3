namespace MunicipalServicesAppPOE
{
    partial class ReportIssueForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblDescription = new Label();
            rtxtDescription = new RichTextBox();
            lblAttach = new Label();
            btnAttach = new Button();
            lblFileName = new Label();
            lblEngagementMessage = new Label();
            btnSubmit = new Button();
            btnBackToMenu = new Button();
            SuspendLayout();
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLocation.ForeColor = Color.FromArgb(128, 0, 128);
            lblLocation.Location = new Point(100, 96);
            lblLocation.Margin = new Padding(6, 0, 6, 0);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(174, 48);
            lblLocation.TabIndex = 0;
            lblLocation.Text = "Location:";
            // 
            // txtLocation
            // 
            txtLocation.BackColor = Color.FromArgb(255, 240, 245);
            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.Location = new Point(400, 90);
            txtLocation.Margin = new Padding(6, 6, 6, 6);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(598, 55);
            txtLocation.TabIndex = 1;
            txtLocation.TextChanged += FormFields_Changed;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.ForeColor = Color.FromArgb(128, 0, 128);
            lblCategory.Location = new Point(100, 192);
            lblCategory.Margin = new Padding(6, 0, 6, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(182, 48);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category:";
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.FromArgb(255, 240, 245);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Sanitation", "Roads & Potholes", "Water & Utilities", "Electricity", "Other" });
            cmbCategory.Location = new Point(400, 186);
            cmbCategory.Margin = new Padding(6, 6, 6, 6);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(596, 56);
            cmbCategory.TabIndex = 3;
            cmbCategory.SelectedIndexChanged += FormFields_Changed;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(128, 0, 128);
            lblDescription.Location = new Point(100, 288);
            lblDescription.Margin = new Padding(6, 0, 6, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(223, 48);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Description:";
            // 
            // rtxtDescription
            // 
            rtxtDescription.BackColor = Color.FromArgb(255, 240, 245);
            rtxtDescription.BorderStyle = BorderStyle.FixedSingle;
            rtxtDescription.Location = new Point(400, 288);
            rtxtDescription.Margin = new Padding(6, 6, 6, 6);
            rtxtDescription.Name = "rtxtDescription";
            rtxtDescription.Size = new Size(596, 188);
            rtxtDescription.TabIndex = 5;
            rtxtDescription.Text = "";
            rtxtDescription.TextChanged += FormFields_Changed;
            // 
            // lblAttach
            // 
            lblAttach.AutoSize = true;
            lblAttach.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAttach.ForeColor = Color.FromArgb(128, 0, 128);
            lblAttach.Location = new Point(100, 518);
            lblAttach.Margin = new Padding(6, 0, 6, 0);
            lblAttach.Name = "lblAttach";
            lblAttach.Size = new Size(208, 48);
            lblAttach.TabIndex = 6;
            lblAttach.Text = "Attach File:";
            // 
            // btnAttach
            // 
            btnAttach.BackColor = Color.FromArgb(255, 192, 203);
            btnAttach.FlatAppearance.BorderColor = Color.FromArgb(255, 105, 180);
            btnAttach.FlatStyle = FlatStyle.Flat;
            btnAttach.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAttach.ForeColor = Color.FromArgb(128, 0, 128);
            btnAttach.Location = new Point(400, 518);
            btnAttach.Margin = new Padding(6, 6, 6, 6);
            btnAttach.Name = "btnAttach";
            btnAttach.Size = new Size(400, 67);
            btnAttach.TabIndex = 7;
            btnAttach.Text = "Attach Image/Document...";
            btnAttach.UseVisualStyleBackColor = false;
            btnAttach.Click += btnAttach_Click;
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.ForeColor = Color.FromArgb(128, 0, 128);
            lblFileName.Location = new Point(400, 605);
            lblFileName.Margin = new Padding(6, 0, 6, 0);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(273, 48);
            lblFileName.TabIndex = 8;
            lblFileName.Text = "No file attached";
            // 
            // lblEngagementMessage
            // 
            lblEngagementMessage.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblEngagementMessage.ForeColor = Color.FromArgb(186, 85, 211);
            lblEngagementMessage.Location = new Point(100, 691);
            lblEngagementMessage.Margin = new Padding(6, 0, 6, 0);
            lblEngagementMessage.Name = "lblEngagementMessage";
            lblEngagementMessage.Size = new Size(900, 77);
            lblEngagementMessage.TabIndex = 9;
            lblEngagementMessage.Text = "Welcome! Your report makes a difference.";
            lblEngagementMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(255, 192, 203);
            btnSubmit.FlatAppearance.BorderColor = Color.FromArgb(255, 105, 180);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.ForeColor = Color.FromArgb(128, 0, 128);
            btnSubmit.Location = new Point(600, 806);
            btnSubmit.Margin = new Padding(6, 6, 6, 6);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(300, 77);
            btnSubmit.TabIndex = 10;
            btnSubmit.Text = "Submit Report";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnBackToMenu
            // 
            btnBackToMenu.BackColor = Color.FromArgb(221, 160, 221);
            btnBackToMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 85, 211);
            btnBackToMenu.FlatStyle = FlatStyle.Flat;
            btnBackToMenu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBackToMenu.ForeColor = Color.FromArgb(128, 0, 128);
            btnBackToMenu.Location = new Point(240, 806);
            btnBackToMenu.Margin = new Padding(6, 6, 6, 6);
            btnBackToMenu.Name = "btnBackToMenu";
            btnBackToMenu.Size = new Size(240, 77);
            btnBackToMenu.TabIndex = 11;
            btnBackToMenu.Text = "Back to Menu";
            btnBackToMenu.UseVisualStyleBackColor = false;
            btnBackToMenu.Click += btnBackToMenu_Click;
            // 
            // ReportIssueForm
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 240, 245);
            ClientSize = new Size(1156, 948);
            Controls.Add(btnBackToMenu);
            Controls.Add(btnSubmit);
            Controls.Add(lblEngagementMessage);
            Controls.Add(lblFileName);
            Controls.Add(btnAttach);
            Controls.Add(lblAttach);
            Controls.Add(rtxtDescription);
            Controls.Add(lblDescription);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtLocation);
            Controls.Add(lblLocation);
            Margin = new Padding(6, 6, 6, 6);
            Name = "ReportIssueForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Report an Issue";
            Load += ReportIssueForm_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblDescription;
        private RichTextBox rtxtDescription;
        private Label lblAttach;
        private Button btnAttach;
        private Label lblFileName;
        private Label lblEngagementMessage;
        private Button btnSubmit;
        private Button btnBackToMenu;
    }
}