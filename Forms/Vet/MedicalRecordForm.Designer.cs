namespace PetCare.Forms.Vet
{
    partial class MedicalRecordForm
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
            this.lblAppointment = new System.Windows.Forms.Label();
            this.cmbAppointment = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbAppointment = new System.Windows.Forms.Panel();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtDiagnosis = new System.Windows.Forms.Panel();
            this.lblPrescription = new System.Windows.Forms.Label();
            this.txtPrescription = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtPrescription = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlShadowbtnSave = new System.Windows.Forms.Panel();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvRecords = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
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
            this.lblTitle.Text = "Medical Record";
            // 
            // lblAppointment
            // 
            this.lblAppointment.AutoSize = false;
            this.lblAppointment.Location = new System.Drawing.Point(20, 80);
            this.lblAppointment.Name = "lblAppointment";
            this.lblAppointment.Size = new System.Drawing.Size(240, 20);
            this.lblAppointment.TabIndex = 1;
            this.lblAppointment.Text = "Appointment";
            // 
            // cmbAppointment
            // 
            this.cmbAppointment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAppointment.Location = new System.Drawing.Point(20, 106);
            this.cmbAppointment.Name = "cmbAppointment";
            this.cmbAppointment.Size = new System.Drawing.Size(240, 25);
            this.cmbAppointment.TabIndex = 2;
            // 
            // pnlShadowcmbAppointment
            // 
            this.pnlShadowcmbAppointment.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbAppointment.Location = new System.Drawing.Point(24, 110);
            this.pnlShadowcmbAppointment.Name = "pnlShadowcmbAppointment";
            this.pnlShadowcmbAppointment.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbAppointment.TabIndex = 99;
            // 
            // lblDiagnosis
            // 
            this.lblDiagnosis.AutoSize = false;
            this.lblDiagnosis.Location = new System.Drawing.Point(20, 144);
            this.lblDiagnosis.Name = "lblDiagnosis";
            this.lblDiagnosis.Size = new System.Drawing.Size(240, 20);
            this.lblDiagnosis.TabIndex = 3;
            this.lblDiagnosis.Text = "Diagnosis";
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.BackColor = System.Drawing.Color.White;
            this.txtDiagnosis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiagnosis.Location = new System.Drawing.Point(20, 170);
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.Size = new System.Drawing.Size(240, 90);
            this.txtDiagnosis.TabIndex = 4;
            // 
            // pnlShadowtxtDiagnosis
            // 
            this.pnlShadowtxtDiagnosis.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtDiagnosis.Location = new System.Drawing.Point(24, 174);
            this.pnlShadowtxtDiagnosis.Name = "pnlShadowtxtDiagnosis";
            this.pnlShadowtxtDiagnosis.Size = new System.Drawing.Size(240, 90);
            this.pnlShadowtxtDiagnosis.TabIndex = 99;
            // 
            // lblPrescription
            // 
            this.lblPrescription.AutoSize = false;
            this.lblPrescription.Location = new System.Drawing.Point(20, 273);
            this.lblPrescription.Name = "lblPrescription";
            this.lblPrescription.Size = new System.Drawing.Size(240, 20);
            this.lblPrescription.TabIndex = 5;
            this.lblPrescription.Text = "Prescription";
            // 
            // txtPrescription
            // 
            this.txtPrescription.BackColor = System.Drawing.Color.White;
            this.txtPrescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrescription.Location = new System.Drawing.Point(20, 299);
            this.txtPrescription.Multiline = true;
            this.txtPrescription.Name = "txtPrescription";
            this.txtPrescription.Size = new System.Drawing.Size(240, 90);
            this.txtPrescription.TabIndex = 6;
            // 
            // pnlShadowtxtPrescription
            // 
            this.pnlShadowtxtPrescription.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtPrescription.Location = new System.Drawing.Point(24, 303);
            this.pnlShadowtxtPrescription.Name = "pnlShadowtxtPrescription";
            this.pnlShadowtxtPrescription.Size = new System.Drawing.Size(240, 90);
            this.pnlShadowtxtPrescription.TabIndex = 99;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSave.FlatAppearance.BorderSize = 2;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSave.Location = new System.Drawing.Point(20, 410);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 36);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnSave
            // 
            this.pnlShadowbtnSave.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnSave.Location = new System.Drawing.Point(24, 414);
            this.pnlShadowbtnSave.Name = "pnlShadowbtnSave";
            this.pnlShadowbtnSave.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnSave.TabIndex = 99;
            // 
            // dgvRecords
            // 
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.AllowUserToDeleteRows = false;
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvRecords.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvRecords.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvRecords.EnableHeadersVisualStyles = false;
            this.dgvRecords.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvRecords.Location = new System.Drawing.Point(290, 80);
            this.dgvRecords.MultiSelect = false;
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.RowHeadersVisible = false;
            this.dgvRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecords.Size = new System.Drawing.Size(690, 500);
            this.dgvRecords.TabIndex = 8;
            // 
            // pnlShadowdgvRecords
            // 
            this.pnlShadowdgvRecords.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvRecords.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvRecords.Name = "pnlShadowdgvRecords";
            this.pnlShadowdgvRecords.Size = new System.Drawing.Size(690, 500);
            this.pnlShadowdgvRecords.TabIndex = 99;
            // 
            // MedicalRecordForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblAppointment);
            this.Controls.Add(this.cmbAppointment);
            this.Controls.Add(this.pnlShadowcmbAppointment);
            this.Controls.Add(this.lblDiagnosis);
            this.Controls.Add(this.txtDiagnosis);
            this.Controls.Add(this.pnlShadowtxtDiagnosis);
            this.Controls.Add(this.lblPrescription);
            this.Controls.Add(this.txtPrescription);
            this.Controls.Add(this.pnlShadowtxtPrescription);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pnlShadowbtnSave);
            this.Controls.Add(this.dgvRecords);
            this.Controls.Add(this.pnlShadowdgvRecords);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MedicalRecordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Medical Record";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAppointment;
        private System.Windows.Forms.ComboBox cmbAppointment;
        private System.Windows.Forms.Panel pnlShadowcmbAppointment;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.Panel pnlShadowtxtDiagnosis;
        private System.Windows.Forms.Label lblPrescription;
        private System.Windows.Forms.TextBox txtPrescription;
        private System.Windows.Forms.Panel pnlShadowtxtPrescription;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlShadowbtnSave;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Panel pnlShadowdgvRecords;
    }
}
