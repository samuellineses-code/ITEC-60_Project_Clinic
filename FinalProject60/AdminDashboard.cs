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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void btnViewApp_Click(object sender, EventArgs e)
        {
            ViewAppointments viewApp = new ViewAppointments();
            viewApp.ShowDialog();
            this.Close();
        }

        private void btnManagePatient_Click(object sender, EventArgs e)
        {
            ManagePatients managePatients = new ManagePatients();
            managePatients.ShowDialog();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            PatientLogin patientLogin = new PatientLogin();
            patientLogin.Show();
            this.Close();
        }

        private void btnManageDoc_Click(object sender, EventArgs e)
        {
            ManageDoctors manageDoc = new ManageDoctors();
            manageDoc.ShowDialog();
            this.Close();
        }
    }
}
