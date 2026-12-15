using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class frmPhys : Form
    {
        public frmPhys()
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

      //  public void RefreshGrid()
      //  {
       //     this.TableAdapter1.Fill(this.finalDatabaseV1DataSet.PATIENT);
      //      dataGridView1.Refresh();
     //   }


        public void AddDoctor(
            string DoctorID,
            string firstName,
            string lastName,
            string middleName,
            DateTime dob,
            string cellPhone,
            string email,
            decimal salary,
            string specialty,
            string gender,
            string city,
            string state,
            string street,
            string zip)
        {

            //connects to DB
            string connString = ConfigurationManager
                .ConnectionStrings["FinalDatabaseV1"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("dbo.ADD_DOCTOR", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@DOCTOR_ID", SqlDbType.VarChar, 7).Value = DoctorID;

                    cmd.Parameters.Add("@DOCTOR_FIRST_NAME", SqlDbType.VarChar, 25).Value = firstName;
                    cmd.Parameters.Add("@DOCTOR_LAST_NAME", SqlDbType.VarChar, 25).Value = lastName;

                    cmd.Parameters.Add("@DOCTOR_MIDDLE_NAME", SqlDbType.VarChar, 25).Value =
                        string.IsNullOrWhiteSpace(middleName) ? (object)DBNull.Value : middleName;

                    cmd.Parameters.Add("@DOB", SqlDbType.Date).Value = dob;

                    cmd.Parameters.Add("@DOCTOR_CELL_PHONE", SqlDbType.VarChar, 20).Value =
                        string.IsNullOrWhiteSpace(cellPhone) ? (object)DBNull.Value : cellPhone;

                    cmd.Parameters.Add("@DOCTOR_EMAIL1", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email;

                    cmd.Parameters.Add("@DOCTOR_SALARY", SqlDbType.Decimal).Value = salary;
                    cmd.Parameters["@DOCTOR_SALARY"].Precision = 7;
                    cmd.Parameters["@DOCTOR_SALARY"].Scale = 2;

                    cmd.Parameters.Add("@DOCTOR_SPECIALTY_1", SqlDbType.VarChar, 30).Value =
                        string.IsNullOrWhiteSpace(specialty) ? (object)DBNull.Value : specialty;

                    cmd.Parameters.Add("@DOCTOR_GENDER", SqlDbType.VarChar, 6).Value = gender;

                    cmd.Parameters.Add("@DOCTOR_CITY", SqlDbType.VarChar, 30).Value =
                        string.IsNullOrWhiteSpace(city) ? (object)DBNull.Value : city;

                    cmd.Parameters.Add("@DOCTOR_STATE", SqlDbType.Char, 2).Value =
                        string.IsNullOrWhiteSpace(state) ? (object)DBNull.Value : state;

                    cmd.Parameters.Add("@DOCTOR_STREET", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(street) ? (object)DBNull.Value : street;

                    cmd.Parameters.Add("@DOCTOR_ZIP", SqlDbType.VarChar, 7).Value =
                        string.IsNullOrWhiteSpace(zip) ? (object)DBNull.Value : zip;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            string doctorId = txtDoctorID.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string gender = cboGender.SelectedItem == null ? string.Empty : cboGender.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(doctorId) || string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Enter a doctor ID, first name, last name, and gender. Middle name is optional.",
                    "Required information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary < 0 || salary > 99999.99m)
            {
                MessageBox.Show("Enter a valid salary between 0 and 99999.99.", "Invalid salary",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalary.Focus();
                return;
            }

            try
            {
                AddDoctor(
                    doctorId,
                    firstName,
                    lastName,
                    txtMiddleName.Text.Trim(),
                    dtpDOB.Value,
                    txtCellPhone.Text.Trim(),
                    txtEmail.Text.Trim(),
                    salary,
                    txtSpecialty.Text.Trim(),
                    gender,
                    txtCity.Text.Trim(),
                    Convert.ToString(cboState.SelectedValue),
                    txtStreet.Text.Trim(),
                    txtZip.Text.Trim());

                MessageBox.Show("Doctor added successfully.", "Doctor added",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                MessageBox.Show("The doctor could not be added: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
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
