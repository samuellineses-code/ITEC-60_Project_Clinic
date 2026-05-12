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
    public partial class ManageAppointments : Form
    {
        public ManageAppointments()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DoctorDashboard docDash = new DoctorDashboard();
            docDash.ShowDialog();
            this.Close();
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count > 0)
            {
                int appID = Convert.ToInt32(
                    dgvAppointments.SelectedRows[0].Cells["AppointmentID"].Value);

                string fullname =
                    dgvAppointments.SelectedRows[0].Cells["FullName"].Value.ToString();

                string age =
                    dgvAppointments.SelectedRows[0].Cells["Age"].Value.ToString();

                string gender =
                    dgvAppointments.SelectedRows[0].Cells["Gender"].Value.ToString();

                AddRecord ar = new AddRecord(appID, fullname, age, gender);

                ar.ShowDialog();
            }
        }
    }
}
