namespace MunicipalServicesAppPOE
{
    partial class MainMenuForm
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
            btnReportIssue = new Button();
            btnLocalEvents = new Button();
            btnRequestStatus = new Button();
            btnExit = new Button();
            lblWelcome = new Label();
            SuspendLayout();
            // 
            // btnReportIssue
            // 
            btnReportIssue.BackColor = Color.FromArgb(255, 192, 203);
            btnReportIssue.FlatStyle = FlatStyle.Flat;
            btnReportIssue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReportIssue.ForeColor = Color.FromArgb(128, 0, 128);
            btnReportIssue.Location = new Point(250, 120);
            btnReportIssue.Name = "btnReportIssue";
            btnReportIssue.Size = new Size(300, 60);
            btnReportIssue.TabIndex = 0;
            btnReportIssue.Text = "Report Issues";
            btnReportIssue.UseVisualStyleBackColor = false;
            btnReportIssue.Click += btnReportIssue_Click;
            btnReportIssue.FlatAppearance.BorderColor = Color.FromArgb(255, 105, 180);
            btnReportIssue.FlatAppearance.BorderSize = 2;
            // 
            // btnLocalEvents
            // 
           // btnLocalEvents.BackColor = Color.FromArgb(216, 191, 216);
            btnLocalEvents.Enabled = false;
            btnLocalEvents.FlatStyle = FlatStyle.Flat;
            btnLocalEvents.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
          //  btnLocalEvents.ForeColor = Color.FromArgb(75, 0, 130);
            btnLocalEvents.Location = new Point(250, 200);
            btnLocalEvents.Name = "btnLocalEvents";
            btnLocalEvents.Size = new Size(300, 60);
            btnLocalEvents.TabIndex = 1;
            btnLocalEvents.Text = "Events and Announcements";
            btnLocalEvents.UseVisualStyleBackColor = false;
            btnLocalEvents.Click += btnLocalEvents_Click;
            btnLocalEvents.FlatAppearance.BorderColor = Color.FromArgb(147, 112, 219);
            // 
            // btnRequestStatus
            // 
           // btnRequestStatus.BackColor = Color.FromArgb(221, 160, 221);
            btnRequestStatus.Enabled = false;
            btnRequestStatus.FlatStyle = FlatStyle.Flat;
            btnRequestStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
         //   btnRequestStatus.ForeColor = Color.FromArgb(75, 0, 130);
            btnRequestStatus.Location = new Point(250, 280);
            btnRequestStatus.Name = "btnRequestStatus";
            btnRequestStatus.Size = new Size(300, 60);
            btnRequestStatus.TabIndex = 2;
            btnRequestStatus.Text = "Service Request Status";
            btnRequestStatus.UseVisualStyleBackColor = false;
            btnRequestStatus.Click += btnRequestStatus_Click;
            btnRequestStatus.FlatAppearance.BorderColor = Color.FromArgb(186, 85, 211);
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(255, 182, 193);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.FromArgb(128, 0, 128);
            btnExit.Location = new Point(350, 370);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 40);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(255, 105, 180);
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = false;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(128, 0, 128);
            lblWelcome.Location = new Point(150, 40);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(500, 60);
            lblWelcome.TabIndex = 4;
            lblWelcome.Text = "Welcome to Municipal Services";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 240, 245);
            ClientSize = new Size(800, 450);
            Controls.Add(lblWelcome);
            Controls.Add(btnExit);
            Controls.Add(btnRequestStatus);
            Controls.Add(btnLocalEvents);
            Controls.Add(btnReportIssue);
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Municipal Services App";
            Load += MainMenuForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnReportIssue;
        private Button btnLocalEvents;
        private Button btnRequestStatus;
        private Button btnExit;
        private Label lblWelcome;
    }
}