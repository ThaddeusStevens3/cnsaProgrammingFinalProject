//Authors: Joshua, Michael, and Bobby
//Purpose: This is our final project in CNSA programming, it is a portal that pharmacists can use to interact with the database.

 /*     
        
         ,_
  (\(\      \\
  / .. \      ||
  \Y_, '----.//
    ) /
    |   \_ /  ;
     \\ |\`\ |
   ((_ / (_(_ /



*/


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
            this.SuspendLayout();
            // 
            // frmHome
            // 
            this.ClientSize = new System.Drawing.Size(758, 451);
            this.Name = "frmHome";
            this.ResumeLayout(false);
        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnToPatients_Click(object sender, EventArgs e)
        {
            (new frmPatients()).Show();
            this.Hide();
        }

        private void mnuContextExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnToPrescriptions_Click(object sender, EventArgs e)
        {
            (new frmPrescriptions()).Show();
            this.Hide();
        }

        private void btnRefills_Click(object sender, EventArgs e)
        {
            (new Form2()).Show();
            this.Hide();
        }

        public void patientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            (new frmPatients()).Show();
            this.Hide();
        }

        public void mnuPrescriptions_Click(object sender, EventArgs e)
        {
            (new frmPrescriptions()).Show();
            this.Hide();
        }

        private void mnuRefills_Click(object sender, EventArgs e)
        {
            (new Form2()).Show();
            this.Hide();
        }

        private void mnuFile_Click(object sender, EventArgs e)
        {

        }

        private void btnPhys_Click(object sender, EventArgs e)
        {
            (new frmDoctor()).Show();
            this.Hide();
        }

       

        //   private void InitializeComponent()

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
            Activate();
        }
    }

    internal static class DataGridViewHeaders
    {
        private static readonly System.Collections.Generic.Dictionary<string, string> HeaderNames =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // found the above dictionary on stackoverflow, it is used to make the headers of the datagridview more readable and user friendly.
                // Most of the weird code we did was refined from external sources
                

                { "DOCTOR_ID", "Doctor ID" },
                { "DOCTOR_FIRST_NAME", "First Name" },
                { "DOCTOR_LAST_NAME", "Last Name" },
                { "DOCTOR_MIDDLE_NAME", "Middle Name" },
                { "DOCTOR_CELL_PHONE", "Cell Phone" },
                { "DOCTOR_HOME_PHONE", "Home Phone" },
                { "DOCTOR_EMAIL1", "Email" },
                { "DOCTOR_EMAIL2", "Alternate Email" },
                { "DOCTOR_SALARY", "Salary" },
                { "DOCTOR_SPECIALTY_1", "Specialty" },
                { "DOCTOR_GENDER", "Gender" },
                { "DOCTOR_CITY", "City" },
                { "DOCTOR_STATE", "State" },
                { "DOCTOR_STREET", "Street" },
                { "DOCTOR_ZIP", "ZIP Code" },
                { "PATIENT_ID", "Patient ID" },
                { "PATIENT_FIRST_NAME", "First Name" },
                { "PATIENT_LAST_NAME", "Last Name" },
                { "PATIENT_MIDDLE_NAME", "Middle Name" },
                { "PATIENT_CELL_PHONE", "Cell Phone" },
                { "PATIENT_HOME_PHONE", "Home Phone" },
                { "PATIENT_EMAIL1", "Email" },
                { "PATIENT_EMAIL2", "Alternate Email" },
                { "PATIENT_GENDER", "Gender" },
                { "PATIENT_ACCOUNT_BALANCE", "Account Balance" },
                { "INSURANCE_PROVIDER", "Insurance Provider" },
                { "PATIENT_CITY", "City" },
                { "PATIENT_STATE", "State" },
                { "PATIENT_STREET", "Street" },
                { "PATIENT_ZIP", "ZIP Code" },
                { "PRESCRIPTION_ID", "Prescription ID" },
                { "PRESCRIPTION_NAME", "Prescription" },
                { "CONSUMPTION_METHOD", "Method" },
                { "REFILL_NUMBER", "Refills" },
                { "PRESCRIPTION_DATE", "Prescription Date" },
                { "COST", "Cost" },
                { "CAPSULE_COUNT", "Capsule Count" },
                { "mg_PER_CAPSULE", "Strength (mg)" },
                { "REFILL_ID", "Refill ID" },
                { "COST_PER_REFILL", "Cost per Refill" },
                { "PICKUP_DATE", "Pickup Date" },
                { "PICKUP_LOCATION", "Pickup Location" },
                { "PICKUP_INDIVIDUAL", "Picked Up By" },
                { "DOB", "Date of Birth" }
            };

        public static void Configure(DataGridView grid)
        {
            grid.DataBindingComplete += (sender, e) => ApplyHeaders(grid);
            ApplyHeaders(grid);
        }

        private static void ApplyHeaders(DataGridView grid)
        {
            // more stuff we found, this is connected to the dictionary above.
            foreach (DataGridViewColumn column in grid.Columns)
            {
                string dataName = string.IsNullOrEmpty(column.DataPropertyName)
                    ? column.Name
                    : column.DataPropertyName;

                string headerText;
                if (HeaderNames.TryGetValue(dataName, out headerText))
                {
                    column.HeaderText = headerText;
                    continue;
                }

                string readableName = dataName.Replace('_', ' ').ToLowerInvariant();
                column.HeaderText = System.Globalization.CultureInfo.CurrentCulture
                    .TextInfo.ToTitleCase(readableName);
            }
        }
    }
}
