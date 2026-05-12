using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject60
{
    public partial class PatientHome : Form
    {
        bool isMenuOpen = false;
        public PatientHome()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            pnlMenu.Width = 0;
            LoadDoctors();
        }
        private void LoadDoctors()
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string query = "SELECT TOP 2 * FROM Doctors";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);
                
                if (dt.Rows.Count > 0)
                {
                    lblDoctor1.Text =
                        dt.Rows[0]["FullName"].ToString();

                    lblSpecialization1.Text =
                        dt.Rows[0]["Specialization"].ToString();

                    string schedule1 =
                        dt.Rows[0]["Schedule"].ToString();

                    string[] split1 = schedule1.Split('|');

                    if (split1.Length == 2)
                    {
                        lblDays1.Text = "Available Days: " + split1[0].Trim();
                        lblTime1.Text = "Available Time: " + split1[1].Trim();
                    }
                }

                if (dt.Rows.Count > 1)
                {
                    lblDoctor2.Text =
                        dt.Rows[1]["FullName"].ToString();

                    lblSpecialization2.Text =
                        dt.Rows[1]["Specialization"].ToString();

                    string schedule2 =
                        dt.Rows[1]["Schedule"].ToString();

                    string[] split2 = schedule2.Split('|');

                    if (split2.Length == 2)
                    {
                        lblDays2.Text = "Available Days: " + split2[0].Trim();
                        lblTime2.Text = "Available Time: " + split2[1].Trim();
                    }
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

        private void btnHome_Click(object sender, EventArgs e)
        {
            PatientHome home = new PatientHome();
            home.ShowDialog();
            this.Close();
        }

        private void pnlGeneral_Paint(object sender, PaintEventArgs e)
        {
            pnlMenu.BringToFront();
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            PatientAppointment appointment = new PatientAppointment();
            appointment.ShowDialog();
            this.Close();
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            PatientRecords record = new PatientRecords();
            record.ShowDialog();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            PatientLogin patientLogin = new PatientLogin();
            patientLogin.Show();
            this.Close();
        }
    }
}
