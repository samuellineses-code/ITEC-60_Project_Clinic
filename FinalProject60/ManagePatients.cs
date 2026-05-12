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
    public partial class ManagePatients : Form
    {
        public ManagePatients()
        {
            InitializeComponent();
            LoadPatients();
        }
        private void LoadPatients()
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string query =
                    "SELECT * FROM Appointments";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvPatients.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDash = new AdminDashboard();
            adminDash.ShowDialog();
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string query =
                    "SELECT * FROM Appointments " +
                    "WHERE AppointmentID=@AppointmentID";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@AppointmentID",
                    txtSearch.Text);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvPatients.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No patient found.");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPatients();

            txtSearch.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                int appointmentID =
                    Convert.ToInt32(
                    dgvPatients.SelectedRows[0]
                    .Cells["AppointmentID"].Value);

                string query =
                    "DELETE FROM Appointments " +
                    "WHERE AppointmentID=@AppointmentID";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@AppointmentID",
                    appointmentID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Appointment Deleted!");

                LoadPatients();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
