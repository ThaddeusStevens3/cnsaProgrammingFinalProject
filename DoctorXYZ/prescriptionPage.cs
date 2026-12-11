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
            ApplicationMenu.Configure(this, mnuFile, mnuFileHome, mnuFileExit, mnuPatients, mnuPrescriptions, mnuRefills);
            StyleDataGridView();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            frmHome home = new frmHome();
            home.Show();
            this.Hide();
        }

        private void frmPrescriptions_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'finalDatabaseV1DataSet1.PRESCRIPTION' table. You can move, or remove it, as needed.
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
    }
}
