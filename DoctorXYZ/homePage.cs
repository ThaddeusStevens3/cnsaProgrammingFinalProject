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

     //   private void InitializeComponent()
      
    }
}
