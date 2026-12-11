using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class addp : Form
    {
        public addp()
        {
            InitializeComponent();

        }


        public int AddPrescription(
        string prescriptionID,
        string patientID,
        string prescriptionName,
        string consumptionMethod,
        string refillNumber,
        DateTime prescriptionDate,
        string cost,
        string capsuleCount,
        string mgPerCapsule)
        {
            using (SqlConnection conn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["FinalDatabasev1"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("ADD_PRESCRIPTION", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PRESCRIPTION_ID", prescriptionID);
                    cmd.Parameters.AddWithValue("@PATIENT_ID", patientID);
                    cmd.Parameters.AddWithValue("@PRESCRIPTION_NAME", prescriptionName);
                    cmd.Parameters.AddWithValue("@CONSUMPTION_METHOD", consumptionMethod);

                    cmd.Parameters.AddWithValue("@REFILL_NUMBER",
                        string.IsNullOrWhiteSpace(refillNumber) ? (object)DBNull.Value : refillNumber);

                    cmd.Parameters.AddWithValue("@PRESCRIPTION_DATE", prescriptionDate);

                    cmd.Parameters.AddWithValue("@COST",
                        string.IsNullOrWhiteSpace(cost) ? (object)DBNull.Value : cost);

                    cmd.Parameters.AddWithValue("@CAPSULE_COUNT",
                        string.IsNullOrWhiteSpace(capsuleCount) ? (object)DBNull.Value : capsuleCount);

                    cmd.Parameters.AddWithValue("@mg_PER_CAPSULE",
                        string.IsNullOrWhiteSpace(mgPerCapsule) ? (object)DBNull.Value : mgPerCapsule);

                    SqlParameter returnValue = new SqlParameter();
                    returnValue.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(returnValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(returnValue.Value);
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            string prescriptionID = txtPrescriptionID.Text;
            string patientID = txtPatientID.Text;
            string prescriptionName = txtPrescriptionName.Text;
            string consumptionMethod = cmbConsumptionMethod.Text;
            string refillNumber = txtRefillNumber.Text;
            DateTime prescriptionDate = dtpPrescriptionDate.Value;
            string cost = txtCost.Text;
            string capsuleCount = txtCapsuleCount.Text;
            string mgPerCapsule = txtMgPerCapsule.Text;

            try
            {
                AddPrescription(
                    prescriptionID,
                    patientID,
                    prescriptionName,
                    consumptionMethod,
                    refillNumber,
                    prescriptionDate,
                    cost,
                    capsuleCount,
                    mgPerCapsule
                );

                MessageBox.Show("Prescription added successfully!");
                
                frmPrescriptions prescriptionForm = (frmPrescriptions)Application.OpenForms["frmPrescriptions"];
                prescriptionForm.RefreshGrid1();
                this.Close();

            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Invalid Patient ID. Please enter an existing Patient ID.");
                }
                else
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
