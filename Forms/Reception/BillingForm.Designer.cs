namespace PetCare.Forms.Reception
{
    partial class BillingForm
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
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbMethod = new System.Windows.Forms.Panel();
            this.btnPay = new System.Windows.Forms.Button();
            this.pnlShadowbtnPay = new System.Windows.Forms.Panel();
            this.dgvUnpaid = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvUnpaid = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnpaid)).BeginInit();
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
            this.lblTitle.Text = "Billing";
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
            // lblAmount
            // 
            this.lblAmount.AutoSize = false;
            this.lblAmount.Location = new System.Drawing.Point(20, 144);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(240, 25);
            this.lblAmount.TabIndex = 3;
            this.lblAmount.Text = "Amount: Tk 0";
            // 
            // lblMethod
            // 
            this.lblMethod.AutoSize = false;
            this.lblMethod.Location = new System.Drawing.Point(20, 184);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Size = new System.Drawing.Size(240, 20);
            this.lblMethod.TabIndex = 4;
            this.lblMethod.Text = "Method";
            // 
            // cmbMethod
            // 
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMethod.Items.AddRange(new object[] { "Cash", "Card", "bKash" });
            this.cmbMethod.Location = new System.Drawing.Point(20, 210);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(240, 25);
            this.cmbMethod.TabIndex = 5;
            // 
            // pnlShadowcmbMethod
            // 
            this.pnlShadowcmbMethod.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbMethod.Location = new System.Drawing.Point(24, 214);
            this.pnlShadowcmbMethod.Name = "pnlShadowcmbMethod";
            this.pnlShadowcmbMethod.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbMethod.TabIndex = 99;
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnPay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnPay.FlatAppearance.BorderSize = 2;
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnPay.Location = new System.Drawing.Point(20, 256);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(110, 36);
            this.btnPay.TabIndex = 6;
            this.btnPay.Text = "Pay";
            this.btnPay.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnPay
            // 
            this.pnlShadowbtnPay.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnPay.Location = new System.Drawing.Point(24, 260);
            this.pnlShadowbtnPay.Name = "pnlShadowbtnPay";
            this.pnlShadowbtnPay.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnPay.TabIndex = 99;
            // 
            // dgvUnpaid
            // 
            this.dgvUnpaid.AllowUserToAddRows = false;
            this.dgvUnpaid.AllowUserToDeleteRows = false;
            this.dgvUnpaid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUnpaid.BackgroundColor = System.Drawing.Color.White;
            this.dgvUnpaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvUnpaid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvUnpaid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvUnpaid.EnableHeadersVisualStyles = false;
            this.dgvUnpaid.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvUnpaid.Location = new System.Drawing.Point(290, 80);
            this.dgvUnpaid.MultiSelect = false;
            this.dgvUnpaid.Name = "dgvUnpaid";
            this.dgvUnpaid.ReadOnly = true;
            this.dgvUnpaid.RowHeadersVisible = false;
            this.dgvUnpaid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUnpaid.Size = new System.Drawing.Size(690, 500);
            this.dgvUnpaid.TabIndex = 7;
            // 
            // pnlShadowdgvUnpaid
            // 
            this.pnlShadowdgvUnpaid.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvUnpaid.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvUnpaid.Name = "pnlShadowdgvUnpaid";
            this.pnlShadowdgvUnpaid.Size = new System.Drawing.Size(690, 500);
            this.pnlShadowdgvUnpaid.TabIndex = 99;
            // 
            // BillingForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblAppointment);
            this.Controls.Add(this.cmbAppointment);
            this.Controls.Add(this.pnlShadowcmbAppointment);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblMethod);
            this.Controls.Add(this.cmbMethod);
            this.Controls.Add(this.pnlShadowcmbMethod);
            this.Controls.Add(this.btnPay);
            this.Controls.Add(this.pnlShadowbtnPay);
            this.Controls.Add(this.dgvUnpaid);
            this.Controls.Add(this.pnlShadowdgvUnpaid);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BillingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Billing";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnpaid)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAppointment;
        private System.Windows.Forms.ComboBox cmbAppointment;
        private System.Windows.Forms.Panel pnlShadowcmbAppointment;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Panel pnlShadowcmbMethod;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Panel pnlShadowbtnPay;
        private System.Windows.Forms.DataGridView dgvUnpaid;
        private System.Windows.Forms.Panel pnlShadowdgvUnpaid;
    }
}
