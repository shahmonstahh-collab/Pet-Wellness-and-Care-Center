namespace PetCare.Forms.Reception
{
    partial class InvoiceHistoryForm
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
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtSearch = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.pnlShadowbtnSearch = new System.Windows.Forms.Panel();
            this.btnReceipt = new System.Windows.Forms.Button();
            this.pnlShadowbtnReceipt = new System.Windows.Forms.Panel();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvInvoices = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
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
            this.lblTitle.Text = "Invoice History";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = false;
            this.lblSearch.Location = new System.Drawing.Point(20, 80);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(240, 20);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Location = new System.Drawing.Point(20, 106);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 25);
            this.txtSearch.TabIndex = 2;
            // 
            // pnlShadowtxtSearch
            // 
            this.pnlShadowtxtSearch.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtSearch.Location = new System.Drawing.Point(24, 110);
            this.pnlShadowtxtSearch.Name = "pnlShadowtxtSearch";
            this.pnlShadowtxtSearch.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtSearch.TabIndex = 99;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSearch.FlatAppearance.BorderSize = 2;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSearch.Location = new System.Drawing.Point(20, 152);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 36);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnSearch
            // 
            this.pnlShadowbtnSearch.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnSearch.Location = new System.Drawing.Point(24, 156);
            this.pnlShadowbtnSearch.Name = "pnlShadowbtnSearch";
            this.pnlShadowbtnSearch.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnSearch.TabIndex = 99;
            // 
            // btnReceipt
            // 
            this.btnReceipt.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnReceipt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnReceipt.FlatAppearance.BorderSize = 2;
            this.btnReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceipt.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnReceipt.Location = new System.Drawing.Point(150, 152);
            this.btnReceipt.Name = "btnReceipt";
            this.btnReceipt.Size = new System.Drawing.Size(110, 36);
            this.btnReceipt.TabIndex = 4;
            this.btnReceipt.Text = "Receipt";
            this.btnReceipt.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnReceipt
            // 
            this.pnlShadowbtnReceipt.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnReceipt.Location = new System.Drawing.Point(154, 156);
            this.pnlShadowbtnReceipt.Name = "pnlShadowbtnReceipt";
            this.pnlShadowbtnReceipt.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnReceipt.TabIndex = 99;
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
            this.dgvInvoices.Location = new System.Drawing.Point(290, 80);
            this.dgvInvoices.MultiSelect = false;
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.ReadOnly = true;
            this.dgvInvoices.RowHeadersVisible = false;
            this.dgvInvoices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInvoices.Size = new System.Drawing.Size(690, 500);
            this.dgvInvoices.TabIndex = 5;
            // 
            // pnlShadowdgvInvoices
            // 
            this.pnlShadowdgvInvoices.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvInvoices.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvInvoices.Name = "pnlShadowdgvInvoices";
            this.pnlShadowdgvInvoices.Size = new System.Drawing.Size(690, 500);
            this.pnlShadowdgvInvoices.TabIndex = 99;
            // 
            // InvoiceHistoryForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.pnlShadowtxtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.pnlShadowbtnSearch);
            this.Controls.Add(this.btnReceipt);
            this.Controls.Add(this.pnlShadowbtnReceipt);
            this.Controls.Add(this.dgvInvoices);
            this.Controls.Add(this.pnlShadowdgvInvoices);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "InvoiceHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Invoice History";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlShadowtxtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel pnlShadowbtnSearch;
        private System.Windows.Forms.Button btnReceipt;
        private System.Windows.Forms.Panel pnlShadowbtnReceipt;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.Panel pnlShadowdgvInvoices;
    }
}
