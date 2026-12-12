namespace PetCare.Forms.Vet
{
    partial class VetDashboard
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
            this.btnAppointments = new System.Windows.Forms.Button();
            this.btnRecord = new System.Windows.Forms.Button();
            this.btnVaccination = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTodayCount = new System.Windows.Forms.Label();
            this.pnlShadowlblTodayCount = new System.Windows.Forms.Panel();
            this.dgvToday = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvToday = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToday)).BeginInit();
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
            this.lblTitle.Text = "Vet Dashboard";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.pnlMenu.Controls.Add(this.lblApp);
            this.pnlMenu.Controls.Add(this.btnAppointments);
            this.pnlMenu.Controls.Add(this.btnRecord);
            this.pnlMenu.Controls.Add(this.btnVaccination);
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
            // btnAppointments
            // 
            this.btnAppointments.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnAppointments.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAppointments.FlatAppearance.BorderSize = 2;
            this.btnAppointments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppointments.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAppointments.Location = new System.Drawing.Point(0, 72);
            this.btnAppointments.Name = "btnAppointments";
            this.btnAppointments.Size = new System.Drawing.Size(200, 44);
            this.btnAppointments.TabIndex = 1;
            this.btnAppointments.Text = "Appointments";
            this.btnAppointments.UseVisualStyleBackColor = false;
            this.btnAppointments.Click += new System.EventHandler(this.btnAppointments_Click);
            // 
            // btnRecord
            // 
            this.btnRecord.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnRecord.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnRecord.FlatAppearance.BorderSize = 2;
            this.btnRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecord.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnRecord.Location = new System.Drawing.Point(0, 116);
            this.btnRecord.Name = "btnRecord";
            this.btnRecord.Size = new System.Drawing.Size(200, 44);
            this.btnRecord.TabIndex = 2;
            this.btnRecord.Text = "Medical records";
            this.btnRecord.UseVisualStyleBackColor = false;
            this.btnRecord.Click += new System.EventHandler(this.btnRecord_Click);
            // 
            // btnVaccination
            // 
            this.btnVaccination.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnVaccination.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnVaccination.FlatAppearance.BorderSize = 2;
            this.btnVaccination.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVaccination.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnVaccination.Location = new System.Drawing.Point(0, 160);
            this.btnVaccination.Name = "btnVaccination";
            this.btnVaccination.Size = new System.Drawing.Size(200, 44);
            this.btnVaccination.TabIndex = 3;
            this.btnVaccination.Text = "Vaccinations";
            this.btnVaccination.UseVisualStyleBackColor = false;
            this.btnVaccination.Click += new System.EventHandler(this.btnVaccination_Click);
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
            this.btnChangePassword.TabIndex = 4;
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
            this.btnLogout.TabIndex = 5;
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
            // lblTodayCount
            // 
            this.lblTodayCount.AutoSize = false;
            this.lblTodayCount.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.lblTodayCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTodayCount.Location = new System.Drawing.Point(220, 120);
            this.lblTodayCount.Name = "lblTodayCount";
            this.lblTodayCount.Size = new System.Drawing.Size(240, 70);
            this.lblTodayCount.TabIndex = 3;
            this.lblTodayCount.Text = "Visits today";
            this.lblTodayCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlShadowlblTodayCount
            // 
            this.pnlShadowlblTodayCount.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowlblTodayCount.Location = new System.Drawing.Point(224, 124);
            this.pnlShadowlblTodayCount.Name = "pnlShadowlblTodayCount";
            this.pnlShadowlblTodayCount.Size = new System.Drawing.Size(240, 70);
            this.pnlShadowlblTodayCount.TabIndex = 99;
            // 
            // dgvToday
            // 
            this.dgvToday.AllowUserToAddRows = false;
            this.dgvToday.AllowUserToDeleteRows = false;
            this.dgvToday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvToday.BackgroundColor = System.Drawing.Color.White;
            this.dgvToday.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvToday.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvToday.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvToday.EnableHeadersVisualStyles = false;
            this.dgvToday.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvToday.Location = new System.Drawing.Point(220, 210);
            this.dgvToday.MultiSelect = false;
            this.dgvToday.Name = "dgvToday";
            this.dgvToday.ReadOnly = true;
            this.dgvToday.RowHeadersVisible = false;
            this.dgvToday.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvToday.Size = new System.Drawing.Size(760, 370);
            this.dgvToday.TabIndex = 4;
            // 
            // pnlShadowdgvToday
            // 
            this.pnlShadowdgvToday.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvToday.Location = new System.Drawing.Point(224, 214);
            this.pnlShadowdgvToday.Name = "pnlShadowdgvToday";
            this.pnlShadowdgvToday.Size = new System.Drawing.Size(760, 370);
            this.pnlShadowdgvToday.TabIndex = 99;
            // 
            // VetDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTodayCount);
            this.Controls.Add(this.pnlShadowlblTodayCount);
            this.Controls.Add(this.dgvToday);
            this.Controls.Add(this.pnlShadowdgvToday);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "VetDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Vet Dashboard";
            this.Load += new System.EventHandler(this.VetDashboard_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvToday)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblApp;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Button btnRecord;
        private System.Windows.Forms.Button btnVaccination;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTodayCount;
        private System.Windows.Forms.Panel pnlShadowlblTodayCount;
        private System.Windows.Forms.DataGridView dgvToday;
        private System.Windows.Forms.Panel pnlShadowdgvToday;
    }
}
