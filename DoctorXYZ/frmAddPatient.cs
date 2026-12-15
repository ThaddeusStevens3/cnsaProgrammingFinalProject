using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class frmAddPatient : Form
    {
        public frmAddPatient()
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string patientId = txtPatientID.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string gender = cmbGender.SelectedItem == null ? string.Empty : cmbGender.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(patientId) || string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Enter a patient ID, first name, last name, and gender. Middle name is optional.",
                    "Required information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal balance;
            if (!decimal.TryParse(txtAccountBalance.Text, out balance))
            {
                MessageBox.Show("Enter a valid account balance.", "Invalid account balance",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountBalance.Focus();
                return;
            }

            frmPatients patientForm = new frmPatients();

            try
            {
                patientForm.AddPatient(
                    patientId,
                    firstName,
                    lastName,
                    txtMiddleName.Text.Trim(),
                    dtpDOB.Value,
                    txtCellPhone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    gender,
                    balance,
                    txtInsurance.Text.Trim(),
                    txtCity.Text.Trim(),
                    Convert.ToString(txtState.SelectedValue),
                    txtStreet.Text.Trim(),
                    txtZip.Text.Trim());

                patientForm.RefreshGrid();
                patientForm.Show();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not add the patient or refresh the list: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Patient added successfully.", "Patient added",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
