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
            ApplicationMenu.Configure(this, mnuFile, mnuFileHome, mnuFileExit, mnuPatients, mnuPrescriptions, mnuRefills);
        }

        private void NavigateTo(Form form)
        {
            form.Show();
            Close();
        }

        private void mnuFileHome_Click(object sender, EventArgs e)
        {
            ApplicationMenu.ReturnHome(this);
        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mnuPatients_Click(object sender, EventArgs e)
        {
            NavigateTo(new frmPatients());
        }

        private void mnuPrescriptions_Click(object sender, EventArgs e)
        {
            NavigateTo(new frmPrescriptions());
        }

        private void mnuRefills_Click(object sender, EventArgs e)
        {
            NavigateTo(new Form2());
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
                string state = Convert.ToString(txtState.SelectedValue);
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

    internal static class UsStates
    {
        public static readonly KeyValuePair<string, string>[] Options =
        {
            new KeyValuePair<string, string>("Alabama", "AL"),
            new KeyValuePair<string, string>("Alaska", "AK"),
            new KeyValuePair<string, string>("Arizona", "AZ"),
            new KeyValuePair<string, string>("Arkansas", "AR"),
            new KeyValuePair<string, string>("California", "CA"),
            new KeyValuePair<string, string>("Colorado", "CO"),
            new KeyValuePair<string, string>("Connecticut", "CT"),
            new KeyValuePair<string, string>("Delaware", "DE"),
            new KeyValuePair<string, string>("Florida", "FL"),
            new KeyValuePair<string, string>("Georgia", "GA"),
            new KeyValuePair<string, string>("Hawaii", "HI"),
            new KeyValuePair<string, string>("Idaho", "ID"),
            new KeyValuePair<string, string>("Illinois", "IL"),
            new KeyValuePair<string, string>("Indiana", "IN"),
            new KeyValuePair<string, string>("Iowa", "IA"),
            new KeyValuePair<string, string>("Kansas", "KS"),
            new KeyValuePair<string, string>("Kentucky", "KY"),
            new KeyValuePair<string, string>("Louisiana", "LA"),
            new KeyValuePair<string, string>("Maine", "ME"),
            new KeyValuePair<string, string>("Maryland", "MD"),
            new KeyValuePair<string, string>("Massachusetts", "MA"),
            new KeyValuePair<string, string>("Michigan", "MI"),
            new KeyValuePair<string, string>("Minnesota", "MN"),
            new KeyValuePair<string, string>("Mississippi", "MS"),
            new KeyValuePair<string, string>("Missouri", "MO"),
            new KeyValuePair<string, string>("Montana", "MT"),
            new KeyValuePair<string, string>("Nebraska", "NE"),
            new KeyValuePair<string, string>("Nevada", "NV"),
            new KeyValuePair<string, string>("New Hampshire", "NH"),
            new KeyValuePair<string, string>("New Jersey", "NJ"),
            new KeyValuePair<string, string>("New Mexico", "NM"),
            new KeyValuePair<string, string>("New York", "NY"),
            new KeyValuePair<string, string>("North Carolina", "NC"),
            new KeyValuePair<string, string>("North Dakota", "ND"),
            new KeyValuePair<string, string>("Ohio", "OH"),
            new KeyValuePair<string, string>("Oklahoma", "OK"),
            new KeyValuePair<string, string>("Oregon", "OR"),
            new KeyValuePair<string, string>("Pennsylvania", "PA"),
            new KeyValuePair<string, string>("Rhode Island", "RI"),
            new KeyValuePair<string, string>("South Carolina", "SC"),
            new KeyValuePair<string, string>("South Dakota", "SD"),
            new KeyValuePair<string, string>("Tennessee", "TN"),
            new KeyValuePair<string, string>("Texas", "TX"),
            new KeyValuePair<string, string>("Utah", "UT"),
            new KeyValuePair<string, string>("Vermont", "VT"),
            new KeyValuePair<string, string>("Virginia", "VA"),
            new KeyValuePair<string, string>("Washington", "WA"),
            new KeyValuePair<string, string>("West Virginia", "WV"),
            new KeyValuePair<string, string>("Wisconsin", "WI"),
            new KeyValuePair<string, string>("Wyoming", "WY")
        };
    }
}
