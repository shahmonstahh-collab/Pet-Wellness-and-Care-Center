namespace PetCare.Forms.Owner
{
    partial class OwnerDashboard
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
            this.btnPets = new System.Windows.Forms.Button();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblReminder = new System.Windows.Forms.Label();
            this.pnlShadowlblReminder = new System.Windows.Forms.Panel();
            this.dgvUpcoming = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvUpcoming = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).BeginInit();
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
            this.lblTitle.Text = "My Dashboard";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.pnlMenu.Controls.Add(this.lblApp);
            this.pnlMenu.Controls.Add(this.btnPets);
            this.pnlMenu.Controls.Add(this.btnBook);
            this.pnlMenu.Controls.Add(this.btnHistory);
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
            // btnPets
            // 
            this.btnPets.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnPets.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnPets.FlatAppearance.BorderSize = 2;
            this.btnPets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPets.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnPets.Location = new System.Drawing.Point(0, 72);
            this.btnPets.Name = "btnPets";
            this.btnPets.Size = new System.Drawing.Size(200, 44);
            this.btnPets.TabIndex = 1;
            this.btnPets.Text = "My pets";
            this.btnPets.UseVisualStyleBackColor = false;
            this.btnPets.Click += new System.EventHandler(this.btnPets_Click);
            // 
            // btnBook
            // 
            this.btnBook.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnBook.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnBook.FlatAppearance.BorderSize = 2;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnBook.Location = new System.Drawing.Point(0, 116);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(200, 44);
            this.btnBook.TabIndex = 2;
            this.btnBook.Text = "Book visit";
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnHistory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnHistory.FlatAppearance.BorderSize = 2;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnHistory.Location = new System.Drawing.Point(0, 160);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(200, 44);
            this.btnHistory.TabIndex = 3;
            this.btnHistory.Text = "My history";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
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
            // lblReminder
            // 
            this.lblReminder.AutoSize = false;
            this.lblReminder.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.lblReminder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReminder.Location = new System.Drawing.Point(220, 120);
            this.lblReminder.Name = "lblReminder";
            this.lblReminder.Size = new System.Drawing.Size(760, 70);
            this.lblReminder.TabIndex = 3;
            this.lblReminder.Text = "No vaccines due";
            this.lblReminder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlShadowlblReminder
            // 
            this.pnlShadowlblReminder.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowlblReminder.Location = new System.Drawing.Point(224, 124);
            this.pnlShadowlblReminder.Name = "pnlShadowlblReminder";
            this.pnlShadowlblReminder.Size = new System.Drawing.Size(760, 70);
            this.pnlShadowlblReminder.TabIndex = 99;
            // 
            // dgvUpcoming
            // 
            this.dgvUpcoming.AllowUserToAddRows = false;
            this.dgvUpcoming.AllowUserToDeleteRows = false;
            this.dgvUpcoming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpcoming.BackgroundColor = System.Drawing.Color.White;
            this.dgvUpcoming.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvUpcoming.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvUpcoming.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvUpcoming.EnableHeadersVisualStyles = false;
            this.dgvUpcoming.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvUpcoming.Location = new System.Drawing.Point(220, 210);
            this.dgvUpcoming.MultiSelect = false;
            this.dgvUpcoming.Name = "dgvUpcoming";
            this.dgvUpcoming.ReadOnly = true;
            this.dgvUpcoming.RowHeadersVisible = false;
            this.dgvUpcoming.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUpcoming.Size = new System.Drawing.Size(760, 370);
            this.dgvUpcoming.TabIndex = 4;
            // 
            // pnlShadowdgvUpcoming
            // 
            this.pnlShadowdgvUpcoming.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvUpcoming.Location = new System.Drawing.Point(224, 214);
            this.pnlShadowdgvUpcoming.Name = "pnlShadowdgvUpcoming";
            this.pnlShadowdgvUpcoming.Size = new System.Drawing.Size(760, 370);
            this.pnlShadowdgvUpcoming.TabIndex = 99;
            // 
            // OwnerDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblReminder);
            this.Controls.Add(this.pnlShadowlblReminder);
            this.Controls.Add(this.dgvUpcoming);
            this.Controls.Add(this.pnlShadowdgvUpcoming);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OwnerDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - My Dashboard";
            this.Load += new System.EventHandler(this.OwnerDashboard_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblApp;
        private System.Windows.Forms.Button btnPets;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblReminder;
        private System.Windows.Forms.Panel pnlShadowlblReminder;
        private System.Windows.Forms.DataGridView dgvUpcoming;
        private System.Windows.Forms.Panel pnlShadowdgvUpcoming;
    }
}
