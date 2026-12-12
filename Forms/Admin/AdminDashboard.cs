using System;
using System.Windows.Forms;
using PetCare.Forms.Common;
using PetCare.Models;

namespace PetCare.Forms.Admin
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + Session.Current.FullName;
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            using (ManageUsersForm f = new ManageUsersForm())
            {
                f.ShowDialog();
            }
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            using (ManageServicesForm f = new ManageServicesForm())
            {
                f.ShowDialog();
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (ReportsForm f = new ReportsForm())
            {
                f.ShowDialog();
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using (ChangePasswordForm f = new ChangePasswordForm())
            {
                f.ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
