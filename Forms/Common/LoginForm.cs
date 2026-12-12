using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using PetCare.Models;

namespace PetCare.Forms.Common
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Enter your username and password.");
                return;
            }

            try
            {
                if (!Auth.Login(txtUsername.Text.Trim(), txtPassword.Text))
                {
                    MessageBox.Show("Incorrect username or password.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Form dashboard;
                if (Session.Current.Role == "Admin")
                    dashboard = new Admin.AdminDashboard();
                else if (Session.Current.Role == "Vet")
                    dashboard = new Vet.VetDashboard();
                else if (Session.Current.Role == "Receptionist")
                    dashboard = new Reception.ReceptionDashboard();
                else if (Session.Current.Role == "Owner")
                    dashboard = new Owner.OwnerDashboard();
                else
                {
                    Session.Current = null;
                    MessageBox.Show("This account has an unknown role.");
                    return;
                }

                Hide();
                using (dashboard)
                {
                    dashboard.ShowDialog();
                }
                Session.Current = null;
                txtPassword.Clear();
                Show();
            }
            catch (SqlException)
            {
                MessageBox.Show("Cannot reach the database.");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var form = new RegisterForm())
            {
                form.ShowDialog();
            }
        }
    }
}
