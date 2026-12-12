using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using PetCare.Data;
using PetCare.Models;

namespace PetCare.Forms.Common
{
    public partial class ChangePasswordForm : Form
    {
        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtNew.Text.Length < 4 || txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("New passwords must match and have at least 4 characters.");
                return;
            }

            int rows = Db.Execute("UPDATE Users SET PasswordHash = @new WHERE UserId = @id AND PasswordHash = @old",
                new SqlParameter("@new", Db.Hash(txtNew.Text)),
                new SqlParameter("@id", Session.Current.Id),
                new SqlParameter("@old", Db.Hash(txtOld.Text)));
            if (rows == 0)
            {
                MessageBox.Show("Old password is wrong.");
                return;
            }
            MessageBox.Show("Password changed.");
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
