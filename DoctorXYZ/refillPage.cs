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
    public partial class frmRefills : Form
    {
        public frmRefills()
        {
            InitializeComponent();
        }

        private void frmRefills_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'xYZINCDataSet12326.REFILLS' table. You can move, or remove it, as needed.
            this.rEFILLSTableAdapter.Fill(this.xYZINCDataSet12326.REFILLS);


        }

        private void btnHomePatient_Click(object sender, EventArgs e)
        {
            (new frmHome()).Show();
            this.Hide();
        }
    }
}
