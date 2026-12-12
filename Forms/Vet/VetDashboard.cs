using System;
using System.Windows.Forms;
using PetCare.Forms.Common;
using PetCare.Models;

namespace PetCare.Forms.Vet
{
    public partial class VetDashboard : Form
    {
        public VetDashboard()
        {
            InitializeComponent();
        }

        private void VetDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + Session.Current.FullName;
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            using (VetAppointmentsForm f = new VetAppointmentsForm())
            {
                f.ShowDialog();
            }
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            using (MedicalRecordForm f = new MedicalRecordForm())
            {
                f.ShowDialog();
            }
        }

        private void btnVaccination_Click(object sender, EventArgs e)
        {
            using (VaccinationForm f = new VaccinationForm())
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
