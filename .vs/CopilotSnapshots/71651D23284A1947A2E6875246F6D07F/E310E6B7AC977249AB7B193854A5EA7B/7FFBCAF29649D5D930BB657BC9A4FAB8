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

            // these are all of the boxes that show up in the form, they're like, the columns in the DB.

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






        private void mnuFileHome_Click(object sender, EventArgs e)
        {
            //goes back to our homepage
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



        //Color time, its time for colors.
        // -michael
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
            foreach (KeyValuePair<string, string> option in cmbstate.Items)
            {
                if (string.Equals(option.Key, state, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(option.Value, state, StringComparison.OrdinalIgnoreCase))
                {
                    cmbstate.SelectedItem = option;
                    return;
                }
            }

            cmbstate.SelectedIndex = -1;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //connects to DB
            string connectionString =
                ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM PATIENT WHERE PATIENT_ID = @PatientID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();




                //conditions and colors
                if (reader.Read())
                {
                    txtFirstName.Text = reader["PATIENT_FIRST_NAME"].ToString();
                    txtLastName.Text = reader["PATIENT_LAST_NAME"].ToString();
                    txtMiddleName.Text = reader["PATIENT_MIDDLE_NAME"].ToString();

                    dtpDOB.Value = Convert.ToDateTime(reader["DOB"]);

                    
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
                        cmd.Parameters.AddWithValue("@PATIENT_FIRST_NAME", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@PATIENT_LAST_NAME", txtLastName.Text.Trim());
                        cmd.Parameters.Add("@PATIENT_MIDDLE_NAME", SqlDbType.VarChar, 25).Value =
                            string.IsNullOrWhiteSpace(txtMiddleName.Text)
                                ? (object)DBNull.Value
                                : txtMiddleName.Text.Trim();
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
            catch (Exception ex) //when (ex is SqlException || ex is InvalidOperationException)
            {
                MessageBox.Show("The patient could not be updated: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientID.Text))
            {
                MessageBox.Show("Please enter a Patient ID first.");
                return;
            }

            //well, we wanted to make sure they really want to delete someone. Saftey first :)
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




        //going back home
        private void ReturnHome()
        {
            new frmHome().Show();
            Hide();
        }
    }
}
