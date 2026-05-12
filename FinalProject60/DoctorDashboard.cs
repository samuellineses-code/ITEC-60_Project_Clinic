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
    public partial class DoctorDashboard : Form
    {
        public DoctorDashboard()
        {
            InitializeComponent();
        }

        private void btnManageApp_Click(object sender, EventArgs e)
        {
            ManageAppointments manageApp = new ManageAppointments();
            manageApp.ShowDialog();
            this.Close();
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            AddRecord addRec = new AddRecord();
            addRec.ShowDialog();
            this.Close();
        }

        private void btnViewRecord_Click(object sender, EventArgs e)
        {
            ViewRecords viewRecords = new ViewRecords();
            viewRecords.ShowDialog();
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
