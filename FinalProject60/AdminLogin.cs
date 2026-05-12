using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject60
{
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void pbUsers_Click(object sender, EventArgs e)
        {
            cmsUsers.Show(Cursor.Position);
        }

        private void doctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoctorLogin doc = new DoctorLogin();
            doc.ShowDialog();
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "admin" && txtPassword.Text == "1234")
            {
                MessageBox.Show("Login Successful!");

                AdminDashboard admin = new AdminDashboard();

                admin.ShowDialog();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }
    }
}
