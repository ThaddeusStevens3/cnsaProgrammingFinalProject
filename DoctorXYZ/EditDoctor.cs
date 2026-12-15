using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class EditDoctor : Form
    {
        public EditDoctor()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string doctorId = txtDoctorID.Text.Trim();
            if (string.IsNullOrWhiteSpace(doctorId))
            {
                lblTitle.Text = "Enter a doctor ID to search.";
                txtDoctorID.Focus();
                return;
            }

            txtDoctorID.Clear();
            txtDoctorID.ReadOnly = false;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMiddleName.Clear();
            dtpDOB.Value = DateTime.Today;
            txtCellPhone.Clear();
            txtEmail.Clear();
            txtSalary.Clear();
            txtSpecialty.Clear();
            cmbGender.SelectedIndex = -1;
            txtCity.Clear();
            cmbState.SelectedIndex = -1;
            txtStreet.Clear();
            txtZip.Clear();
            txtDoctorID.Text = doctorId;

            const string query = @"SELECT DOCTOR_FIRST_NAME, DOCTOR_LAST_NAME, DOCTOR_MIDDLE_NAME,
                    DOB, DOCTOR_CELL_PHONE, DOCTOR_EMAIL1, DOCTOR_SALARY, DOCTOR_SPECIALTY_1,
                    DOCTOR_GENDER, DOCTOR_CITY, DOCTOR_STATE, DOCTOR_STREET, DOCTOR_ZIP
                FROM dbo.DOCTOR
                WHERE DOCTOR_ID = @DOCTOR_ID";

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@DOCTOR_ID", SqlDbType.VarChar, 7).Value = doctorId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            txtDoctorID.ReadOnly = false;
                            lblTitle.Text = "Doctor not found.";
                            return;
                        }

                        txtFirstName.Text = ReadValue(reader, "DOCTOR_FIRST_NAME");
                        txtLastName.Text = ReadValue(reader, "DOCTOR_LAST_NAME");
                        txtMiddleName.Text = ReadValue(reader, "DOCTOR_MIDDLE_NAME");
                        dtpDOB.Value = reader["DOB"] == DBNull.Value
                            ? DateTime.Today
                            : Convert.ToDateTime(reader["DOB"]);
                        txtCellPhone.Text = ReadValue(reader, "DOCTOR_CELL_PHONE");
                        txtEmail.Text = ReadValue(reader, "DOCTOR_EMAIL1");
                        txtSalary.Text = ReadValue(reader, "DOCTOR_SALARY");
                        txtSpecialty.Text = ReadValue(reader, "DOCTOR_SPECIALTY_1");
                        cmbGender.Text = ReadValue(reader, "DOCTOR_GENDER").Trim();
                        txtCity.Text = ReadValue(reader, "DOCTOR_CITY");

                        string state = ReadValue(reader, "DOCTOR_STATE").Trim();
                        cmbState.SelectedIndex = -1;
                        foreach (System.Collections.Generic.KeyValuePair<string, string> option in cmbState.Items)
                        {
                            if (string.Equals(option.Key, state, StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(option.Value, state, StringComparison.OrdinalIgnoreCase))
                            {
                                cmbState.SelectedItem = option;
                                break;
                            }
                        }

                        txtStreet.Text = ReadValue(reader, "DOCTOR_STREET");
                        txtZip.Text = ReadValue(reader, "DOCTOR_ZIP");
                    }
                }

                txtDoctorID.ReadOnly = true;
                lblTitle.Text = "Edit Doctor";
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                lblTitle.Text = "Could not load doctor: " + ex.Message;
            }
        }

        private static string ReadValue(SqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value ? string.Empty : Convert.ToString(reader[columnName]);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtDoctorID.ReadOnly == false)
            {
                lblTitle.Text = "Search for a doctor before saving.";
                txtDoctorID.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(cmbGender.Text) ||
                cmbState.SelectedValue == null)
            {
                lblTitle.Text = "First name, last name, gender, and state are required.";
                return;
            }

            decimal salary;
            if (!decimal.TryParse(txtSalary.Text, out salary))
            {
                lblTitle.Text = "Enter a valid salary.";
                txtSalary.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand("dbo.EDIT_DOCTOR", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@DOCTOR_ID", SqlDbType.VarChar, 7).Value = txtDoctorID.Text.Trim();
                    command.Parameters.Add("@DOCTOR_FIRST_NAME", SqlDbType.VarChar, 25).Value = txtFirstName.Text.Trim();
                    command.Parameters.Add("@DOCTOR_LAST_NAME", SqlDbType.VarChar, 25).Value = txtLastName.Text.Trim();
                    command.Parameters.Add("@DOCTOR_MIDDLE_NAME", SqlDbType.VarChar, 25).Value =
                        string.IsNullOrWhiteSpace(txtMiddleName.Text) ? (object)DBNull.Value : txtMiddleName.Text.Trim();
                    command.Parameters.Add("@DOB", SqlDbType.Date).Value = dtpDOB.Value.Date;
                    command.Parameters.Add("@DOCTOR_CELL_PHONE", SqlDbType.VarChar, 20).Value =
                        string.IsNullOrWhiteSpace(txtCellPhone.Text) ? (object)DBNull.Value : txtCellPhone.Text.Trim();
                    command.Parameters.Add("@DOCTOR_EMAIL1", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim();

                    SqlParameter salaryParameter = command.Parameters.Add("@DOCTOR_SALARY", SqlDbType.Decimal);
                    salaryParameter.Precision = 7;
                    salaryParameter.Scale = 2;
                    salaryParameter.Value = salary;

                    command.Parameters.Add("@DOCTOR_SPECIALTY_1", SqlDbType.VarChar, 30).Value =
                        string.IsNullOrWhiteSpace(txtSpecialty.Text) ? (object)DBNull.Value : txtSpecialty.Text.Trim();
                    command.Parameters.Add("@DOCTOR_GENDER", SqlDbType.VarChar, 6).Value = cmbGender.Text;
                    command.Parameters.Add("@DOCTOR_CITY", SqlDbType.VarChar, 30).Value =
                        string.IsNullOrWhiteSpace(txtCity.Text) ? (object)DBNull.Value : txtCity.Text.Trim();
                    command.Parameters.Add("@DOCTOR_STATE", SqlDbType.Char, 2).Value = Convert.ToString(cmbState.SelectedValue);
                    command.Parameters.Add("@DOCTOR_STREET", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(txtStreet.Text) ? (object)DBNull.Value : txtStreet.Text.Trim();
                    command.Parameters.Add("@DOCTOR_ZIP", SqlDbType.VarChar, 7).Value =
                        string.IsNullOrWhiteSpace(txtZip.Text) ? (object)DBNull.Value : txtZip.Text.Trim();

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                lblTitle.Text = "Doctor information updated successfully.";
            }
            catch (SqlException ex)
            {
                lblTitle.Text = "Could not update doctor: " + ex.Message;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtDoctorID.ReadOnly == false || string.IsNullOrWhiteSpace(txtDoctorID.Text))
            {
                lblTitle.Text = "Search for a doctor before deleting a record.";
                txtDoctorID.Focus();
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this doctor?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand("dbo.DELETE_DOCTOR", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@DOCTOR_ID", SqlDbType.VarChar, 7).Value = txtDoctorID.Text.Trim();
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                lblTitle.Text = "Doctor deleted successfully.";
                txtDoctorID.Clear();
                txtDoctorID.ReadOnly = false;
                txtFirstName.Clear();
                txtLastName.Clear();
                txtMiddleName.Clear();
                dtpDOB.Value = DateTime.Today;
                txtCellPhone.Clear();
                txtEmail.Clear();
                txtSalary.Clear();
                txtSpecialty.Clear();
                cmbGender.SelectedIndex = -1;
                txtCity.Clear();
                cmbState.SelectedIndex = -1;
                txtStreet.Clear();
                txtZip.Clear();
            }
            catch (SqlException ex)
            {
                lblTitle.Text = "Could not delete doctor: " + ex.Message;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDoctorID.Clear();
            txtDoctorID.ReadOnly = false;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMiddleName.Clear();
            dtpDOB.Value = DateTime.Today;
            txtCellPhone.Clear();
            txtEmail.Clear();
            txtSalary.Clear();
            txtSpecialty.Clear();
            cmbGender.SelectedIndex = -1;
            txtCity.Clear();
            cmbState.SelectedIndex = -1;
            txtStreet.Clear();
            txtZip.Clear();
            txtDoctorID.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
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

        private void mnuFileHome_Click(object sender, EventArgs e) { ReturnHome(); }

        private void ReturnHome()
        {
            new frmHome().Show();
            Hide();
        }
    }
}
