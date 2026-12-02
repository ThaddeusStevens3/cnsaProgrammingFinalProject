using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class frmPatients : Form
    {
        public frmPatients()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void frmPatients_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'finalDatabaseV1DataSet.PATIENT' table. You can move, or remove it, as needed.
            this.pATIENTTableAdapter1.Fill(this.finalDatabaseV1DataSet.PATIENT);
           

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AddPatient(
    string patientID,
    string firstName,
    string lastName,
    string middleName,
    DateTime dob,
    string cellPhone,
    string email,
    string gender,
    decimal balance,
    string insurance,
    string city,
    string state,
    string street,
    string zip)
        {
            string connString = ConfigurationManager
                .ConnectionStrings["FinalDatabaseV1"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("ADD_PATIENT", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@PATIENT_ID", SqlDbType.VarChar, 7).Value = patientID;
                    cmd.Parameters.Add("@PATIENT_FIRST_NAME", SqlDbType.VarChar, 25).Value = firstName;
                    cmd.Parameters.Add("@PATIENT_LAST_NAME", SqlDbType.VarChar, 25).Value = lastName;

                    cmd.Parameters.Add("@PATIENT_MIDDLE_NAME", SqlDbType.VarChar, 25).Value =
                        string.IsNullOrWhiteSpace(middleName) ? (object)DBNull.Value : middleName;

                    cmd.Parameters.Add("@DOB", SqlDbType.Date).Value = dob;

                    cmd.Parameters.Add("@PATIENT_CELL_PHONE", SqlDbType.VarChar, 20).Value =
                        string.IsNullOrWhiteSpace(cellPhone) ? (object)DBNull.Value : cellPhone;

                    cmd.Parameters.Add("@PATIENT_EMAIL1", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email;

                    cmd.Parameters.Add("@PATIENT_GENDER", SqlDbType.VarChar, 6).Value = gender;

                    cmd.Parameters.Add("@PATIENT_ACCOUNT_BALANCE", SqlDbType.Decimal).Value = balance;
                    cmd.Parameters["@PATIENT_ACCOUNT_BALANCE"].Precision = 7;
                    cmd.Parameters["@PATIENT_ACCOUNT_BALANCE"].Scale = 2;

                    cmd.Parameters.Add("@INSURANCE_PROVIDER", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(insurance) ? (object)DBNull.Value : insurance;

                    cmd.Parameters.Add("@PATIENT_CITY", SqlDbType.VarChar, 30).Value =
                        string.IsNullOrWhiteSpace(city) ? (object)DBNull.Value : city;

                    cmd.Parameters.Add("@PATIENT_STATE", SqlDbType.Char, 2).Value =
                        string.IsNullOrWhiteSpace(state) ? (object)DBNull.Value : state;

                    cmd.Parameters.Add("@PATIENT_STREET", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(street) ? (object)DBNull.Value : street;

                    cmd.Parameters.Add("@PATIENT_ZIP", SqlDbType.VarChar, 7).Value =
                        string.IsNullOrWhiteSpace(zip) ? (object)DBNull.Value : zip;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        private void btnAddPatient_Click(object sender, EventArgs e)
        {

        }

        private void btnHomePatient_Click(object sender, EventArgs e)
        {
            
           frmHome home = new frmHome();
            home.Show();
            this.Hide();
       
        }
    }
}
