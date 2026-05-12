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
    public partial class PatientLogin : Form
    {
        public PatientLogin()
        {
            InitializeComponent();
        }

        private void doctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoctorLogin doc = new DoctorLogin();
            doc.ShowDialog();
            this.Close();
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminLogin admin = new AdminLogin();
            admin.ShowDialog();
            this.Close();
        }

        private void pbUsers_Click(object sender, EventArgs e)
        {
            cmsUsers.Show(Cursor.Position);
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            PatientHome home = new PatientHome();
            home.ShowDialog();
            this.Hide();
        }
    }
}
