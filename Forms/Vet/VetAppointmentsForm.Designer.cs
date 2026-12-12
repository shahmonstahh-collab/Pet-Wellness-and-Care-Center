namespace PetCare.Forms.Vet
{
    partial class VetAppointmentsForm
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
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.pnlShadowdtpDate = new System.Windows.Forms.Panel();
            this.btnShow = new System.Windows.Forms.Button();
            this.pnlShadowbtnShow = new System.Windows.Forms.Panel();
            this.btnComplete = new System.Windows.Forms.Button();
            this.pnlShadowbtnComplete = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvAppointments = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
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
            this.lblTitle.Text = "Appointments";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = false;
            this.lblDate.Location = new System.Drawing.Point(20, 80);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(240, 20);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(20, 106);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(240, 25);
            this.dtpDate.TabIndex = 2;
            // 
            // pnlShadowdtpDate
            // 
            this.pnlShadowdtpDate.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdtpDate.Location = new System.Drawing.Point(24, 110);
            this.pnlShadowdtpDate.Name = "pnlShadowdtpDate";
            this.pnlShadowdtpDate.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowdtpDate.TabIndex = 99;
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnShow.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnShow.FlatAppearance.BorderSize = 2;
            this.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnShow.Location = new System.Drawing.Point(20, 152);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(110, 36);
            this.btnShow.TabIndex = 3;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnShow
            // 
            this.pnlShadowbtnShow.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnShow.Location = new System.Drawing.Point(24, 156);
            this.pnlShadowbtnShow.Name = "pnlShadowbtnShow";
            this.pnlShadowbtnShow.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnShow.TabIndex = 99;
            // 
            // btnComplete
            // 
            this.btnComplete.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnComplete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnComplete.FlatAppearance.BorderSize = 2;
            this.btnComplete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComplete.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnComplete.Location = new System.Drawing.Point(150, 152);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(110, 36);
            this.btnComplete.TabIndex = 4;
            this.btnComplete.Text = "Mark done";
            this.btnComplete.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnComplete
            // 
            this.pnlShadowbtnComplete.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnComplete.Location = new System.Drawing.Point(154, 156);
            this.pnlShadowbtnComplete.Name = "pnlShadowbtnComplete";
            this.pnlShadowbtnComplete.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnComplete.TabIndex = 99;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAppointments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAppointments.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvAppointments.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvAppointments.EnableHeadersVisualStyles = false;
            this.dgvAppointments.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvAppointments.Location = new System.Drawing.Point(290, 80);
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(690, 500);
            this.dgvAppointments.TabIndex = 5;
            // 
            // pnlShadowdgvAppointments
            // 
            this.pnlShadowdgvAppointments.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvAppointments.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvAppointments.Name = "pnlShadowdgvAppointments";
            this.pnlShadowdgvAppointments.Size = new System.Drawing.Size(690, 500);
            this.pnlShadowdgvAppointments.TabIndex = 99;
            // 
            // VetAppointmentsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.pnlShadowdtpDate);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.pnlShadowbtnShow);
            this.Controls.Add(this.btnComplete);
            this.Controls.Add(this.pnlShadowbtnComplete);
            this.Controls.Add(this.dgvAppointments);
            this.Controls.Add(this.pnlShadowdgvAppointments);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "VetAppointmentsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Appointments";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Panel pnlShadowdtpDate;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Panel pnlShadowbtnShow;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.Panel pnlShadowbtnComplete;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Panel pnlShadowdgvAppointments;
    }
}
