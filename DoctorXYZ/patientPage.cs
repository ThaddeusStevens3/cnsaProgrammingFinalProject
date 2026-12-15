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
            DataGridViewHeaders.Configure(dataGridView1);
            StyleDataGridView();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void frmPatients_Load(object sender, EventArgs e)
        {
            this.pATIENTTableAdapter1.Fill(this.finalDatabaseV1DataSet.PATIENT);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ScrollBars = ScrollBars.Both;
            dataGridView1.AllowUserToResizeColumns = true;
            dataGridView1.RowHeadersVisible = false;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void RefreshGrid()
        {
            this.pATIENTTableAdapter1.Fill(this.finalDatabaseV1DataSet.PATIENT);
            dataGridView1.Refresh();
        }


        public void AddPatient(
    string PatientID,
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
                using (SqlCommand cmd = new SqlCommand("dbo.ADD_PATIENT", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;


                    cmd.Parameters.Add("@PATIENT_ID", SqlDbType.VarChar, 25).Value = PatientID;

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
            frmAddPatient addPatientForm = new frmAddPatient();
            addPatientForm.Show();
           
        }

        private void btnHomePatient_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }
        private void StyleDataGridView()
        {
          
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.GridColor = Color.FromArgb(230, 230, 230);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView1.RowTemplate.Height = 38;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(45, 45, 45);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 250);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 30, 30);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 55, 85);

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersHeight = 45;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToResizeRows = false;
        }

        private void btnEditPatient_Click(object sender, EventArgs e)
        {
            EditPatient editPatientForm = new EditPatient();
            editPatientForm.Show();
        }

        private void lblTitlePatient_Click(object sender, EventArgs e)
        {

        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuPatients_Click(object sender, EventArgs e)
        {
            (new frmPatients()).Show();
            this.Hide();
        }

        private void mnuPrescriptions_Click(object sender, EventArgs e)
        {
            (new frmPrescriptions()).Show();
            this.Hide();
        }

        private void mnuRefills_Click(object sender, EventArgs e)
        {
            (new Form2()).Show();
            this.Hide();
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
