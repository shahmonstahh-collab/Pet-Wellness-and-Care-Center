namespace PetCare.Forms.Admin
{
    partial class ManageServicesForm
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
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtName = new System.Windows.Forms.Panel();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.pnlShadownumPrice = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.pnlShadowbtnAdd = new System.Windows.Forms.Panel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.pnlShadowbtnUpdate = new System.Windows.Forms.Panel();
            this.btnDeactivate = new System.Windows.Forms.Button();
            this.pnlShadowbtnDeactivate = new System.Windows.Forms.Panel();
            this.dgvServices = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvServices = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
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
            this.lblTitle.Text = "Manage Services";
            // 
            // lblName
            // 
            this.lblName.AutoSize = false;
            this.lblName.Location = new System.Drawing.Point(20, 80);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(240, 20);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Service name";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Location = new System.Drawing.Point(20, 106);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(240, 25);
            this.txtName.TabIndex = 2;
            // 
            // pnlShadowtxtName
            // 
            this.pnlShadowtxtName.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtName.Location = new System.Drawing.Point(24, 110);
            this.pnlShadowtxtName.Name = "pnlShadowtxtName";
            this.pnlShadowtxtName.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtName.TabIndex = 99;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = false;
            this.lblPrice.Location = new System.Drawing.Point(20, 144);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(240, 20);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "Price";
            // 
            // numPrice
            // 
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Location = new System.Drawing.Point(20, 170);
            this.numPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(240, 25);
            this.numPrice.TabIndex = 4;
            // 
            // pnlShadownumPrice
            // 
            this.pnlShadownumPrice.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadownumPrice.Location = new System.Drawing.Point(24, 174);
            this.pnlShadownumPrice.Name = "pnlShadownumPrice";
            this.pnlShadownumPrice.Size = new System.Drawing.Size(240, 25);
            this.pnlShadownumPrice.TabIndex = 99;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAdd.FlatAppearance.BorderSize = 2;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAdd.Location = new System.Drawing.Point(20, 216);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 36);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnAdd
            // 
            this.pnlShadowbtnAdd.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnAdd.Location = new System.Drawing.Point(24, 220);
            this.pnlShadowbtnAdd.Name = "pnlShadowbtnAdd";
            this.pnlShadowbtnAdd.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnAdd.TabIndex = 99;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnUpdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnUpdate.FlatAppearance.BorderSize = 2;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnUpdate.Location = new System.Drawing.Point(150, 216);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 36);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnUpdate
            // 
            this.pnlShadowbtnUpdate.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnUpdate.Location = new System.Drawing.Point(154, 220);
            this.pnlShadowbtnUpdate.Name = "pnlShadowbtnUpdate";
            this.pnlShadowbtnUpdate.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnUpdate.TabIndex = 99;
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.BackColor = System.Drawing.Color.FromArgb(246, 190, 160);
            this.btnDeactivate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnDeactivate.FlatAppearance.BorderSize = 2;
            this.btnDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeactivate.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnDeactivate.Location = new System.Drawing.Point(20, 262);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(110, 36);
            this.btnDeactivate.TabIndex = 7;
            this.btnDeactivate.Text = "Deactivate";
            this.btnDeactivate.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnDeactivate
            // 
            this.pnlShadowbtnDeactivate.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnDeactivate.Location = new System.Drawing.Point(24, 266);
            this.pnlShadowbtnDeactivate.Name = "pnlShadowbtnDeactivate";
            this.pnlShadowbtnDeactivate.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnDeactivate.TabIndex = 99;
            // 
            // dgvServices
            // 
            this.dgvServices.AllowUserToAddRows = false;
            this.dgvServices.AllowUserToDeleteRows = false;
            this.dgvServices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvServices.BackgroundColor = System.Drawing.Color.White;
            this.dgvServices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvServices.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvServices.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvServices.EnableHeadersVisualStyles = false;
            this.dgvServices.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvServices.Location = new System.Drawing.Point(290, 80);
            this.dgvServices.MultiSelect = false;
            this.dgvServices.Name = "dgvServices";
            this.dgvServices.ReadOnly = true;
            this.dgvServices.RowHeadersVisible = false;
            this.dgvServices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvServices.Size = new System.Drawing.Size(690, 500);
            this.dgvServices.TabIndex = 8;
            // 
            // pnlShadowdgvServices
            // 
            this.pnlShadowdgvServices.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvServices.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvServices.Name = "pnlShadowdgvServices";
            this.pnlShadowdgvServices.Size = new System.Drawing.Size(690, 500);
            this.pnlShadowdgvServices.TabIndex = 99;
            // 
            // ManageServicesForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.pnlShadowtxtName);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.pnlShadownumPrice);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.pnlShadowbtnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.pnlShadowbtnUpdate);
            this.Controls.Add(this.btnDeactivate);
            this.Controls.Add(this.pnlShadowbtnDeactivate);
            this.Controls.Add(this.dgvServices);
            this.Controls.Add(this.pnlShadowdgvServices);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ManageServicesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Manage Services";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Panel pnlShadowtxtName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Panel pnlShadownumPrice;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel pnlShadowbtnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Panel pnlShadowbtnUpdate;
        private System.Windows.Forms.Button btnDeactivate;
        private System.Windows.Forms.Panel pnlShadowbtnDeactivate;
        private System.Windows.Forms.DataGridView dgvServices;
        private System.Windows.Forms.Panel pnlShadowdgvServices;
    }
}
