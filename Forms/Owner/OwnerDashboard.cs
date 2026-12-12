using System;
using System.Windows.Forms;
using PetCare.Forms.Common;
using PetCare.Models;

namespace PetCare.Forms.Owner
{
    public partial class OwnerDashboard : Form
    {
        public OwnerDashboard()
        {
            InitializeComponent();
        }

        private void OwnerDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + Session.Current.FullName;
        }

        private void btnPets_Click(object sender, EventArgs e)
        {
            using (MyPetsForm f = new MyPetsForm())
            {
                f.ShowDialog();
            }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            using (BookAppointmentForm f = new BookAppointmentForm())
            {
                f.ShowDialog();
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            using (MyHistoryForm f = new MyHistoryForm())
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
