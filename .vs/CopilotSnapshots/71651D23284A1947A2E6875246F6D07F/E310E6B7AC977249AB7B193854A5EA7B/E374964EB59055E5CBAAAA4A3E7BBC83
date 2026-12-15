using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DoctorXYZ
{
    public partial class Form2 : Form
    {
        private readonly FinalDatabaseV1DataSet1 refillDataSet = new FinalDatabaseV1DataSet1();
        private readonly FinalDatabaseV1DataSet1TableAdapters.REFILLSTableAdapter refillTableAdapter =
            new FinalDatabaseV1DataSet1TableAdapters.REFILLSTableAdapter();

        public Form2()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = refillDataSet.REFILLS;
            DataGridViewHeaders.Configure(dataGridView1);
            VisibleChanged += Form2_VisibleChanged;
            StyleDataGridView();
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

        private void Form2_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                LoadRefills();
            }
        }

        private void LoadRefills()
        {
            try
            {
                refillTableAdapter.Fill(refillDataSet.REFILLS);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Unable to load refills: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            (new AddRefill()).Show();
            Hide();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }

        private void pnlHome_Paint(object sender, PaintEventArgs e)
        {

        }

        private void mnuRefills_Click(object sender, EventArgs e)
        {

        }

        private void mnuHome_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void mnuHome_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void mnuHome_ItemClicked_2(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuHome_ItemClicked_3(object sender, ToolStripItemClickedEventArgs e)
        {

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

        private void mnuRefills_Click_1(object sender, EventArgs e)
        {
            (new Form2()).Show();
            this.Hide();
        }

        private void mnuFileHome_Click(object sender, EventArgs e)
        {
            ReturnHome();
        }

        private void btnEditRefill_Click(object sender, EventArgs e)
        {
            (new EditRefill()).Show();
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

        private void ReturnHome()
        {
            new frmHome().Show();
            Hide();
        }
    }
}
