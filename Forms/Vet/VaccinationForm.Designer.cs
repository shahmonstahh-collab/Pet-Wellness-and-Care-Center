namespace PetCare.Forms.Vet
{
    partial class VaccinationForm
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
            this.lblPet = new System.Windows.Forms.Label();
            this.cmbPet = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbPet = new System.Windows.Forms.Panel();
            this.lblVaccine = new System.Windows.Forms.Label();
            this.txtVaccine = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtVaccine = new System.Windows.Forms.Panel();
            this.lblGiven = new System.Windows.Forms.Label();
            this.dtpGiven = new System.Windows.Forms.DateTimePicker();
            this.pnlShadowdtpGiven = new System.Windows.Forms.Panel();
            this.lblNextDue = new System.Windows.Forms.Label();
            this.dtpNextDue = new System.Windows.Forms.DateTimePicker();
            this.pnlShadowdtpNextDue = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlShadowbtnSave = new System.Windows.Forms.Panel();
            this.dgvVaccines = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvVaccines = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVaccines)).BeginInit();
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
            this.lblTitle.Text = "Vaccinations";
            // 
            // lblPet
            // 
            this.lblPet.AutoSize = false;
            this.lblPet.Location = new System.Drawing.Point(20, 80);
            this.lblPet.Name = "lblPet";
            this.lblPet.Size = new System.Drawing.Size(240, 20);
            this.lblPet.TabIndex = 1;
            this.lblPet.Text = "Pet";
            // 
            // cmbPet
            // 
            this.cmbPet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPet.Location = new System.Drawing.Point(20, 106);
            this.cmbPet.Name = "cmbPet";
            this.cmbPet.Size = new System.Drawing.Size(240, 25);
            this.cmbPet.TabIndex = 2;
            // 
            // pnlShadowcmbPet
            // 
            this.pnlShadowcmbPet.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbPet.Location = new System.Drawing.Point(24, 110);
            this.pnlShadowcmbPet.Name = "pnlShadowcmbPet";
            this.pnlShadowcmbPet.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbPet.TabIndex = 99;
            // 
            // lblVaccine
            // 
            this.lblVaccine.AutoSize = false;
            this.lblVaccine.Location = new System.Drawing.Point(20, 144);
            this.lblVaccine.Name = "lblVaccine";
            this.lblVaccine.Size = new System.Drawing.Size(240, 20);
            this.lblVaccine.TabIndex = 3;
            this.lblVaccine.Text = "Vaccine";
            // 
            // txtVaccine
            // 
            this.txtVaccine.BackColor = System.Drawing.Color.White;
            this.txtVaccine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVaccine.Location = new System.Drawing.Point(20, 170);
            this.txtVaccine.Name = "txtVaccine";
            this.txtVaccine.Size = new System.Drawing.Size(240, 25);
            this.txtVaccine.TabIndex = 4;
            // 
            // pnlShadowtxtVaccine
            // 
            this.pnlShadowtxtVaccine.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtVaccine.Location = new System.Drawing.Point(24, 174);
            this.pnlShadowtxtVaccine.Name = "pnlShadowtxtVaccine";
            this.pnlShadowtxtVaccine.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtVaccine.TabIndex = 99;
            // 
            // lblGiven
            // 
            this.lblGiven.AutoSize = false;
            this.lblGiven.Location = new System.Drawing.Point(20, 208);
            this.lblGiven.Name = "lblGiven";
            this.lblGiven.Size = new System.Drawing.Size(240, 20);
            this.lblGiven.TabIndex = 5;
            this.lblGiven.Text = "Given on";
            // 
            // dtpGiven
            // 
            this.dtpGiven.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpGiven.Location = new System.Drawing.Point(20, 234);
            this.dtpGiven.Name = "dtpGiven";
            this.dtpGiven.Size = new System.Drawing.Size(240, 25);
            this.dtpGiven.TabIndex = 6;
            // 
            // pnlShadowdtpGiven
            // 
            this.pnlShadowdtpGiven.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdtpGiven.Location = new System.Drawing.Point(24, 238);
            this.pnlShadowdtpGiven.Name = "pnlShadowdtpGiven";
            this.pnlShadowdtpGiven.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowdtpGiven.TabIndex = 99;
            // 
            // lblNextDue
            // 
            this.lblNextDue.AutoSize = false;
            this.lblNextDue.Location = new System.Drawing.Point(20, 272);
            this.lblNextDue.Name = "lblNextDue";
            this.lblNextDue.Size = new System.Drawing.Size(240, 20);
            this.lblNextDue.TabIndex = 7;
            this.lblNextDue.Text = "Next due";
            // 
            // dtpNextDue
            // 
            this.dtpNextDue.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNextDue.Location = new System.Drawing.Point(20, 298);
            this.dtpNextDue.Name = "dtpNextDue";
            this.dtpNextDue.Size = new System.Drawing.Size(240, 25);
            this.dtpNextDue.TabIndex = 8;
            // 
            // pnlShadowdtpNextDue
            // 
            this.pnlShadowdtpNextDue.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdtpNextDue.Location = new System.Drawing.Point(24, 302);
            this.pnlShadowdtpNextDue.Name = "pnlShadowdtpNextDue";
            this.pnlShadowdtpNextDue.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowdtpNextDue.TabIndex = 99;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSave.FlatAppearance.BorderSize = 2;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSave.Location = new System.Drawing.Point(20, 344);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 36);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnSave
            // 
            this.pnlShadowbtnSave.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnSave.Location = new System.Drawing.Point(24, 348);
            this.pnlShadowbtnSave.Name = "pnlShadowbtnSave";
            this.pnlShadowbtnSave.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnSave.TabIndex = 99;
            // 
            // dgvVaccines
            // 
            this.dgvVaccines.AllowUserToAddRows = false;
            this.dgvVaccines.AllowUserToDeleteRows = false;
            this.dgvVaccines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVaccines.BackgroundColor = System.Drawing.Color.White;
            this.dgvVaccines.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvVaccines.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvVaccines.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvVaccines.EnableHeadersVisualStyles = false;
            this.dgvVaccines.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvVaccines.Location = new System.Drawing.Point(290, 80);
            this.dgvVaccines.MultiSelect = false;
            this.dgvVaccines.Name = "dgvVaccines";
            this.dgvVaccines.ReadOnly = true;
            this.dgvVaccines.RowHeadersVisible = false;
            this.dgvVaccines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVaccines.Size = new System.Drawing.Size(690, 500);
            this.dgvVaccines.TabIndex = 10;
            // 
            // pnlShadowdgvVaccines
            // 
            this.pnlShadowdgvVaccines.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvVaccines.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvVaccines.Name = "pnlShadowdgvVaccines";
            this.pnlShadowdgvVaccines.Size = new System.Drawing.Size(690, 500);
            this.pnlShadowdgvVaccines.TabIndex = 99;
            // 
            // VaccinationForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblPet);
            this.Controls.Add(this.cmbPet);
            this.Controls.Add(this.pnlShadowcmbPet);
            this.Controls.Add(this.lblVaccine);
            this.Controls.Add(this.txtVaccine);
            this.Controls.Add(this.pnlShadowtxtVaccine);
            this.Controls.Add(this.lblGiven);
            this.Controls.Add(this.dtpGiven);
            this.Controls.Add(this.pnlShadowdtpGiven);
            this.Controls.Add(this.lblNextDue);
            this.Controls.Add(this.dtpNextDue);
            this.Controls.Add(this.pnlShadowdtpNextDue);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pnlShadowbtnSave);
            this.Controls.Add(this.dgvVaccines);
            this.Controls.Add(this.pnlShadowdgvVaccines);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "VaccinationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Vaccinations";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVaccines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPet;
        private System.Windows.Forms.ComboBox cmbPet;
        private System.Windows.Forms.Panel pnlShadowcmbPet;
        private System.Windows.Forms.Label lblVaccine;
        private System.Windows.Forms.TextBox txtVaccine;
        private System.Windows.Forms.Panel pnlShadowtxtVaccine;
        private System.Windows.Forms.Label lblGiven;
        private System.Windows.Forms.DateTimePicker dtpGiven;
        private System.Windows.Forms.Panel pnlShadowdtpGiven;
        private System.Windows.Forms.Label lblNextDue;
        private System.Windows.Forms.DateTimePicker dtpNextDue;
        private System.Windows.Forms.Panel pnlShadowdtpNextDue;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlShadowbtnSave;
        private System.Windows.Forms.DataGridView dgvVaccines;
        private System.Windows.Forms.Panel pnlShadowdgvVaccines;
    }
}
