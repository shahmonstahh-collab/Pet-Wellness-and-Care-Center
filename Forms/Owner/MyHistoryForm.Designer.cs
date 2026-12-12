namespace PetCare.Forms.Owner
{
    partial class MyHistoryForm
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
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvRecords = new System.Windows.Forms.Panel();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvInvoices = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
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
            this.lblTitle.Text = "My History";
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
            this.dgvRecords.Size = new System.Drawing.Size(690, 240);
            this.dgvRecords.TabIndex = 3;
            // 
            // pnlShadowdgvRecords
            // 
            this.pnlShadowdgvRecords.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvRecords.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvRecords.Name = "pnlShadowdgvRecords";
            this.pnlShadowdgvRecords.Size = new System.Drawing.Size(690, 240);
            this.pnlShadowdgvRecords.TabIndex = 99;
            // 
            // dgvInvoices
            // 
            this.dgvInvoices.AllowUserToAddRows = false;
            this.dgvInvoices.AllowUserToDeleteRows = false;
            this.dgvInvoices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInvoices.BackgroundColor = System.Drawing.Color.White;
            this.dgvInvoices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvInvoices.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvInvoices.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvInvoices.EnableHeadersVisualStyles = false;
            this.dgvInvoices.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvInvoices.Location = new System.Drawing.Point(290, 340);
            this.dgvInvoices.MultiSelect = false;
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.ReadOnly = true;
            this.dgvInvoices.RowHeadersVisible = false;
            this.dgvInvoices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInvoices.Size = new System.Drawing.Size(690, 240);
            this.dgvInvoices.TabIndex = 4;
            // 
            // pnlShadowdgvInvoices
            // 
            this.pnlShadowdgvInvoices.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvInvoices.Location = new System.Drawing.Point(294, 344);
            this.pnlShadowdgvInvoices.Name = "pnlShadowdgvInvoices";
            this.pnlShadowdgvInvoices.Size = new System.Drawing.Size(690, 240);
            this.pnlShadowdgvInvoices.TabIndex = 99;
            // 
            // MyHistoryForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblPet);
            this.Controls.Add(this.cmbPet);
            this.Controls.Add(this.pnlShadowcmbPet);
            this.Controls.Add(this.dgvRecords);
            this.Controls.Add(this.pnlShadowdgvRecords);
            this.Controls.Add(this.dgvInvoices);
            this.Controls.Add(this.pnlShadowdgvInvoices);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MyHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - My History";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPet;
        private System.Windows.Forms.ComboBox cmbPet;
        private System.Windows.Forms.Panel pnlShadowcmbPet;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Panel pnlShadowdgvRecords;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.Panel pnlShadowdgvInvoices;
    }
}
