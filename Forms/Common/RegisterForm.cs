using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using PetCare.Data;

namespace PetCare.Forms.Common
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim() == "" || txtPhone.Text.Trim() == "" || txtUsername.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (txtPassword.Text.Length < 4 || txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords must match and have at least 4 characters.");
                return;
            }

            var found = Db.Query("SELECT UserId FROM Users WHERE Username = @u",
                new SqlParameter("@u", txtUsername.Text.Trim()));
            if (found.Rows.Count > 0)
            {
                MessageBox.Show("That username is taken.");
                return;
            }

            Db.Execute("INSERT INTO Users (FullName, Username, PasswordHash, Phone, Role) VALUES (@n, @u, @p, @ph, 'Owner')",
                new SqlParameter("@n", txtFullName.Text.Trim()),
                new SqlParameter("@u", txtUsername.Text.Trim()),
                new SqlParameter("@p", Db.Hash(txtPassword.Text)),
                new SqlParameter("@ph", txtPhone.Text.Trim()));
            MessageBox.Show("Account created. You can log in now.");
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
