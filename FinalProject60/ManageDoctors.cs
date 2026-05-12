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
    public partial class ManageDoctors : Form
    {
        int doctorID = 0;
        public ManageDoctors()
        {
            InitializeComponent();
        }

        private void ManageDoctors_Load(object sender, EventArgs e)
        {
            LoadDoctors();
        }
        private string GetWorkingDays()
        {
            string days = "";

            foreach (var item in clbDays.CheckedItems)
            {
                days += item.ToString() + ", ";
            }

            return days.TrimEnd(',', ' ');
        }

        private void LoadDoctors()
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string query = "SELECT * FROM Doctors";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvDoctors.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string workingDays = GetWorkingDays();

                string query = "INSERT INTO Doctors " +
                               "(FullName, Specialization, ContactNumber, Schedule, Username, Password) " +
                               "VALUES (@Name, @Specialization, @Contact, @Schedule, @Username, @Password)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Specialization", cboSpecialization.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);

                cmd.Parameters.AddWithValue("@Schedule",
                    workingDays + " | " + cboSched.Text);

                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Password", txtPass.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Doctor Added Successfully!");

                LoadDoctors();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string workingDays = GetWorkingDays();

                string query = "UPDATE Doctors SET " +
                               "FullName=@Name, " +
                               "Specialization=@Specialization, " +
                               "ContactNumber=@Contact, " +
                               "Schedule=@Schedule, " +
                               "Username=@Username, " +
                               "Password=@Password " +
                               "WHERE DoctorID=@DoctorID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Specialization", cboSpecialization.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);

                cmd.Parameters.AddWithValue("@Schedule",
                    workingDays + " | " + cboSched.Text);

                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Password", txtPass.Text);

                cmd.Parameters.AddWithValue("@DoctorID", doctorID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Doctor Updated Successfully!");

                LoadDoctors();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        private void dgvDoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDoctors.Rows[e.RowIndex];

                doctorID = Convert.ToInt32(row.Cells["DoctorID"].Value);

                txtName.Text = row.Cells["FullName"].Value.ToString();
                cboSpecialization.Text = row.Cells["Specialization"].Value.ToString();
                txtContact.Text = row.Cells["ContactNumber"].Value.ToString();

                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPass.Text = row.Cells["Password"].Value.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string conString = ConfigurationManager.ConnectionStrings["SmartClinicDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();

                string query = "DELETE FROM Doctors WHERE DoctorID=@DoctorID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@DoctorID", doctorID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Doctor Deleted Successfully!");

                LoadDoctors();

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
            cboSpecialization.SelectedIndex = -1;
            txtContact.Clear();

            txtUsername.Clear();
            txtPass.Clear();

            cboSched.SelectedIndex = -1;

            for (int i = 0; i < clbDays.Items.Count; i++)
            {
                clbDays.SetItemChecked(i, false);
            }

            doctorID = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDash = new AdminDashboard();
            adminDash.ShowDialog();
            this.Close();
        }
    }
}
