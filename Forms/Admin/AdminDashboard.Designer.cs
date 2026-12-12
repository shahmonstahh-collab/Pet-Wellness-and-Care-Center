namespace PetCare.Forms.Admin
{
    partial class AdminDashboard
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
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblUsers = new System.Windows.Forms.Label();
            this.pnlShadowlblUsers = new System.Windows.Forms.Panel();
            this.lblPets = new System.Windows.Forms.Label();
            this.pnlShadowlblPets = new System.Windows.Forms.Panel();
            this.lblIncome = new System.Windows.Forms.Label();
            this.pnlShadowlblIncome = new System.Windows.Forms.Panel();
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
            this.lblTitle.Text = "Admin Dashboard";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.pnlMenu.Controls.Add(this.lblApp);
            this.pnlMenu.Controls.Add(this.btnUsers);
            this.pnlMenu.Controls.Add(this.btnServices);
            this.pnlMenu.Controls.Add(this.btnReports);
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
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnUsers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnUsers.FlatAppearance.BorderSize = 2;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnUsers.Location = new System.Drawing.Point(0, 72);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(200, 44);
            this.btnUsers.TabIndex = 1;
            this.btnUsers.Text = "Manage users";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnServices
            // 
            this.btnServices.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnServices.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnServices.FlatAppearance.BorderSize = 2;
            this.btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServices.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnServices.Location = new System.Drawing.Point(0, 116);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(200, 44);
            this.btnServices.TabIndex = 2;
            this.btnServices.Text = "Services";
            this.btnServices.UseVisualStyleBackColor = false;
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnReports.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnReports.FlatAppearance.BorderSize = 2;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnReports.Location = new System.Drawing.Point(0, 160);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(200, 44);
            this.btnReports.TabIndex = 3;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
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
            // lblUsers
            // 
            this.lblUsers.AutoSize = false;
            this.lblUsers.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.lblUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblUsers.Location = new System.Drawing.Point(220, 120);
            this.lblUsers.Name = "lblUsers";
            this.lblUsers.Size = new System.Drawing.Size(240, 70);
            this.lblUsers.TabIndex = 3;
            this.lblUsers.Text = "Users";
            this.lblUsers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlShadowlblUsers
            // 
            this.pnlShadowlblUsers.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowlblUsers.Location = new System.Drawing.Point(224, 124);
            this.pnlShadowlblUsers.Name = "pnlShadowlblUsers";
            this.pnlShadowlblUsers.Size = new System.Drawing.Size(240, 70);
            this.pnlShadowlblUsers.TabIndex = 99;
            // 
            // lblPets
            // 
            this.lblPets.AutoSize = false;
            this.lblPets.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.lblPets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPets.Location = new System.Drawing.Point(480, 120);
            this.lblPets.Name = "lblPets";
            this.lblPets.Size = new System.Drawing.Size(240, 70);
            this.lblPets.TabIndex = 4;
            this.lblPets.Text = "Pets";
            this.lblPets.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlShadowlblPets
            // 
            this.pnlShadowlblPets.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowlblPets.Location = new System.Drawing.Point(484, 124);
            this.pnlShadowlblPets.Name = "pnlShadowlblPets";
            this.pnlShadowlblPets.Size = new System.Drawing.Size(240, 70);
            this.pnlShadowlblPets.TabIndex = 99;
            // 
            // lblIncome
            // 
            this.lblIncome.AutoSize = false;
            this.lblIncome.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.lblIncome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIncome.Location = new System.Drawing.Point(740, 120);
            this.lblIncome.Name = "lblIncome";
            this.lblIncome.Size = new System.Drawing.Size(240, 70);
            this.lblIncome.TabIndex = 5;
            this.lblIncome.Text = "Income";
            this.lblIncome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlShadowlblIncome
            // 
            this.pnlShadowlblIncome.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowlblIncome.Location = new System.Drawing.Point(744, 124);
            this.pnlShadowlblIncome.Name = "pnlShadowlblIncome";
            this.pnlShadowlblIncome.Size = new System.Drawing.Size(240, 70);
            this.pnlShadowlblIncome.TabIndex = 99;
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
            this.dgvToday.TabIndex = 6;
            // 
            // pnlShadowdgvToday
            // 
            this.pnlShadowdgvToday.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvToday.Location = new System.Drawing.Point(224, 214);
            this.pnlShadowdgvToday.Name = "pnlShadowdgvToday";
            this.pnlShadowdgvToday.Size = new System.Drawing.Size(760, 370);
            this.pnlShadowdgvToday.TabIndex = 99;
            // 
            // AdminDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblUsers);
            this.Controls.Add(this.pnlShadowlblUsers);
            this.Controls.Add(this.lblPets);
            this.Controls.Add(this.pnlShadowlblPets);
            this.Controls.Add(this.lblIncome);
            this.Controls.Add(this.pnlShadowlblIncome);
            this.Controls.Add(this.dgvToday);
            this.Controls.Add(this.pnlShadowdgvToday);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Admin Dashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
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
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblUsers;
        private System.Windows.Forms.Panel pnlShadowlblUsers;
        private System.Windows.Forms.Label lblPets;
        private System.Windows.Forms.Panel pnlShadowlblPets;
        private System.Windows.Forms.Label lblIncome;
        private System.Windows.Forms.Panel pnlShadowlblIncome;
        private System.Windows.Forms.DataGridView dgvToday;
        private System.Windows.Forms.Panel pnlShadowdgvToday;
    }
}
