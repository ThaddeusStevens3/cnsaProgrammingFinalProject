using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class AddRefill : Form
    {
        public AddRefill()
        {
            InitializeComponent();
            ApplicationMenu.Configure(this, mnuFile, mnuFileHome, mnuFileExit,
                mnuPatients, mnuPrescriptions, mnuRefills);
        }

        private void btnHomePatient_Click(object sender, EventArgs e)
        {
            ApplicationMenu.ReturnHome(this);
        }

        private void btnEditRefill_Click(object sender, EventArgs e)
        {
            (new EditRefill()).Show();
            Hide();
        }

        private void btnAddRefill_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRefillID.Text) ||
                string.IsNullOrWhiteSpace(txtPrescriptionID.Text) ||
                string.IsNullOrWhiteSpace(txtRefillCost.Text))
            {
                MessageBox.Show("Enter a refill ID, prescription ID, and refill cost.",
                    "Required information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal cost;
            if (!decimal.TryParse(txtRefillCost.Text, out cost) || cost < 0)
            {
                MessageBox.Show("Enter a valid, non-negative refill cost.", "Invalid cost",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRefillCost.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["FinalDatabaseV1"].ConnectionString))
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO dbo.REFILLS " +
                    "(REFILL_ID, PRESCRIPTION_ID, COST_PER_REFILL, PICKUP_DATE, PICKUP_LOCATION, PICKUP_INDIVIDUAL) " +
                    "VALUES (@REFILL_ID, @PRESCRIPTION_ID, @COST_PER_REFILL, @PICKUP_DATE, @PICKUP_LOCATION, @PICKUP_INDIVIDUAL)",
                    connection))
                {
                    command.Parameters.Add("@REFILL_ID", SqlDbType.VarChar, 7).Value = txtRefillID.Text.Trim();
                    command.Parameters.Add("@PRESCRIPTION_ID", SqlDbType.VarChar, 7).Value = txtPrescriptionID.Text.Trim();
                    command.Parameters.Add("@COST_PER_REFILL", SqlDbType.VarChar, 25).Value =
                        cost.ToString("0.00", CultureInfo.InvariantCulture);
                    command.Parameters.Add("@PICKUP_DATE", SqlDbType.Date).Value = datePickupDate.Value.Date;
                    AddOptionalParameter(command, "@PICKUP_LOCATION", txtPickupLocation.Text);
                    AddOptionalParameter(command, "@PICKUP_INDIVIDUAL", txtPickupIndividual.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Refill added successfully!", "Refill added",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while adding the refill: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AddOptionalParameter(SqlCommand command, string name, string value)
        {
            command.Parameters.Add(name, SqlDbType.VarChar, 50).Value =
                string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private void ClearFields()
        {
            txtRefillID.Clear();
            txtPrescriptionID.Clear();
            txtRefillCost.Clear();
            datePickupDate.Value = DateTime.Today;
            txtPickupLocation.Clear();
            txtPickupIndividual.Clear();
            txtRefillID.Focus();
        }
    }
}
