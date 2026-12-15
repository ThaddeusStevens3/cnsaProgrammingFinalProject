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
            VisibleChanged += Form2_VisibleChanged;
            ApplicationMenu.Configure(this, mnuFile, mnuFileHome, exitToolStripMenuItem, mnuPatients, mnuPrescriptions, mnuRefills);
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
            ApplicationMenu.ReturnHome(this);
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
            ApplicationMenu.ReturnHome(this);
        }

        private void btnEditRefill_Click(object sender, EventArgs e)
        {
            (new EditRefill()).Show();
            this.Hide();
        }
    }
}
