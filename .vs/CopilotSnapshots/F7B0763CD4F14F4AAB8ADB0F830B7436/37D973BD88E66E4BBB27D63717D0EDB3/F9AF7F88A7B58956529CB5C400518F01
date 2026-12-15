using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class editp : Form
    {
        private bool prescriptionLoaded;

        public editp()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string prescriptionId = txtPrescriptionID.Text.Trim();
            if (string.IsNullOrWhiteSpace(prescriptionId))
            {
                lblTitle.Text = "Enter a prescription ID to search.";
                txtPrescriptionID.Focus();
                return;
            }

            prescriptionLoaded = false;
            txtPrescriptionID.ReadOnly = false;
            txtPatientID.Clear();
            txtPrescriptionName.Clear();
            cmbConsumptionMethod.SelectedIndex = -1;
            txtRefillNumber.Clear();
            dtpPrescriptionDate.Value = DateTime.Today;
            txtCost.Clear();
            txtCapsuleCount.Clear();
            txtMgPerCapsule.Clear();
            txtPrescriptionID.Text = prescriptionId;

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand(
                    "SELECT PATIENT_ID, PRESCRIPTION_NAME, CONSUMPTION_METHOD, REFILL_NUMBER, " +
                    "PRESCRIPTION_DATE, COST, CAPSULE_COUNT, mg_PER_CAPSULE " +
                    "FROM dbo.PRESCRIPTION WHERE PRESCRIPTION_ID = @PRESCRIPTION_ID", connection))
                {
                    command.Parameters.Add("@PRESCRIPTION_ID", SqlDbType.VarChar, 7).Value = prescriptionId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            lblTitle.Text = "Prescription not found.";
                            return;
                        }

                        txtPatientID.Text = ReadValue(reader, "PATIENT_ID");
                        txtPrescriptionName.Text = ReadValue(reader, "PRESCRIPTION_NAME");
                        cmbConsumptionMethod.Text = ReadValue(reader, "CONSUMPTION_METHOD");
                        txtRefillNumber.Text = ReadValue(reader, "REFILL_NUMBER");
                        dtpPrescriptionDate.Value = Convert.ToDateTime(reader["PRESCRIPTION_DATE"]);
                        txtCost.Text = ReadValue(reader, "COST");
                        txtCapsuleCount.Text = ReadValue(reader, "CAPSULE_COUNT");
                        txtMgPerCapsule.Text = ReadValue(reader, "mg_PER_CAPSULE");
                    }
                }

                prescriptionLoaded = true;
                txtPrescriptionID.ReadOnly = true;
                lblTitle.Text = "Edit Prescription";
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                lblTitle.Text = "Could not load prescription: " + ex.Message;
            }
        }

        private static string ReadValue(SqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value ? string.Empty : Convert.ToString(reader[columnName]);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!prescriptionLoaded)
            {
                lblTitle.Text = "Search for a prescription before saving.";
                txtPrescriptionID.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPatientID.Text) ||
                string.IsNullOrWhiteSpace(txtPrescriptionName.Text) ||
                string.IsNullOrWhiteSpace(cmbConsumptionMethod.Text))
            {
                lblTitle.Text = "Patient ID, prescription name, and method are required.";
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand("dbo.EDIT_PRESCRIPTION", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@PRESCRIPTION_ID", SqlDbType.VarChar, 7).Value = txtPrescriptionID.Text.Trim();
                    command.Parameters.Add("@PATIENT_ID", SqlDbType.VarChar, 7).Value = txtPatientID.Text.Trim();
                    command.Parameters.Add("@PRESCRIPTION_NAME", SqlDbType.VarChar, 25).Value = txtPrescriptionName.Text.Trim();
                    command.Parameters.Add("@CONSUMPTION_METHOD", SqlDbType.VarChar, 25).Value = cmbConsumptionMethod.Text.Trim();
                    command.Parameters.Add("@REFILL_NUMBER", SqlDbType.VarChar, 25).Value =
                        string.IsNullOrWhiteSpace(txtRefillNumber.Text) ? (object)DBNull.Value : txtRefillNumber.Text.Trim();
                    command.Parameters.Add("@PRESCRIPTION_DATE", SqlDbType.Date).Value = dtpPrescriptionDate.Value.Date;
                    command.Parameters.Add("@COST", SqlDbType.VarChar, 10).Value =
                        string.IsNullOrWhiteSpace(txtCost.Text) ? (object)DBNull.Value : txtCost.Text.Trim();
                    command.Parameters.Add("@CAPSULE_COUNT", SqlDbType.VarChar, 10).Value =
                        string.IsNullOrWhiteSpace(txtCapsuleCount.Text) ? (object)DBNull.Value : txtCapsuleCount.Text.Trim();
                    command.Parameters.Add("@mg_PER_CAPSULE", SqlDbType.VarChar, 10).Value =
                        string.IsNullOrWhiteSpace(txtMgPerCapsule.Text) ? (object)DBNull.Value : txtMgPerCapsule.Text.Trim();

                    connection.Open();
                    if (command.ExecuteNonQuery() == 0)
                    {
                        lblTitle.Text = "Prescription not found.";
                        return;
                    }
                }

                frmPrescriptions prescriptionPage = new frmPrescriptions();
                prescriptionPage.RefreshGrid1();
                prescriptionPage.Show();

                lblTitle.Text = "Prescription updated successfully.";
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                SqlException sqlError = ex as SqlException;
                lblTitle.Text = sqlError != null && sqlError.Number == 547
                    ? "The Patient ID does not match an existing patient."
                    : "Could not update prescription: " + ex.Message;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!prescriptionLoaded)
            {
                lblTitle.Text = "Search for a prescription before deleting.";
                txtPrescriptionID.Focus();
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this prescription?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand("dbo.DELETE_PRESCRIPTION", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@PRESCRIPTION_ID", SqlDbType.VarChar, 7).Value =
                        txtPrescriptionID.Text.Trim();
                    connection.Open();

                    if (command.ExecuteNonQuery() == 0)
                    {
                        lblTitle.Text = "Prescription not found.";
                        return;
                    }
                }

                frmPrescriptions prescriptionPage = new frmPrescriptions();
                prescriptionPage.RefreshGrid1();
                prescriptionPage.Show();

                lblTitle.Text = "Prescription deleted successfully.";
                prescriptionLoaded = false;
                txtPrescriptionID.ReadOnly = false;
                txtPatientID.Clear();
                txtPrescriptionName.Clear();
                cmbConsumptionMethod.SelectedIndex = -1;
                txtRefillNumber.Clear();
                dtpPrescriptionDate.Value = DateTime.Today;
                txtCost.Clear();
                txtCapsuleCount.Clear();
                txtMgPerCapsule.Clear();
                txtPrescriptionID.Clear();
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                lblTitle.Text = "Could not delete prescription: " + ex.Message;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            prescriptionLoaded = false;
            txtPrescriptionID.Clear();
            txtPrescriptionID.ReadOnly = false;
            txtPatientID.Clear();
            txtPrescriptionName.Clear();
            cmbConsumptionMethod.SelectedIndex = -1;
            txtRefillNumber.Clear();
            dtpPrescriptionDate.Value = DateTime.Today;
            txtCost.Clear();
            txtCapsuleCount.Clear();
            txtMgPerCapsule.Clear();
            txtPrescriptionID.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
