using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Get the values from the textboxes
            try
            {
                string PatientID = txtPatientID.Text;
                string firstName = txtFirstName.Text;
                string lastName = txtLastName.Text;
                string middleName = txtMiddleName.Text;
                DateTime dob = dtpDOB.Value;
                string cellPhone = txtCellPhone.Text;
                string email = txtEmail.Text;
                string gender = cmbGender.SelectedItem?.ToString();
                decimal balance = decimal.Parse(txtAccountBalance.Text);
                string insurance = txtInsurance.Text;
                string city = txtCity.Text;
                string state = txtState.Text;
                string street = txtStreet.Text;
                string zip = txtZip.Text;

                // Call the AddPatient method from the patientPage form
                frmPatients patientForm = (frmPatients)Application.OpenForms["frmPatients"];
                patientForm.AddPatient(PatientID, firstName, lastName, middleName, dob, cellPhone, email, gender, balance, insurance, city, state, street, zip);

                MessageBox.Show("Patient added successfully.");

                patientForm.RefreshGrid();
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Please fill in all required fields.");
            }
             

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
    }
}
