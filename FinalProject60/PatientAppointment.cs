using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace FinalProject60
{
    public partial class PatientAppointment : Form
    {
        bool isMenuOpen = false;
        public PatientAppointment()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            pnlMenu.Width = 0;
        }

        private void pbMenu_Click(object sender, EventArgs e)
        {
            if (isMenuOpen)
            {
                pnlMenu.Width = 0;
                isMenuOpen = false;
            }
            else
            {
                pnlMenu.Width = 130;
                pbMenu.BringToFront();
                isMenuOpen = true;
            }
        }

        private void pnlPinfo_Paint(object sender, PaintEventArgs e)
        {
            pnlMenu.BringToFront();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            PatientHome home = new PatientHome();
            home.ShowDialog();
            this.Close();
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            PatientRecords record = new PatientRecords();
            record.ShowDialog();
            this.Close();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string checkQuery = "SELECT COUNT(*) FROM Appointments " +
                                    "WHERE Doctor = @Doctor AND AppointmentDate = @Date";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);

                checkCmd.Parameters.AddWithValue("@Doctor", cboDoctor.Text);
                checkCmd.Parameters.AddWithValue("@Date", dtpSchedule.Value.Date);

                int totalPatients = (int)checkCmd.ExecuteScalar();

                if (totalPatients >= 5)
                {
                    MessageBox.Show("Maximum patients reached for this doctor today.");
                    con.Close();
                    return;
                }
                string query = "INSERT INTO Appointments " +
               "(FullName, Age, Gender, ContactNumber, Address, Doctor, AppointmentDate, AppointmentTime, Reason) " +
               "VALUES (@FullName, @Age, @Gender, @Contact, @Address, @Doctor, @Date, @Time, @Reason)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", txtName.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@Gender", cboGender.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Doctor", cboDoctor.Text);
                cmd.Parameters.AddWithValue("@Date", dtpSchedule.Value.Date);
                cmd.Parameters.AddWithValue("@Time", cboTime.Text);
                cmd.Parameters.AddWithValue("@Reason", txtReason.Text);

                cmd.ExecuteNonQuery();

                SqlCommand getID = new SqlCommand("SELECT @@IDENTITY", con);

                int appointmentID = Convert.ToInt32(getID.ExecuteScalar());

                MessageBox.Show("Appointment Saved Successfully!\nYour Appointment ID is: " + appointmentID);

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtAge.Clear();
            cboGender.SelectedIndex = -1;
            txtContact.Clear();
            txtAddress.Clear();
            cboDoctor.SelectedIndex = -1;
            cboTime.SelectedIndex = -1;
            txtReason.Clear();

            dtpSchedule.Value = DateTime.Now;

            txtName.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            PatientHome home = new PatientHome();
            home.ShowDialog();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            PatientLogin patientLogin = new PatientLogin();
            patientLogin.Show();
            this.Close();
        }

        private void dtpSchedule_ValueChanged(object sender, EventArgs e)
        {
            DayOfWeek selectedDay = dtpSchedule.Value.DayOfWeek;
            string doctor = cboDoctor.Text.Trim();

            if (doctor == "General Physician - Dr. Mike D. Santos")
            {
                if (selectedDay != DayOfWeek.Monday &&
                    selectedDay != DayOfWeek.Wednesday &&
                    selectedDay != DayOfWeek.Friday)
                {
                    MessageBox.Show("Doctor Santos is only available on Monday, Wednesday, and Friday.");
                    dtpSchedule.Value = DateTime.Now;
                }
            }

            else if (doctor == "Pediatrician - Dr. Kim L. Reyes")
            {
                if (selectedDay != DayOfWeek.Tuesday &&
                    selectedDay != DayOfWeek.Thursday &&
                    selectedDay != DayOfWeek.Saturday)
                {
                    MessageBox.Show("Doctor Reyes is only available on Tuesday, Thursday, and Saturday.");
                    dtpSchedule.Value = DateTime.Now;
                }
            }
        }

        private void cboTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cboDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboTime.Items.Clear();

            if (cboDoctor.Text == "General Physician - Dr. Mike D. Santos")
            {
                cboTime.Items.Add("9:00 AM");
                cboTime.Items.Add("10:00 AM");
                cboTime.Items.Add("11:00 AM");
                cboTime.Items.Add("12:00 PM");
            }

            else if (cboDoctor.Text == "Pediatrician - Dr. Kim L. Reyes")
            {
                cboTime.Items.Add("10:00 AM");
                cboTime.Items.Add("11:00 AM");
                cboTime.Items.Add("12:00 PM");
                cboTime.Items.Add("1:00 PM");
                cboTime.Items.Add("2:00 PM");
            }
        }
    }
}
