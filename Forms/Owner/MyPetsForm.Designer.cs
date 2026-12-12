namespace PetCare.Forms.Owner
{
    partial class MyPetsForm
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
            this.lblSpecies = new System.Windows.Forms.Label();
            this.cmbSpecies = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbSpecies = new System.Windows.Forms.Panel();
            this.lblBreed = new System.Windows.Forms.Label();
            this.txtBreed = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtBreed = new System.Windows.Forms.Panel();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.pnlShadowdtpBirth = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.pnlShadowbtnAdd = new System.Windows.Forms.Panel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.pnlShadowbtnUpdate = new System.Windows.Forms.Panel();
            this.dgvPets = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvPets = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).BeginInit();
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
            this.lblTitle.Text = "My Pets";
            // 
            // lblName
            // 
            this.lblName.AutoSize = false;
            this.lblName.Location = new System.Drawing.Point(20, 80);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(240, 20);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Pet name";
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
            // lblSpecies
            // 
            this.lblSpecies.AutoSize = false;
            this.lblSpecies.Location = new System.Drawing.Point(20, 144);
            this.lblSpecies.Name = "lblSpecies";
            this.lblSpecies.Size = new System.Drawing.Size(240, 20);
            this.lblSpecies.TabIndex = 3;
            this.lblSpecies.Text = "Species";
            // 
            // cmbSpecies
            // 
            this.cmbSpecies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSpecies.Items.AddRange(new object[] { "Cat", "Dog", "Bird", "Rabbit", "Other" });
            this.cmbSpecies.Location = new System.Drawing.Point(20, 170);
            this.cmbSpecies.Name = "cmbSpecies";
            this.cmbSpecies.Size = new System.Drawing.Size(240, 25);
            this.cmbSpecies.TabIndex = 4;
            // 
            // pnlShadowcmbSpecies
            // 
            this.pnlShadowcmbSpecies.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbSpecies.Location = new System.Drawing.Point(24, 174);
            this.pnlShadowcmbSpecies.Name = "pnlShadowcmbSpecies";
            this.pnlShadowcmbSpecies.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbSpecies.TabIndex = 99;
            // 
            // lblBreed
            // 
            this.lblBreed.AutoSize = false;
            this.lblBreed.Location = new System.Drawing.Point(20, 208);
            this.lblBreed.Name = "lblBreed";
            this.lblBreed.Size = new System.Drawing.Size(240, 20);
            this.lblBreed.TabIndex = 5;
            this.lblBreed.Text = "Breed";
            // 
            // txtBreed
            // 
            this.txtBreed.BackColor = System.Drawing.Color.White;
            this.txtBreed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBreed.Location = new System.Drawing.Point(20, 234);
            this.txtBreed.Name = "txtBreed";
            this.txtBreed.Size = new System.Drawing.Size(240, 25);
            this.txtBreed.TabIndex = 6;
            // 
            // pnlShadowtxtBreed
            // 
            this.pnlShadowtxtBreed.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtBreed.Location = new System.Drawing.Point(24, 238);
            this.pnlShadowtxtBreed.Name = "pnlShadowtxtBreed";
            this.pnlShadowtxtBreed.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtBreed.TabIndex = 99;
            // 
            // lblBirth
            // 
            this.lblBirth.AutoSize = false;
            this.lblBirth.Location = new System.Drawing.Point(20, 272);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(240, 20);
            this.lblBirth.TabIndex = 7;
            this.lblBirth.Text = "Birth date";
            // 
            // dtpBirth
            // 
            this.dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirth.Location = new System.Drawing.Point(20, 298);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new System.Drawing.Size(240, 25);
            this.dtpBirth.TabIndex = 8;
            // 
            // pnlShadowdtpBirth
            // 
            this.pnlShadowdtpBirth.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdtpBirth.Location = new System.Drawing.Point(24, 302);
            this.pnlShadowdtpBirth.Name = "pnlShadowdtpBirth";
            this.pnlShadowdtpBirth.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowdtpBirth.TabIndex = 99;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAdd.FlatAppearance.BorderSize = 2;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAdd.Location = new System.Drawing.Point(20, 344);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 36);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnAdd
            // 
            this.pnlShadowbtnAdd.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnAdd.Location = new System.Drawing.Point(24, 348);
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
            this.btnUpdate.Location = new System.Drawing.Point(150, 344);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 36);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnUpdate
            // 
            this.pnlShadowbtnUpdate.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnUpdate.Location = new System.Drawing.Point(154, 348);
            this.pnlShadowbtnUpdate.Name = "pnlShadowbtnUpdate";
            this.pnlShadowbtnUpdate.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnUpdate.TabIndex = 99;
            // 
            // dgvPets
            // 
            this.dgvPets.AllowUserToAddRows = false;
            this.dgvPets.AllowUserToDeleteRows = false;
            this.dgvPets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPets.BackgroundColor = System.Drawing.Color.White;
            this.dgvPets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPets.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvPets.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvPets.EnableHeadersVisualStyles = false;
            this.dgvPets.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvPets.Location = new System.Drawing.Point(290, 80);
            this.dgvPets.MultiSelect = false;
            this.dgvPets.Name = "dgvPets";
            this.dgvPets.ReadOnly = true;
            this.dgvPets.RowHeadersVisible = false;
            this.dgvPets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPets.Size = new System.Drawing.Size(690, 500);
            this.dgvPets.TabIndex = 11;
            // 
            // pnlShadowdgvPets
            // 
            this.pnlShadowdgvPets.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvPets.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvPets.Name = "pnlShadowdgvPets";
            this.pnlShadowdgvPets.Size = new System.Drawing.Size(690, 500);
            this.pnlShadowdgvPets.TabIndex = 99;
            // 
            // MyPetsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.pnlShadowtxtName);
            this.Controls.Add(this.lblSpecies);
            this.Controls.Add(this.cmbSpecies);
            this.Controls.Add(this.pnlShadowcmbSpecies);
            this.Controls.Add(this.lblBreed);
            this.Controls.Add(this.txtBreed);
            this.Controls.Add(this.pnlShadowtxtBreed);
            this.Controls.Add(this.lblBirth);
            this.Controls.Add(this.dtpBirth);
            this.Controls.Add(this.pnlShadowdtpBirth);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.pnlShadowbtnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.pnlShadowbtnUpdate);
            this.Controls.Add(this.dgvPets);
            this.Controls.Add(this.pnlShadowdgvPets);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MyPetsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - My Pets";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Panel pnlShadowtxtName;
        private System.Windows.Forms.Label lblSpecies;
        private System.Windows.Forms.ComboBox cmbSpecies;
        private System.Windows.Forms.Panel pnlShadowcmbSpecies;
        private System.Windows.Forms.Label lblBreed;
        private System.Windows.Forms.TextBox txtBreed;
        private System.Windows.Forms.Panel pnlShadowtxtBreed;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.Panel pnlShadowdtpBirth;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel pnlShadowbtnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Panel pnlShadowbtnUpdate;
        private System.Windows.Forms.DataGridView dgvPets;
        private System.Windows.Forms.Panel pnlShadowdgvPets;
    }
}
