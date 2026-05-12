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
    public partial class ViewRecords : Form
    {
        int recordID = 0;
        
        public ViewRecords()
        {
            InitializeComponent();
        }
        private void LoadRecords()
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string query =
                    "SELECT * FROM MedicalRecords";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvRecords.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        
        private void btnBack_Click(object sender, EventArgs e)
        {
            DoctorDashboard docDash = new DoctorDashboard();
            docDash.ShowDialog();
            this.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count > 0)
            {
                int recID =
                    Convert.ToInt32(
                    dgvRecords.SelectedRows[0]
                    .Cells["RecordID"].Value);

                string diagnosis =
                    dgvRecords.SelectedRows[0]
                    .Cells["Diagnosis"].Value.ToString();

                string prescription =
                    dgvRecords.SelectedRows[0]
                    .Cells["Prescription"].Value.ToString();

                string notes =
                    dgvRecords.SelectedRows[0]
                    .Cells["Notes"].Value.ToString();

                AddRecord ar =
                    new AddRecord(recID,
                                  diagnosis,
                                  prescription,
                                  notes,
                                  true);

                ar.ShowDialog();

                LoadRecords();
            }
        }

        private void ViewRecords_Load(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string conString =
        ConfigurationManager.ConnectionStrings["SmartClinicDB"]
        .ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string query =
                    "SELECT * FROM MedicalRecords " +
                    "WHERE AppointmentID=@AppointmentID";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@AppointmentID",
                    txtSearch.Text);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvRecords.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvRecords.Rows[e.RowIndex];

                recordID =
                    Convert.ToInt32(row.Cells["RecordID"].Value);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                int recID =
                    Convert.ToInt32(
                    dgvRecords.SelectedRows[0]
                    .Cells["RecordID"].Value);

                string query =
                    "DELETE FROM MedicalRecords " +
                    "WHERE RecordID=@RecordID";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@RecordID",
                    recID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Record Deleted!");

                LoadRecords();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
