using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class EditRefill : Form
    {
        private bool refillLoaded;

        public EditRefill()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string refillId = txtRefillID.Text.Trim();
            if (string.IsNullOrWhiteSpace(refillId))
            {
                MessageBox.Show("Enter a refill ID to search.", "Refill ID required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRefillID.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand(
                    "SELECT PRESCRIPTION_ID, COST_PER_REFILL, PICKUP_DATE, PICKUP_LOCATION, PICKUP_INDIVIDUAL " +
                    "FROM dbo.REFILLS WHERE REFILL_ID = @REFILL_ID", connection))
                {
                    command.Parameters.Add("@REFILL_ID", SqlDbType.VarChar, 7).Value = refillId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            refillLoaded = false;
                            txtRefillID.ReadOnly = false;
                            MessageBox.Show("Refill not found.", "Search",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        txtPrescriptionID.Text = ReadValue(reader, "PRESCRIPTION_ID");
                        txtRefillCost.Text = ReadValue(reader, "COST_PER_REFILL");
                        datePickupDate.Value = reader["PICKUP_DATE"] == DBNull.Value
                            ? DateTime.Today
                            : Convert.ToDateTime(reader["PICKUP_DATE"]);
                        txtPickupLocation.Text = ReadValue(reader, "PICKUP_LOCATION");
                        txtPickupIndividual.Text = ReadValue(reader, "PICKUP_INDIVIDUAL");
                    }
                }

                refillLoaded = true;
                txtRefillID.ReadOnly = true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while searching for the refill: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ReadValue(SqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value ? string.Empty : Convert.ToString(reader[columnName]);
        }

        private void btnEditRefill_Click(object sender, EventArgs e)
        {
            if (!refillLoaded)
            {
                MessageBox.Show("Search for a refill before saving changes.", "Refill not loaded",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRefillID.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrescriptionID.Text))
            {
                MessageBox.Show("Prescription ID is required.", "Required information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrescriptionID.Focus();
                return;
            }

            decimal cost;
            if (!decimal.TryParse(txtRefillCost.Text, out cost) || cost < 0)
            {
                MessageBox.Show("Enter a valid refill cost.", "Invalid cost",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRefillCost.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand(
                    "UPDATE dbo.REFILLS SET PRESCRIPTION_ID = @PRESCRIPTION_ID, " +
                    "COST_PER_REFILL = @COST_PER_REFILL, PICKUP_DATE = @PICKUP_DATE, " +
                    "PICKUP_LOCATION = @PICKUP_LOCATION, PICKUP_INDIVIDUAL = @PICKUP_INDIVIDUAL " +
                    "WHERE REFILL_ID = @REFILL_ID", connection))
                {
                    command.Parameters.Add("@REFILL_ID", SqlDbType.VarChar, 7).Value = txtRefillID.Text.Trim();
                    command.Parameters.Add("@PRESCRIPTION_ID", SqlDbType.VarChar, 7).Value = txtPrescriptionID.Text.Trim();
                    command.Parameters.Add("@COST_PER_REFILL", SqlDbType.VarChar, 25).Value = cost.ToString("0.00");
                    command.Parameters.Add("@PICKUP_DATE", SqlDbType.Date).Value = datePickupDate.Value.Date;
                    command.Parameters.Add("@PICKUP_LOCATION", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(txtPickupLocation.Text) ? (object)DBNull.Value : txtPickupLocation.Text.Trim();
                    command.Parameters.Add("@PICKUP_INDIVIDUAL", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(txtPickupIndividual.Text) ? (object)DBNull.Value : txtPickupIndividual.Text.Trim();

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No refill was updated.", "Refill not found",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                MessageBox.Show("Refill information updated successfully!", "Refill updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while updating the refill: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            refillLoaded = false;
            txtRefillID.Clear();
            txtRefillID.ReadOnly = false;
            txtPrescriptionID.Clear();
            txtRefillCost.Clear();
            datePickupDate.Value = DateTime.Today;
            txtPickupLocation.Clear();
            txtPickupIndividual.Clear();
            txtRefillID.Focus();
        }

        private void btnHomePatient_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }

        private void lblTitleAddRefill_Click(object sender, EventArgs e)
        {
        }

        private void mnuFileExit_Click(object sender, EventArgs e) { Close(); }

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
