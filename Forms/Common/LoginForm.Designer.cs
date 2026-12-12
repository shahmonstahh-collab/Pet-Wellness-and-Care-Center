namespace PetCare.Forms.Common
{
    partial class LoginForm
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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtUsername = new System.Windows.Forms.Panel();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.pnlShadowtxtPassword = new System.Windows.Forms.Panel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlShadowbtnLogin = new System.Windows.Forms.Panel();
            this.btnRegister = new System.Windows.Forms.Button();
            this.pnlShadowbtnRegister = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 52);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "PetCare";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = false;
            this.lblSubtitle.Location = new System.Drawing.Point(0, 92);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(420, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Pet Care and Wellness Center";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = false;
            this.lblUsername.Location = new System.Drawing.Point(90, 150);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(240, 20);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.White;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Location = new System.Drawing.Point(90, 176);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(240, 25);
            this.txtUsername.TabIndex = 3;
            // 
            // pnlShadowtxtUsername
            // 
            this.pnlShadowtxtUsername.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtUsername.Location = new System.Drawing.Point(94, 180);
            this.pnlShadowtxtUsername.Name = "pnlShadowtxtUsername";
            this.pnlShadowtxtUsername.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtUsername.TabIndex = 99;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = false;
            this.lblPassword.Location = new System.Drawing.Point(90, 214);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(240, 20);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Location = new System.Drawing.Point(90, 240);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(240, 25);
            this.txtPassword.TabIndex = 5;
            // 
            // pnlShadowtxtPassword
            // 
            this.pnlShadowtxtPassword.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowtxtPassword.Location = new System.Drawing.Point(94, 244);
            this.pnlShadowtxtPassword.Name = "pnlShadowtxtPassword";
            this.pnlShadowtxtPassword.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowtxtPassword.TabIndex = 99;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnLogin.FlatAppearance.BorderSize = 2;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnLogin.Location = new System.Drawing.Point(90, 296);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(240, 36);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // pnlShadowbtnLogin
            // 
            this.pnlShadowbtnLogin.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnLogin.Location = new System.Drawing.Point(94, 300);
            this.pnlShadowbtnLogin.Name = "pnlShadowbtnLogin";
            this.pnlShadowbtnLogin.Size = new System.Drawing.Size(240, 36);
            this.pnlShadowbtnLogin.TabIndex = 99;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnRegister.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnRegister.FlatAppearance.BorderSize = 2;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnRegister.Location = new System.Drawing.Point(90, 344);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(240, 36);
            this.btnRegister.TabIndex = 7;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // pnlShadowbtnRegister
            // 
            this.pnlShadowbtnRegister.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnRegister.Location = new System.Drawing.Point(94, 348);
            this.pnlShadowbtnRegister.Name = "pnlShadowbtnRegister";
            this.pnlShadowbtnRegister.Size = new System.Drawing.Size(240, 36);
            this.pnlShadowbtnRegister.TabIndex = 99;
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(420, 480);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.pnlShadowtxtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.pnlShadowtxtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.pnlShadowbtnLogin);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.pnlShadowbtnRegister);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Login";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Panel pnlShadowtxtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Panel pnlShadowtxtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Panel pnlShadowbtnLogin;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Panel pnlShadowbtnRegister;
    }
}
