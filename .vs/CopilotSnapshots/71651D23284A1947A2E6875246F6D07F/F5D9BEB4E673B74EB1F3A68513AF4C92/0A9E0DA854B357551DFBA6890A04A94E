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

namespace DoctorXYZ
{
    public partial class addp : Form
    {
        public addp()
        {
            InitializeComponent();
        }

        private void mnuFileHome_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mnuPatients_Click(object sender, EventArgs e)
        {
            new frmPatients().Show();
            Close();
        }

        private void mnuPrescriptions_Click(object sender, EventArgs e)
        {
            new frmPrescriptions().Show();
            Close();
        }

        private void mnuRefills_Click(object sender, EventArgs e)
        {
            new Form2().Show();
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        public int AddPrescription(
        string prescriptionID,
        string patientID,
        string prescriptionName,
        string consumptionMethod,
        string refillNumber,
        DateTime prescriptionDate,
        string cost,
        string capsuleCount,
        string mgPerCapsule)
        {
            using (SqlConnection conn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("ADD_PRESCRIPTION", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PRESCRIPTION_ID", prescriptionID);
                    cmd.Parameters.AddWithValue("@PATIENT_ID", patientID);
                    cmd.Parameters.AddWithValue("@PRESCRIPTION_NAME", prescriptionName);
                    cmd.Parameters.AddWithValue("@CONSUMPTION_METHOD", consumptionMethod);

                    cmd.Parameters.AddWithValue("@REFILL_NUMBER",
                        string.IsNullOrWhiteSpace(refillNumber) ? (object)DBNull.Value : refillNumber);

                    cmd.Parameters.AddWithValue("@PRESCRIPTION_DATE", prescriptionDate);

                    cmd.Parameters.AddWithValue("@COST",
                        string.IsNullOrWhiteSpace(cost) ? (object)DBNull.Value : cost);

                    cmd.Parameters.AddWithValue("@CAPSULE_COUNT",
                        string.IsNullOrWhiteSpace(capsuleCount) ? (object)DBNull.Value : capsuleCount);

                    cmd.Parameters.AddWithValue("@mg_PER_CAPSULE",
                        string.IsNullOrWhiteSpace(mgPerCapsule) ? (object)DBNull.Value : mgPerCapsule);

                    SqlParameter returnValue = new SqlParameter();
                    returnValue.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(returnValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(returnValue.Value);
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrescriptionID.Text) ||
                string.IsNullOrWhiteSpace(txtPatientID.Text) ||
                string.IsNullOrWhiteSpace(txtPrescriptionName.Text) ||
                string.IsNullOrWhiteSpace(cmbConsumptionMethod.Text))
            {
                MessageBox.Show("Enter a prescription ID, patient ID, prescription name, and intake method.",
                    "Required information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string prescriptionID = txtPrescriptionID.Text;
            string patientID = txtPatientID.Text;
            string prescriptionName = txtPrescriptionName.Text;
            string consumptionMethod = cmbConsumptionMethod.Text;
            string refillNumber = txtRefillNumber.Text;
            DateTime prescriptionDate = dtpPrescriptionDate.Value;
            string cost = txtCost.Text;
            string capsuleCount = txtCapsuleCount.Text;
            string mgPerCapsule = txtMgPerCapsule.Text;

            try
            {
                AddPrescription(
                    prescriptionID,
                    patientID,
                    prescriptionName,
                    consumptionMethod,
                    refillNumber,
                    prescriptionDate,
                    cost,
                    capsuleCount,
                    mgPerCapsule);

                frmPrescriptions prescriptionForm = new frmPrescriptions();
                prescriptionForm.RefreshGrid1();
                prescriptionForm.Show();
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                MessageBox.Show("The prescription could not be added: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Prescription added successfully.", "Prescription added",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void mnuNavigation_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item == null) return;

            switch (item.Name)
            {
                case "viewPatientsToolStripMenuItem": new frmPatients().Show(); break;
                case "addPatientToolStripMenuItem": new frmAddPatient().Show(); break;
                case "editPatientToolStripMenuItem": new EditPatient().Show(); break;
                case "viewPrescriptionsToolStripMenuItem": new frmPrescriptions().Show(); break;
                case "addPrescriptionToolStripMenuItem": new addp().Show(); break;
                case "viewRefillsToolStripMenuItem": new Form2().Show(); break;
                case "addRefillToolStripMenuItem": new AddRefill().Show(); break;
                case "viewDoctorsToolStripMenuItem": new frmDoctor().Show(); break;
                case "addPhysicianToolStripMenuItem": new frmPhys().Show(); break;
                case "editDoctorToolStripMenuItem": new EditDoctor().Show(); break;
                default: return;
            }

            Hide();
        }

        private void ReturnHome()
        {
            new frmHome().Show();
            Hide();
        }
    }
}
