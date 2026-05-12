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
    public partial class ViewAppointments : Form
    {
        public ViewAppointments()
        {
            InitializeComponent();
            LoadAppointments();
        }
        private void LoadAppointments()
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

                dgvAppointments.DataSource = dt;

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

                dgvAppointments.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No appointment found.");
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
            LoadAppointments();

            txtSearch.Clear();
        }

    }
}
