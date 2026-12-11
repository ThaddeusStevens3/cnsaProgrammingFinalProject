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
            ApplicationMenu.RegisterFormForHomeReturn(this);
        }

        private void frmDoctor_Load(object sender, EventArgs e)
        {
            try
            {
                XYZINCDataSetTableAdapters.DOCTORTableAdapter doctorTableAdapter =
                    new XYZINCDataSetTableAdapters.DOCTORTableAdapter();
                doctorTableAdapter.Fill(xYZINCDataSet.DOCTOR);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error while loading doctors: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Could not load doctor records: " + ex.Message,
                    "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHomePatient_Click(object sender, EventArgs e)
        {
            ApplicationMenu.ReturnHome(this);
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
    }
}
