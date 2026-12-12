namespace PetCare.Forms.Reception
{
    partial class ManageOwnersPetsForm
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
            this.lblPetName = new System.Windows.Forms.Label();
            this.txtPetName = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtPetName = new System.Windows.Forms.Panel();
            this.lblSpecies = new System.Windows.Forms.Label();
            this.cmbSpecies = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbSpecies = new System.Windows.Forms.Panel();
            this.lblBreed = new System.Windows.Forms.Label();
            this.txtBreed = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtBreed = new System.Windows.Forms.Panel();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.pnlShadowdtpBirth = new System.Windows.Forms.Panel();
            this.btnAddOwner = new System.Windows.Forms.Button();
            this.pnlShadowbtnAddOwner = new System.Windows.Forms.Panel();
            this.btnAddPet = new System.Windows.Forms.Button();
            this.pnlShadowbtnAddPet = new System.Windows.Forms.Panel();
            this.dgvOwners = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvOwners = new System.Windows.Forms.Panel();
            this.dgvPets = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvPets = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOwners)).BeginInit();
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
            this.lblTitle.Text = "Owners and Pets";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = false;
            this.lblSearch.Location = new System.Drawing.Point(20, 80);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(240, 20);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search owner";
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
            this.btnSearch.Location = new System.Drawing.Point(20, 140);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 36);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnSearch
            // 
            this.pnlShadowbtnSearch.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnSearch.Location = new System.Drawing.Point(24, 144);
            this.pnlShadowbtnSearch.Name = "pnlShadowbtnSearch";
            this.pnlShadowbtnSearch.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnSearch.TabIndex = 99;
            // 
            // lblPetName
            // 
            this.lblPetName.AutoSize = false;
            this.lblPetName.Location = new System.Drawing.Point(20, 200);
            this.lblPetName.Name = "lblPetName";
            this.lblPetName.Size = new System.Drawing.Size(240, 20);
            this.lblPetName.TabIndex = 4;
            this.lblPetName.Text = "Pet name";
            // 
            // txtPetName
            // 
            this.txtPetName.BackColor = System.Drawing.Color.White;
            this.txtPetName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPetName.Location = new System.Drawing.Point(20, 226);
            this.txtPetName.Name = "txtPetName";
            this.txtPetName.Size = new System.Drawing.Size(240, 25);
            this.txtPetName.TabIndex = 5;
            // 
            // pnlShadowtxtPetName
            // 
            this.pnlShadowtxtPetName.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtPetName.Location = new System.Drawing.Point(24, 230);
            this.pnlShadowtxtPetName.Name = "pnlShadowtxtPetName";
            this.pnlShadowtxtPetName.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtPetName.TabIndex = 99;
            // 
            // lblSpecies
            // 
            this.lblSpecies.AutoSize = false;
            this.lblSpecies.Location = new System.Drawing.Point(20, 264);
            this.lblSpecies.Name = "lblSpecies";
            this.lblSpecies.Size = new System.Drawing.Size(240, 20);
            this.lblSpecies.TabIndex = 6;
            this.lblSpecies.Text = "Species";
            // 
            // cmbSpecies
            // 
            this.cmbSpecies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSpecies.Items.AddRange(new object[] { "Cat", "Dog", "Bird", "Rabbit", "Other" });
            this.cmbSpecies.Location = new System.Drawing.Point(20, 290);
            this.cmbSpecies.Name = "cmbSpecies";
            this.cmbSpecies.Size = new System.Drawing.Size(240, 25);
            this.cmbSpecies.TabIndex = 7;
            // 
            // pnlShadowcmbSpecies
            // 
            this.pnlShadowcmbSpecies.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbSpecies.Location = new System.Drawing.Point(24, 294);
            this.pnlShadowcmbSpecies.Name = "pnlShadowcmbSpecies";
            this.pnlShadowcmbSpecies.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbSpecies.TabIndex = 99;
            // 
            // lblBreed
            // 
            this.lblBreed.AutoSize = false;
            this.lblBreed.Location = new System.Drawing.Point(20, 328);
            this.lblBreed.Name = "lblBreed";
            this.lblBreed.Size = new System.Drawing.Size(240, 20);
            this.lblBreed.TabIndex = 8;
            this.lblBreed.Text = "Breed";
            // 
            // txtBreed
            // 
            this.txtBreed.BackColor = System.Drawing.Color.White;
            this.txtBreed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBreed.Location = new System.Drawing.Point(20, 354);
            this.txtBreed.Name = "txtBreed";
            this.txtBreed.Size = new System.Drawing.Size(240, 25);
            this.txtBreed.TabIndex = 9;
            // 
            // pnlShadowtxtBreed
            // 
            this.pnlShadowtxtBreed.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtBreed.Location = new System.Drawing.Point(24, 358);
            this.pnlShadowtxtBreed.Name = "pnlShadowtxtBreed";
            this.pnlShadowtxtBreed.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtBreed.TabIndex = 99;
            // 
            // lblBirth
            // 
            this.lblBirth.AutoSize = false;
            this.lblBirth.Location = new System.Drawing.Point(20, 392);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(240, 20);
            this.lblBirth.TabIndex = 10;
            this.lblBirth.Text = "Birth date";
            // 
            // dtpBirth
            // 
            this.dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirth.Location = new System.Drawing.Point(20, 418);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new System.Drawing.Size(240, 25);
            this.dtpBirth.TabIndex = 11;
            // 
            // pnlShadowdtpBirth
            // 
            this.pnlShadowdtpBirth.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdtpBirth.Location = new System.Drawing.Point(24, 422);
            this.pnlShadowdtpBirth.Name = "pnlShadowdtpBirth";
            this.pnlShadowdtpBirth.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowdtpBirth.TabIndex = 99;
            // 
            // btnAddOwner
            // 
            this.btnAddOwner.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnAddOwner.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAddOwner.FlatAppearance.BorderSize = 2;
            this.btnAddOwner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddOwner.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAddOwner.Location = new System.Drawing.Point(20, 465);
            this.btnAddOwner.Name = "btnAddOwner";
            this.btnAddOwner.Size = new System.Drawing.Size(110, 36);
            this.btnAddOwner.TabIndex = 12;
            this.btnAddOwner.Text = "Add owner";
            this.btnAddOwner.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnAddOwner
            // 
            this.pnlShadowbtnAddOwner.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnAddOwner.Location = new System.Drawing.Point(24, 469);
            this.pnlShadowbtnAddOwner.Name = "pnlShadowbtnAddOwner";
            this.pnlShadowbtnAddOwner.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnAddOwner.TabIndex = 99;
            // 
            // btnAddPet
            // 
            this.btnAddPet.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnAddPet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAddPet.FlatAppearance.BorderSize = 2;
            this.btnAddPet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPet.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnAddPet.Location = new System.Drawing.Point(150, 465);
            this.btnAddPet.Name = "btnAddPet";
            this.btnAddPet.Size = new System.Drawing.Size(110, 36);
            this.btnAddPet.TabIndex = 13;
            this.btnAddPet.Text = "Add pet";
            this.btnAddPet.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnAddPet
            // 
            this.pnlShadowbtnAddPet.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnAddPet.Location = new System.Drawing.Point(154, 469);
            this.pnlShadowbtnAddPet.Name = "pnlShadowbtnAddPet";
            this.pnlShadowbtnAddPet.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnAddPet.TabIndex = 99;
            // 
            // dgvOwners
            // 
            this.dgvOwners.AllowUserToAddRows = false;
            this.dgvOwners.AllowUserToDeleteRows = false;
            this.dgvOwners.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOwners.BackgroundColor = System.Drawing.Color.White;
            this.dgvOwners.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOwners.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvOwners.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvOwners.EnableHeadersVisualStyles = false;
            this.dgvOwners.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvOwners.Location = new System.Drawing.Point(290, 80);
            this.dgvOwners.MultiSelect = false;
            this.dgvOwners.Name = "dgvOwners";
            this.dgvOwners.ReadOnly = true;
            this.dgvOwners.RowHeadersVisible = false;
            this.dgvOwners.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOwners.Size = new System.Drawing.Size(690, 240);
            this.dgvOwners.TabIndex = 14;
            // 
            // pnlShadowdgvOwners
            // 
            this.pnlShadowdgvOwners.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvOwners.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvOwners.Name = "pnlShadowdgvOwners";
            this.pnlShadowdgvOwners.Size = new System.Drawing.Size(690, 240);
            this.pnlShadowdgvOwners.TabIndex = 99;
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
            this.dgvPets.Location = new System.Drawing.Point(290, 340);
            this.dgvPets.MultiSelect = false;
            this.dgvPets.Name = "dgvPets";
            this.dgvPets.ReadOnly = true;
            this.dgvPets.RowHeadersVisible = false;
            this.dgvPets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPets.Size = new System.Drawing.Size(690, 240);
            this.dgvPets.TabIndex = 15;
            // 
            // pnlShadowdgvPets
            // 
            this.pnlShadowdgvPets.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvPets.Location = new System.Drawing.Point(294, 344);
            this.pnlShadowdgvPets.Name = "pnlShadowdgvPets";
            this.pnlShadowdgvPets.Size = new System.Drawing.Size(690, 240);
            this.pnlShadowdgvPets.TabIndex = 99;
            // 
            // ManageOwnersPetsForm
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
            this.Controls.Add(this.lblPetName);
            this.Controls.Add(this.txtPetName);
            this.Controls.Add(this.pnlShadowtxtPetName);
            this.Controls.Add(this.lblSpecies);
            this.Controls.Add(this.cmbSpecies);
            this.Controls.Add(this.pnlShadowcmbSpecies);
            this.Controls.Add(this.lblBreed);
            this.Controls.Add(this.txtBreed);
            this.Controls.Add(this.pnlShadowtxtBreed);
            this.Controls.Add(this.lblBirth);
            this.Controls.Add(this.dtpBirth);
            this.Controls.Add(this.pnlShadowdtpBirth);
            this.Controls.Add(this.btnAddOwner);
            this.Controls.Add(this.pnlShadowbtnAddOwner);
            this.Controls.Add(this.btnAddPet);
            this.Controls.Add(this.pnlShadowbtnAddPet);
            this.Controls.Add(this.dgvOwners);
            this.Controls.Add(this.pnlShadowdgvOwners);
            this.Controls.Add(this.dgvPets);
            this.Controls.Add(this.pnlShadowdgvPets);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ManageOwnersPetsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Owners and Pets";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOwners)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).EndInit();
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
        private System.Windows.Forms.Label lblPetName;
        private System.Windows.Forms.TextBox txtPetName;
        private System.Windows.Forms.Panel pnlShadowtxtPetName;
        private System.Windows.Forms.Label lblSpecies;
        private System.Windows.Forms.ComboBox cmbSpecies;
        private System.Windows.Forms.Panel pnlShadowcmbSpecies;
        private System.Windows.Forms.Label lblBreed;
        private System.Windows.Forms.TextBox txtBreed;
        private System.Windows.Forms.Panel pnlShadowtxtBreed;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.Panel pnlShadowdtpBirth;
        private System.Windows.Forms.Button btnAddOwner;
        private System.Windows.Forms.Panel pnlShadowbtnAddOwner;
        private System.Windows.Forms.Button btnAddPet;
        private System.Windows.Forms.Panel pnlShadowbtnAddPet;
        private System.Windows.Forms.DataGridView dgvOwners;
        private System.Windows.Forms.Panel pnlShadowdgvOwners;
        private System.Windows.Forms.DataGridView dgvPets;
        private System.Windows.Forms.Panel pnlShadowdgvPets;
    }
}
