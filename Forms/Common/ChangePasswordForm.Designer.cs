namespace PetCare.Forms.Common
{
    partial class ChangePasswordForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblOld = new System.Windows.Forms.Label();
            this.txtOld = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtOld = new System.Windows.Forms.Panel();
            this.lblNew = new System.Windows.Forms.Label();
            this.txtNew = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtNew = new System.Windows.Forms.Panel();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtConfirm = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlShadowbtnSave = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlShadowbtnBack = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Change Password";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOld
            // 
            this.lblOld.AutoSize = false;
            this.lblOld.Location = new System.Drawing.Point(90, 90);
            this.lblOld.Name = "lblOld";
            this.lblOld.Size = new System.Drawing.Size(240, 20);
            this.lblOld.TabIndex = 1;
            this.lblOld.Text = "Old password";
            // 
            // txtOld
            // 
            this.txtOld.BackColor = System.Drawing.Color.White;
            this.txtOld.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOld.Location = new System.Drawing.Point(90, 116);
            this.txtOld.Name = "txtOld";
            this.txtOld.PasswordChar = '*';
            this.txtOld.Size = new System.Drawing.Size(240, 25);
            this.txtOld.TabIndex = 2;
            // 
            // pnlShadowtxtOld
            // 
            this.pnlShadowtxtOld.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtOld.Location = new System.Drawing.Point(94, 120);
            this.pnlShadowtxtOld.Name = "pnlShadowtxtOld";
            this.pnlShadowtxtOld.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtOld.TabIndex = 99;
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = false;
            this.lblNew.Location = new System.Drawing.Point(90, 154);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(240, 20);
            this.lblNew.TabIndex = 3;
            this.lblNew.Text = "New password";
            // 
            // txtNew
            // 
            this.txtNew.BackColor = System.Drawing.Color.White;
            this.txtNew.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNew.Location = new System.Drawing.Point(90, 180);
            this.txtNew.Name = "txtNew";
            this.txtNew.PasswordChar = '*';
            this.txtNew.Size = new System.Drawing.Size(240, 25);
            this.txtNew.TabIndex = 4;
            // 
            // pnlShadowtxtNew
            // 
            this.pnlShadowtxtNew.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtNew.Location = new System.Drawing.Point(94, 184);
            this.pnlShadowtxtNew.Name = "pnlShadowtxtNew";
            this.pnlShadowtxtNew.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtNew.TabIndex = 99;
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = false;
            this.lblConfirm.Location = new System.Drawing.Point(90, 218);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(240, 20);
            this.lblConfirm.TabIndex = 5;
            this.lblConfirm.Text = "Confirm password";
            // 
            // txtConfirm
            // 
            this.txtConfirm.BackColor = System.Drawing.Color.White;
            this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirm.Location = new System.Drawing.Point(90, 244);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.PasswordChar = '*';
            this.txtConfirm.Size = new System.Drawing.Size(240, 25);
            this.txtConfirm.TabIndex = 6;
            // 
            // pnlShadowtxtConfirm
            // 
            this.pnlShadowtxtConfirm.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtConfirm.Location = new System.Drawing.Point(94, 248);
            this.pnlShadowtxtConfirm.Name = "pnlShadowtxtConfirm";
            this.pnlShadowtxtConfirm.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtConfirm.TabIndex = 99;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSave.FlatAppearance.BorderSize = 2;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnSave.Location = new System.Drawing.Point(90, 300);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(240, 36);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlShadowbtnSave
            // 
            this.pnlShadowbtnSave.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnSave.Location = new System.Drawing.Point(94, 304);
            this.pnlShadowbtnSave.Name = "pnlShadowbtnSave";
            this.pnlShadowbtnSave.Size = new System.Drawing.Size(240, 36);
            this.pnlShadowbtnSave.TabIndex = 99;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnBack.FlatAppearance.BorderSize = 2;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnBack.Location = new System.Drawing.Point(90, 348);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(240, 36);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pnlShadowbtnBack
            // 
            this.pnlShadowbtnBack.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnBack.Location = new System.Drawing.Point(94, 352);
            this.pnlShadowbtnBack.Name = "pnlShadowbtnBack";
            this.pnlShadowbtnBack.Size = new System.Drawing.Size(240, 36);
            this.pnlShadowbtnBack.TabIndex = 99;
            // 
            // ChangePasswordForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(420, 480);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblOld);
            this.Controls.Add(this.txtOld);
            this.Controls.Add(this.pnlShadowtxtOld);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.txtNew);
            this.Controls.Add(this.pnlShadowtxtNew);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.pnlShadowtxtConfirm);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pnlShadowbtnSave);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.pnlShadowbtnBack);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ChangePasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Change Password";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblOld;
        private System.Windows.Forms.TextBox txtOld;
        private System.Windows.Forms.Panel pnlShadowtxtOld;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.TextBox txtNew;
        private System.Windows.Forms.Panel pnlShadowtxtNew;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Panel pnlShadowtxtConfirm;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlShadowbtnSave;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlShadowbtnBack;
    }
}
