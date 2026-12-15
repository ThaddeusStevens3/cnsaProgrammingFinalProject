using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.AxHost;



namespace DoctorXYZ
{
    public partial class EditPatient : Form
    {
        public EditPatient()
        {
            InitializeComponent();
            ApplicationMenu.Configure(this, mnuFile, mnuFileHome, mnuFileExit, mnuPatients, mnuPrescriptions, mnuRefills);

            SetPlaceholder(txtPatientID, "Enter Patient ID");
            SetPlaceholder(txtFirstName, "First Name");
            SetPlaceholder(txtLastName, "Last Name");
            SetPlaceholder(txtMiddleName, "Middle Name");
            SetPlaceholder(txtCellPhone, "Cell Phone");
            SetPlaceholder(txtHomePhone, "Home Phone");
            SetPlaceholder(txtEmail1, "Email Address");
            SetPlaceholder(txtEmail2, "Email Address 2 (Optional)");
            SetPlaceholder(txtAccBal, "Account Balance");
            SetPlaceholder(txtInsurance, "Insurance");
            SetPlaceholder(txtStreet, "Street");
            SetPlaceholder(txtCity, "City");
            SetPlaceholder(txtZipCode, "Zip Code");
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

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;

            textBox.Enter += (sender, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private void txtState_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtZipCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void SelectState(string state)
        {
            foreach (KeyValuePair<string, string> option in UsStates.Options)
            {
                if (string.Equals(option.Key, state, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(option.Value, state, StringComparison.OrdinalIgnoreCase))
                {
                    cmbstate.SelectedValue = option.Value;
                    return;
                }
            }

            cmbstate.SelectedIndex = -1;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM PATIENT WHERE PATIENT_ID = @PatientID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtFirstName.Text = reader["PATIENT_FIRST_NAME"].ToString();
                    txtLastName.Text = reader["PATIENT_LAST_NAME"].ToString();
                    txtMiddleName.Text = reader["PATIENT_MIDDLE_NAME"].ToString();

                    dtpDOB.Value = Convert.ToDateTime(reader["DOB"]);

                    // Replace these with your actual control names
                    txtCellPhone.Text = reader["PATIENT_CELL_PHONE"].ToString();
                    txtHomePhone.Text = reader["PATIENT_HOME_PHONE"].ToString();
                    txtEmail1.Text = reader["PATIENT_EMAIL1"].ToString();
                    txtEmail2.Text = reader["PATIENT_EMAIL2"].ToString();

                   

                    txtAccBal.Text = reader["PATIENT_ACCOUNT_BALANCE"].ToString();
                    txtInsurance.Text = reader["INSURANCE_PROVIDER"].ToString();

                    txtStreet.Text = reader["PATIENT_STREET"].ToString();
                    txtCity.Text = reader["PATIENT_CITY"].ToString();

                    cmbGender.Text = reader["PATIENT_GENDER"].ToString().Trim();
                    SelectState(reader["PATIENT_STATE"].ToString().Trim());

                    txtZipCode.Text = reader["PATIENT_ZIP"].ToString();


                    txtFirstName.ForeColor = Color.Black;
                    txtLastName.ForeColor = Color.Black;
                    txtMiddleName.ForeColor = Color.Black;
                    txtPatientID.ForeColor = Color.Black;
                    txtHomePhone.ForeColor = Color.Black;
                    txtEmail1.ForeColor = Color.Black;
                    txtEmail2.ForeColor = Color.Black;
                    cmbGender.ForeColor = Color.Black;
                    txtAccBal.ForeColor = Color.Black;
                    txtInsurance.ForeColor = Color.Black;
                    txtStreet.ForeColor = Color.Black;
                    txtCity.ForeColor = Color.Black;
                    cmbstate.ForeColor = Color.Black;
                    txtZipCode.ForeColor = Color.Black;
                }
                else
                {
                    MessageBox.Show("Patient not found.");
                }

                reader.Close();
            }



        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            { 



            string connectionString = ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("dbo.UPDATE_PATIENT", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PATIENT_ID", txtPatientID.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_FIRST_NAME", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_LAST_NAME", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_MIDDLE_NAME", txtMiddleName.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value);
                    cmd.Parameters.AddWithValue("@PATIENT_CELL_PHONE", txtCellPhone.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_HOME_PHONE", txtHomePhone.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_EMAIL1", txtEmail1.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_EMAIL2", txtEmail2.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_GENDER", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_ACCOUNT_BALANCE", decimal.Parse(txtAccBal.Text));
                    cmd.Parameters.AddWithValue("@INSURANCE_PROVIDER", txtInsurance.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_CITY", txtCity.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_STATE", Convert.ToString(cmbstate.SelectedValue));
                    cmd.Parameters.AddWithValue("@PATIENT_STREET", txtStreet.Text);
                    cmd.Parameters.AddWithValue("@PATIENT_ZIP", txtZipCode.Text);

                    con.Open();

                    int rowsAffected = Convert.ToInt32(cmd.ExecuteScalar());

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Patient information updated successfully!");
                    }
                    else
                    {
                        MessageBox.Show("No patient was updated. Check the Patient ID.");
                    }
                }
            }
            }
            catch (Exception)
            {
                MessageBox.Show("You have entered invalid data. Please check your entries.");

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientID.Text))
            {
                MessageBox.Show("Please enter a Patient ID first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.DELETE_PATIENT", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@PATIENT_ID", txtPatientID.Text);

                        con.Open();

                        int rowsAffected = Convert.ToInt32(cmd.ExecuteScalar());

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Patient deleted successfully!");

                            // Clear the form
                            txtPatientID.Clear();
                            txtFirstName.Clear();
                            txtLastName.Clear();
                            txtMiddleName.Clear();
                            txtCellPhone.Clear();
                            txtHomePhone.Clear();
                            txtEmail1.Clear();
                            txtEmail2.Clear();
                            txtAccBal.Clear();
                            txtInsurance.Clear();
                            txtStreet.Clear();
                            txtCity.Clear();
                            txtZipCode.Clear();

                            cmbGender.SelectedIndex = -1;
                            cmbstate.SelectedIndex = -1;
                            dtpDOB.Value = DateTime.Today;
                        }
                        else
                        {
                            MessageBox.Show("Patient not found.");
                        }
                    }
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
