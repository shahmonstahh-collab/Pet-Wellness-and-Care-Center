using System;
using System.Windows.Forms;
using PetCare.Forms.Common;
using PetCare.Models;

namespace PetCare.Forms.Reception
{
    public partial class ReceptionDashboard : Form
    {
        public ReceptionDashboard()
        {
            InitializeComponent();
        }

        private void ReceptionDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + Session.Current.FullName;
        }

        private void btnOwners_Click(object sender, EventArgs e)
        {
            using (ManageOwnersPetsForm f = new ManageOwnersPetsForm())
            {
                f.ShowDialog();
            }
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            using (ScheduleAppointmentForm f = new ScheduleAppointmentForm())
            {
                f.ShowDialog();
            }
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            using (BillingForm f = new BillingForm())
            {
                f.ShowDialog();
            }
        }

        private void btnInvoices_Click(object sender, EventArgs e)
        {
            using (InvoiceHistoryForm f = new InvoiceHistoryForm())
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
