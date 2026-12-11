using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class EditDoctor : Form
    {
        private bool doctorLoaded;

        public EditDoctor()
        {
            InitializeComponent();
            cmbState.DisplayMember = "Key";
            cmbState.ValueMember = "Value";
            cmbState.DataSource = UsStates.Options;
            ApplicationMenu.Configure(this, mnuFile, mnuFileHome, mnuFileExit, mnuPatients, mnuPrescriptions, mnuRefills);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string doctorId = txtDoctorID.Text.Trim();
            if (string.IsNullOrWhiteSpace(doctorId))
            {
                MessageBox.Show("Enter a doctor ID to search.", "Doctor ID required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDoctorID.Focus();
                return;
            }

            ClearDoctorFields();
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
                            doctorLoaded = false;
                            txtDoctorID.ReadOnly = false;
                            MessageBox.Show("Doctor not found.", "Search",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        SelectState(ReadValue(reader, "DOCTOR_STATE").Trim());
                        txtStreet.Text = ReadValue(reader, "DOCTOR_STREET");
                        txtZip.Text = ReadValue(reader, "DOCTOR_ZIP");
                    }
                }

                doctorLoaded = true;
                txtDoctorID.ReadOnly = true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while searching for the doctor: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Could not read the doctor record: " + ex.Message,
                    "Search error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ReadValue(SqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value ? string.Empty : Convert.ToString(reader[columnName]);
        }

        private void SelectState(string state)
        {
            foreach (System.Collections.Generic.KeyValuePair<string, string> option in UsStates.Options)
            {
                if (string.Equals(option.Key, state, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(option.Value, state, StringComparison.OrdinalIgnoreCase))
                {
                    cmbState.SelectedValue = option.Value;
                    return;
                }
            }

            cmbState.SelectedIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!doctorLoaded)
            {
                MessageBox.Show("Search for a doctor before saving changes.", "Doctor not loaded",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDoctorID.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(cmbGender.Text) ||
                cmbState.SelectedValue == null)
            {
                MessageBox.Show("First name, last name, gender, and state are required.",
                    "Required information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal salary;
            if (!decimal.TryParse(txtSalary.Text, out salary) || salary < 0 || salary > 99999.99m)
            {
                MessageBox.Show("Enter a valid salary between 0 and 99999.99.", "Invalid salary",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    AddOptionalParameter(command, "@DOCTOR_MIDDLE_NAME", SqlDbType.VarChar, 25, txtMiddleName.Text);
                    command.Parameters.Add("@DOB", SqlDbType.Date).Value = dtpDOB.Value.Date;
                    AddOptionalParameter(command, "@DOCTOR_CELL_PHONE", SqlDbType.VarChar, 20, txtCellPhone.Text);
                    AddOptionalParameter(command, "@DOCTOR_EMAIL1", SqlDbType.VarChar, 50, txtEmail.Text);

                    SqlParameter salaryParameter = command.Parameters.Add("@DOCTOR_SALARY", SqlDbType.Decimal);
                    salaryParameter.Precision = 7;
                    salaryParameter.Scale = 2;
                    salaryParameter.Value = salary;

                    AddOptionalParameter(command, "@DOCTOR_SPECIALTY_1", SqlDbType.VarChar, 30, txtSpecialty.Text);
                    command.Parameters.Add("@DOCTOR_GENDER", SqlDbType.VarChar, 6).Value = cmbGender.Text;
                    AddOptionalParameter(command, "@DOCTOR_CITY", SqlDbType.VarChar, 30, txtCity.Text);
                    command.Parameters.Add("@DOCTOR_STATE", SqlDbType.Char, 2).Value = Convert.ToString(cmbState.SelectedValue);
                    AddOptionalParameter(command, "@DOCTOR_STREET", SqlDbType.VarChar, 50, txtStreet.Text);
                    AddOptionalParameter(command, "@DOCTOR_ZIP", SqlDbType.VarChar, 7, txtZip.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Doctor information updated successfully!", "Doctor updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while updating the doctor: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AddOptionalParameter(SqlCommand command, string name, SqlDbType type, int size, string value)
        {
            command.Parameters.Add(name, type, size).Value =
                string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!doctorLoaded || string.IsNullOrWhiteSpace(txtDoctorID.Text))
            {
                MessageBox.Show("Search for a doctor before deleting a record.", "Doctor not loaded",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDoctorID.Focus();
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this doctor?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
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

                MessageBox.Show("Doctor deleted successfully!", "Doctor deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearDoctorFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while deleting the doctor: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearDoctorFields()
        {
            doctorLoaded = false;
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDoctorFields();
            txtDoctorID.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
