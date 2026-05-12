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
    public partial class DoctorLogin : Form
    {
        public DoctorLogin()
        {
            InitializeComponent();
        }

        private void pbUsers_Click(object sender, EventArgs e)
        {
            cmsUsers.Show(Cursor.Position);
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminLogin admin = new AdminLogin();
            admin.ShowDialog();
            this.Hide();
        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string query = "SELECT * FROM Doctors " +
                               "WHERE Username=@Username AND Password=@Password";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Login Successful!");

                    DoctorDashboard dashboard = new DoctorDashboard();
                    dashboard.ShowDialog();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
