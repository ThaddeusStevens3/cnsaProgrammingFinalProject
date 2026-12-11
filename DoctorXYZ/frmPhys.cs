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
            ApplicationMenu.Configure(this, mnuFile, mnuFileHome, mnuFileExit, mnuPatients, mnuPrescriptions, mnuRefills);
        }

        private void NavigateTo(Form form)
        {
            form.Show();
            Close();
        }

        private void mnuFileHome_Click(object sender, EventArgs e)
        {
            NavigateTo(new frmHome());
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

            {
                try
                {
                    string DoctorID = txtDoctorID.Text;
                    string firstName = txtFirstName.Text;
                    string lastName = txtLastName.Text;
                    string middleName = txtMiddleName.Text;
                    DateTime dob = dtpDOB.Value;
                    string cellPhone = txtCellPhone.Text;
                    string email = txtEmail.Text;
                    decimal salary = decimal.Parse(txtSalary.Text);
                    string specialty = txtSpecialty.Text;
                    string gender = cboGender.SelectedItem?.ToString();
                    string city = txtCity.Text;
                    string state = Convert.ToString(cboState.SelectedValue);
                    string street = txtStreet.Text;
                    string zip = txtZip.Text;

                    // Call the AddDoctor method from the doctorPage form
                    frmPhys doctorForm = (frmPhys)Application.OpenForms["frmPhys"];

                    doctorForm.AddDoctor(DoctorID, firstName, lastName, middleName, dob,
                        cellPhone, email, salary, specialty, gender, city, state, street, zip);

                    MessageBox.Show("Doctor added successfully.");

                  //  frmPhys.RefreshGrid2();
                  //  this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Please fill in all required fields. " + ex.Message);
                }
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            NavigateTo(new frmHome());
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
