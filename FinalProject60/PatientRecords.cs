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
    public partial class PatientRecords : Form
    {
        bool isMenuOpen = false;
        public PatientRecords()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            pnlMenu.Width = 0;
            pbMenu.BringToFront();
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
                pnlMenu.BringToFront();
                isMenuOpen = true;
            }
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            PatientHome home = new PatientHome();
            home.ShowDialog();
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            String conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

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
                    txtPatientID.Text);

                DataTable dt = new DataTable();

                dgvRecord.Columns["RecordID"].Visible = false;

                da.Fill(dt);

                dgvRecord.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No medical record found.");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            PatientLogin patientLogin = new PatientLogin();
            patientLogin.Show();
            this.Close();
        }
    }
}
