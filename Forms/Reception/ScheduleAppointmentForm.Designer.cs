namespace PetCare.Forms.Reception
{
    partial class ScheduleAppointmentForm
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
            this.lblPet = new System.Windows.Forms.Label();
            this.cmbPet = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbPet = new System.Windows.Forms.Panel();
            this.lblVet = new System.Windows.Forms.Label();
            this.cmbVet = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbVet = new System.Windows.Forms.Panel();
            this.lblService = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbService = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.pnlShadowdtpDate = new System.Windows.Forms.Panel();
            this.lblTime = new System.Windows.Forms.Label();
            this.cmbTime = new System.Windows.Forms.ComboBox();
            this.pnlShadowcmbTime = new System.Windows.Forms.Panel();
            this.btnBook = new System.Windows.Forms.Button();
            this.pnlShadowbtnBook = new System.Windows.Forms.Panel();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.pnlShadowbtnCancelBooking = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.pnlShadowdgvAppointments = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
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
            this.lblTitle.Text = "Schedule Appointment";
            // 
            // lblPet
            // 
            this.lblPet.AutoSize = false;
            this.lblPet.Location = new System.Drawing.Point(20, 80);
            this.lblPet.Name = "lblPet";
            this.lblPet.Size = new System.Drawing.Size(240, 20);
            this.lblPet.TabIndex = 1;
            this.lblPet.Text = "Pet";
            // 
            // cmbPet
            // 
            this.cmbPet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPet.Location = new System.Drawing.Point(20, 106);
            this.cmbPet.Name = "cmbPet";
            this.cmbPet.Size = new System.Drawing.Size(240, 25);
            this.cmbPet.TabIndex = 2;
            // 
            // pnlShadowcmbPet
            // 
            this.pnlShadowcmbPet.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbPet.Location = new System.Drawing.Point(24, 110);
            this.pnlShadowcmbPet.Name = "pnlShadowcmbPet";
            this.pnlShadowcmbPet.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbPet.TabIndex = 99;
            // 
            // lblVet
            // 
            this.lblVet.AutoSize = false;
            this.lblVet.Location = new System.Drawing.Point(20, 144);
            this.lblVet.Name = "lblVet";
            this.lblVet.Size = new System.Drawing.Size(240, 20);
            this.lblVet.TabIndex = 3;
            this.lblVet.Text = "Vet";
            // 
            // cmbVet
            // 
            this.cmbVet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVet.Location = new System.Drawing.Point(20, 170);
            this.cmbVet.Name = "cmbVet";
            this.cmbVet.Size = new System.Drawing.Size(240, 25);
            this.cmbVet.TabIndex = 4;
            // 
            // pnlShadowcmbVet
            // 
            this.pnlShadowcmbVet.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbVet.Location = new System.Drawing.Point(24, 174);
            this.pnlShadowcmbVet.Name = "pnlShadowcmbVet";
            this.pnlShadowcmbVet.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbVet.TabIndex = 99;
            // 
            // lblService
            // 
            this.lblService.AutoSize = false;
            this.lblService.Location = new System.Drawing.Point(20, 208);
            this.lblService.Name = "lblService";
            this.lblService.Size = new System.Drawing.Size(240, 20);
            this.lblService.TabIndex = 5;
            this.lblService.Text = "Service";
            // 
            // cmbService
            // 
            this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbService.Location = new System.Drawing.Point(20, 234);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(240, 25);
            this.cmbService.TabIndex = 6;
            // 
            // pnlShadowcmbService
            // 
            this.pnlShadowcmbService.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbService.Location = new System.Drawing.Point(24, 238);
            this.pnlShadowcmbService.Name = "pnlShadowcmbService";
            this.pnlShadowcmbService.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbService.TabIndex = 99;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = false;
            this.lblDate.Location = new System.Drawing.Point(20, 272);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(240, 20);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(20, 298);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(240, 25);
            this.dtpDate.TabIndex = 8;
            // 
            // pnlShadowdtpDate
            // 
            this.pnlShadowdtpDate.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdtpDate.Location = new System.Drawing.Point(24, 302);
            this.pnlShadowdtpDate.Name = "pnlShadowdtpDate";
            this.pnlShadowdtpDate.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowdtpDate.TabIndex = 99;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = false;
            this.lblTime.Location = new System.Drawing.Point(20, 336);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(240, 20);
            this.lblTime.TabIndex = 9;
            this.lblTime.Text = "Time";
            // 
            // cmbTime
            // 
            this.cmbTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTime.Items.AddRange(new object[] { "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00" });
            this.cmbTime.Location = new System.Drawing.Point(20, 362);
            this.cmbTime.Name = "cmbTime";
            this.cmbTime.Size = new System.Drawing.Size(240, 25);
            this.cmbTime.TabIndex = 10;
            // 
            // pnlShadowcmbTime
            // 
            this.pnlShadowcmbTime.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowcmbTime.Location = new System.Drawing.Point(24, 366);
            this.pnlShadowcmbTime.Name = "pnlShadowcmbTime";
            this.pnlShadowcmbTime.Size = new System.Drawing.Size(240, 25);
            this.pnlShadowcmbTime.TabIndex = 99;
            // 
            // btnBook
            // 
            this.btnBook.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.btnBook.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnBook.FlatAppearance.BorderSize = 2;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnBook.Location = new System.Drawing.Point(20, 408);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(110, 36);
            this.btnBook.TabIndex = 11;
            this.btnBook.Text = "Book";
            this.btnBook.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnBook
            // 
            this.pnlShadowbtnBook.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnBook.Location = new System.Drawing.Point(24, 412);
            this.pnlShadowbtnBook.Name = "pnlShadowbtnBook";
            this.pnlShadowbtnBook.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnBook.TabIndex = 99;
            // 
            // btnCancelBooking
            // 
            this.btnCancelBooking.BackColor = System.Drawing.Color.FromArgb(246, 190, 160);
            this.btnCancelBooking.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnCancelBooking.FlatAppearance.BorderSize = 2;
            this.btnCancelBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelBooking.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.btnCancelBooking.Location = new System.Drawing.Point(150, 408);
            this.btnCancelBooking.Name = "btnCancelBooking";
            this.btnCancelBooking.Size = new System.Drawing.Size(110, 36);
            this.btnCancelBooking.TabIndex = 12;
            this.btnCancelBooking.Text = "Cancel";
            this.btnCancelBooking.UseVisualStyleBackColor = false;
            // 
            // pnlShadowbtnCancelBooking
            // 
            this.pnlShadowbtnCancelBooking.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowbtnCancelBooking.Location = new System.Drawing.Point(154, 412);
            this.pnlShadowbtnCancelBooking.Name = "pnlShadowbtnCancelBooking";
            this.pnlShadowbtnCancelBooking.Size = new System.Drawing.Size(110, 36);
            this.pnlShadowbtnCancelBooking.TabIndex = 99;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAppointments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAppointments.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 234, 219);
            this.dgvAppointments.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvAppointments.EnableHeadersVisualStyles = false;
            this.dgvAppointments.GridColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.dgvAppointments.Location = new System.Drawing.Point(290, 80);
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(690, 500);
            this.dgvAppointments.TabIndex = 13;
            // 
            // pnlShadowdgvAppointments
            // 
            this.pnlShadowdgvAppointments.BackColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.pnlShadowdgvAppointments.Location = new System.Drawing.Point(294, 84);
            this.pnlShadowdgvAppointments.Name = "pnlShadowdgvAppointments";
            this.pnlShadowdgvAppointments.Size = new System.Drawing.Size(690, 500);
            this.pnlShadowdgvAppointments.TabIndex = 99;
            // 
            // ScheduleAppointmentForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(189, 223, 219);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblPet);
            this.Controls.Add(this.cmbPet);
            this.Controls.Add(this.pnlShadowcmbPet);
            this.Controls.Add(this.lblVet);
            this.Controls.Add(this.cmbVet);
            this.Controls.Add(this.pnlShadowcmbVet);
            this.Controls.Add(this.lblService);
            this.Controls.Add(this.cmbService);
            this.Controls.Add(this.pnlShadowcmbService);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.pnlShadowdtpDate);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.cmbTime);
            this.Controls.Add(this.pnlShadowcmbTime);
            this.Controls.Add(this.btnBook);
            this.Controls.Add(this.pnlShadowbtnBook);
            this.Controls.Add(this.btnCancelBooking);
            this.Controls.Add(this.pnlShadowbtnCancelBooking);
            this.Controls.Add(this.dgvAppointments);
            this.Controls.Add(this.pnlShadowdgvAppointments);
            this.Font = new System.Drawing.Font("Consolas", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 38, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ScheduleAppointmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PetCare - Schedule Appointment";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPet;
        private System.Windows.Forms.ComboBox cmbPet;
        private System.Windows.Forms.Panel pnlShadowcmbPet;
        private System.Windows.Forms.Label lblVet;
        private System.Windows.Forms.ComboBox cmbVet;
        private System.Windows.Forms.Panel pnlShadowcmbVet;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.Panel pnlShadowcmbService;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Panel pnlShadowdtpDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.ComboBox cmbTime;
        private System.Windows.Forms.Panel pnlShadowcmbTime;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Panel pnlShadowbtnBook;
        private System.Windows.Forms.Button btnCancelBooking;
        private System.Windows.Forms.Panel pnlShadowbtnCancelBooking;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Panel pnlShadowdgvAppointments;
    }
}
