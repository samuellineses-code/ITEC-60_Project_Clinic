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
    public partial class AddRecord : Form
    {
        private int appointmentID;
        private int recordID = 0;
        private bool isEdit = false;
        public AddRecord(int appID,
                         string patientName,
                         string age,
                         string gender)
        {
            InitializeComponent();

            appointmentID = appID;

            txtPatientID.Text = appID.ToString();
            txtName.Text = patientName;
            txtAge.Text = age;
            txtGender.Text = gender;
        }
        
        public AddRecord(int recID,
                     string diagnosis,
                     string prescription,
                     string notes,
                     bool editMode)
        {
            InitializeComponent();

            isEdit = true;

            recordID = recID;

            txtDiagnosis.Text = diagnosis;
            txtPrescription.Text = prescription;
            txtNote.Text = notes;
        }

        public AddRecord()
        {
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DoctorDashboard docDash = new DoctorDashboard();
            docDash.ShowDialog();
            this.Close();
        }

        private void AddRecord_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                if (isEdit == false)
                {
                    string query =
                        "INSERT INTO MedicalRecords " +
                        "(AppointmentID, Diagnosis, Prescription, Notes) " +
                        "VALUES (@AppointmentID, @Diagnosis, @Prescription, @Notes)";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@AppointmentID",
                        appointmentID);

                    cmd.Parameters.AddWithValue(
                        "@Diagnosis",
                        txtDiagnosis.Text);

                    cmd.Parameters.AddWithValue(
                        "@Prescription",
                        txtPrescription.Text);

                    cmd.Parameters.AddWithValue(
                        "@Notes",
                        txtNote.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Medical Record Saved!");
                }

                else
                {
                    string query =
                        "UPDATE MedicalRecords SET " +
                        "Diagnosis=@Diagnosis, " +
                        "Prescription=@Prescription, " +
                        "Notes=@Notes " +
                        "WHERE RecordID=@RecordID";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@Diagnosis",
                        txtDiagnosis.Text);

                    cmd.Parameters.AddWithValue(
                        "@Prescription",
                        txtPrescription.Text);

                    cmd.Parameters.AddWithValue(
                        "@Notes",
                        txtNote.Text);

                    cmd.Parameters.AddWithValue(
                        "@RecordID",
                        recordID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Medical Record Updated!");
                }

                con.Close();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
