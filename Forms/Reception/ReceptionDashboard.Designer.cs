namespace PetCare.Forms.Reception
{
    partial class ReceptionDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.lblApp = new System.Windows.Forms.Label();
            this.btnOwners = new System.Windows.Forms.Button();
            this.btnSchedule = new System.Windows.Forms.Button();
            this.btnBilling = new System.Windows.Forms.Button();
            this.btnInvoices = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblQueueCount = new System.Windows.Forms.Label();
            this.pnlShadowlblQueueCount = new System.Windows.Forms.Panel();
            this.dgvQueue = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvQueue = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQueue)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Reception Dashboard";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.pnlMenu.Controls.Add(this.lblApp);
            this.pnlMenu.Controls.Add(this.btnOwners);
            this.pnlMenu.Controls.Add(this.btnSchedule);
            this.pnlMenu.Controls.Add(this.btnBilling);
            this.pnlMenu.Controls.Add(this.btnInvoices);
            this.pnlMenu.Controls.Add(this.btnChangePassword);
            this.pnlMenu.Controls.Add(this.btnLogout);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(200, 600);
            this.pnlMenu.TabIndex = 1;
            // 
            // lblApp
            // 
            this.lblApp.AutoSize = false;
            this.lblApp.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.lblApp.Location = new System.Drawing.Point(20, 18);
            this.lblApp.Name = "lblApp";
            this.lblApp.Size = new System.Drawing.Size(160, 30);
            this.lblApp.TabIndex = 0;
            this.lblApp.Text = "PetCare";
            // 
            // btnOwners
            // 
            this.btnOwners.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnOwners.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnOwners.FlatAppearance.BorderSize = 2;
            this.btnOwners.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOwners.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnOwners.Location = new System.Drawing.Point(0, 72);
            this.btnOwners.Name = "btnOwners";
            this.btnOwners.Size = new System.Drawing.Size(200, 44);
            this.btnOwners.TabIndex = 1;
            this.btnOwners.Text = "Owners and pets";
            this.btnOwners.UseVisualStyleBackColor = false;
            this.btnOwners.Click += new System.EventHandler(this.btnOwners_Click);
            // 
            // btnSchedule
            // 
            this.btnSchedule.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnSchedule.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSchedule.FlatAppearance.BorderSize = 2;
            this.btnSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSchedule.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSchedule.Location = new System.Drawing.Point(0, 116);
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.Size = new System.Drawing.Size(200, 44);
            this.btnSchedule.TabIndex = 2;
            this.btnSchedule.Text = "Schedule";
            this.btnSchedule.UseVisualStyleBackColor = false;
            this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
            // 
            // btnBilling
            // 
            this.btnBilling.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnBilling.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnBilling.FlatAppearance.BorderSize = 2;
            this.btnBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBilling.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnBilling.Location = new System.Drawing.Point(0, 160);
            this.btnBilling.Name = "btnBilling";
            this.btnBilling.Size = new System.Drawing.Size(200, 44);
            this.btnBilling.TabIndex = 3;
            this.btnBilling.Text = "Billing";
            this.btnBilling.UseVisualStyleBackColor = false;
            this.btnBilling.Click += new System.EventHandler(this.btnBilling_Click);
            // 
            // btnInvoices
            // 
            this.btnInvoices.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnInvoices.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnInvoices.FlatAppearance.BorderSize = 2;
            this.btnInvoices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInvoices.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnInvoices.Location = new System.Drawing.Point(0, 204);
            this.btnInvoices.Name = "btnInvoices";
            this.btnInvoices.Size = new System.Drawing.Size(200, 44);
            this.btnInvoices.TabIndex = 4;
            this.btnInvoices.Text = "Invoices";
            this.btnInvoices.UseVisualStyleBackColor = false;
            this.btnInvoices.Click += new System.EventHandler(this.btnInvoices_Click);
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnChangePassword.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnChangePassword.FlatAppearance.BorderSize = 2;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnChangePassword.Location = new System.Drawing.Point(0, 500);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(200, 44);
            this.btnChangePassword.TabIndex = 5;
            this.btnChangePassword.Text = "Change password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnLogout.FlatAppearance.BorderSize = 2;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnLogout.Location = new System.Drawing.Point(0, 544);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 44);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Location = new System.Drawing.Point(220, 80);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(500, 25);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Welcome";
            // 
            // lblQueueCount
            // 
            this.lblQueueCount.AutoSize = false;
            this.lblQueueCount.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.lblQueueCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblQueueCount.Location = new System.Drawing.Point(220, 120);
            this.lblQueueCount.Name = "lblQueueCount";
            this.lblQueueCount.Size = new System.Drawing.Size(240, 70);
            this.lblQueueCount.TabIndex = 3;
            this.lblQueueCount.Text = "In queue";
            this.lblQueueCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlShadowlblQueueCount
            // 
            this.pnlShadowlblQueueCount.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowlblQueueCount.Location = new System.Drawing.Point(224, 124);
            this.pnlShadowlblQueueCount.Name = "pnlShadowlblQueueCount";
            this.pnlShadowlblQueueCount.Size = new System.Drawing.Size(240, 70);
            this.pnlShadowlblQueueCount.TabIndex = 99;
            // 
            // dgvQueue
            // 
            this.dgvQueue.AllowUserToAddRows = false;
            this.dgvQueue.AllowUserToDeleteRows = false;
            this.dgvQueue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQueue.BackgroundColor = System.Drawing.Color.White;
            this.dgvQueue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvQueue.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvQueue.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvQueue.EnableHeadersVisualStyles = false;
            this.dgvQueue.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvQueue.Location = new System.Drawing.Point(220, 210);
            this.dgvQueue.MultiSelect = false;
            this.dgvQueue.Name = "dgvQueue";
            this.dgvQueue.ReadOnly = true;
            this.dgvQueue.RowHeadersVisible = false;
            this.dgvQueue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQueue.Size = new System.Drawing.Size(760, 370);
            this.dgvQueue.TabIndex = 4;
            // 
            // pnlShadowdgvQueue
            // 
            this.pnlShadowdgvQueue.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvQueue.Location = new System.Drawing.Point(224, 214);
            this.pnlShadowdgvQueue.Name = "pnlShadowdgvQueue";
            this.pnlShadowdgvQueue.Size = new System.Drawing.Size(760, 370);
            this.pnlShadowdgvQueue.TabIndex = 99;
            // 
            // ReceptionDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblQueueCount);
            this.Controls.Add(this.pnlShadowlblQueueCount);
            this.Controls.Add(this.dgvQueue);
            this.Controls.Add(this.pnlShadowdgvQueue);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReceptionDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Reception Dashboard";
            this.Load += new System.EventHandler(this.ReceptionDashboard_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQueue)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblApp;
        private System.Windows.Forms.Button btnOwners;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Button btnBilling;
        private System.Windows.Forms.Button btnInvoices;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblQueueCount;
        private System.Windows.Forms.Panel pnlShadowlblQueueCount;
        private System.Windows.Forms.DataGridView dgvQueue;
        private System.Windows.Forms.Panel pnlShadowdgvQueue;
    }
}
