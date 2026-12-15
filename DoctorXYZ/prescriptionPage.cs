using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class frmPrescriptions : Form
    {
        public frmPrescriptions()
        {
            InitializeComponent();
            DataGridViewHeaders.Configure(dataGridView1);
            StyleDataGridView();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }

        private void frmPrescriptions_Load(object sender, EventArgs e)
        {
            this.pRESCRIPTIONTableAdapter.Fill(this.finalDatabaseV1DataSet1.PRESCRIPTION);
        }
        public void RefreshGrid1()
        {
            this.pRESCRIPTIONTableAdapter.Fill(this.finalDatabaseV1DataSet1.PRESCRIPTION);
            dataGridView1.Refresh();
        }



        private void btnAddPrescription_Click(object sender, EventArgs e)
        {
            addp addpre = new addp();
            addpre.Show();
        }

        private void btnEditPrescription_Click(object sender, EventArgs e)
        {
            editp editPrescription = new editp();
            editPrescription.Show();
        }
        private void StyleDataGridView()
        {
            // General appearance
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.GridColor = Color.FromArgb(230, 230, 230);

            // Font
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // Row appearance
            dataGridView1.RowTemplate.Height = 38;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(45, 45, 45);

            // Selected row
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 250);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 30, 30);

            // Column headers
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 55, 85);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersHeight = 45;

            // Remove row headers
            dataGridView1.RowHeadersVisible = false;

            // Borders
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Selection settings
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            // Database grid settings
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            // Automatically fit columns
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Disable automatic row resizing
            dataGridView1.AllowUserToResizeRows = false;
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
