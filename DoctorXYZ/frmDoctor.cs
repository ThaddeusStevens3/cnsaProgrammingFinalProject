using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class frmDoctor : Form
    {
        public frmDoctor()
        {
            InitializeComponent();
            DataGridViewHeaders.Configure(dataGridView1);
            StyleDataGridView();
        }

        private void frmDoctor_Load(object sender, EventArgs e)
        {
            try
            {
                XYZINCDataSetTableAdapters.DOCTORTableAdapter doctorTableAdapter =
                    new XYZINCDataSetTableAdapters.DOCTORTableAdapter();
                doctorTableAdapter.Fill(xYZINCDataSet.DOCTOR);
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dataGridView1.ScrollBars = ScrollBars.Both;
                dataGridView1.AllowUserToResizeColumns = true;
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                MessageBox.Show("Could not load doctor records: " + ex.Message,
                    "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleDataGridView()

        // this code i found qa template for online, so i used it to make the datagridview look better, its the same on all 4 pages, so thats pretty cool.
        {
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = System.Drawing.Color.White;
            dataGridView1.GridColor = System.Drawing.Color.FromArgb(230, 230, 230);
            dataGridView1.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10);
            dataGridView1.RowTemplate.Height = 38;
            dataGridView1.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(245, 248, 252);
            dataGridView1.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(45, 45, 45);
            dataGridView1.DefaultCellStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(210, 230, 250);
            dataGridView1.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.FromArgb(30, 30, 30);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(35, 55, 85);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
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

        private void btnHomePatient_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {
            (new frmPhys()).Show();
            Hide();
        }

        private void btnEditDoctor_Click(object sender, EventArgs e)
        {
            (new EditDoctor()).Show();
            Hide();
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
