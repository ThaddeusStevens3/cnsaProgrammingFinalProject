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
            ApplicationMenu.Configure(this, mnuFile, mnuFileHome, mnuFileExit, mnuPatients, mnuPrescriptions, mnuRefills);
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

    }

    internal static class ApplicationMenu
    {
        public static void Configure(
            Form currentForm,
            ToolStripMenuItem fileMenu,
            ToolStripMenuItem homeItem,
            ToolStripMenuItem exitItem,
            ToolStripMenuItem patientsMenu,
            ToolStripMenuItem prescriptionsMenu,
            ToolStripMenuItem refillsMenu)
        {
            RegisterFormForHomeReturn(currentForm);
            fileMenu.DropDownItems.Clear();
            fileMenu.DropDownItems.Add(homeItem);
            fileMenu.DropDownItems.Add(exitItem);
            homeItem.Click += (sender, e) => ReturnHome(currentForm);
            exitItem.Click += (sender, e) => currentForm.Close();

            patientsMenu.DropDownItems.Clear();
            patientsMenu.DropDownItems.Add("View Patients", null, (sender, e) =>
                Navigate(currentForm, GetOrCreate(() => new frmPatients())));
            patientsMenu.DropDownItems.Add("Add Patient", null, (sender, e) =>
                OpenAddPatient(currentForm));
            patientsMenu.DropDownItems.Add("Edit Patient", null, (sender, e) =>
                Navigate(currentForm, GetOrCreate(() => new EditPatient())));

            prescriptionsMenu.DropDownItems.Clear();
            prescriptionsMenu.DropDownItems.Add("View Prescriptions", null, (sender, e) =>
                Navigate(currentForm, GetOrCreate(() => new frmPrescriptions())));
            prescriptionsMenu.DropDownItems.Add("Add Prescription", null, (sender, e) =>
                OpenAddPrescription(currentForm));

            refillsMenu.DropDownItems.Clear();
            refillsMenu.DropDownItems.Add("View Refills", null, (sender, e) =>
                Navigate(currentForm, GetOrCreate(() => new Form2())));
            refillsMenu.DropDownItems.Add("Add Refill", null, (sender, e) =>
                Navigate(currentForm, GetOrCreate(() => new AddRefill())));

            ToolStripMenuItem physiciansMenu = new ToolStripMenuItem("&Physicians");
            physiciansMenu.ForeColor = System.Drawing.Color.White;
            physiciansMenu.DropDownItems.Add("Add Physician", null, (sender, e) =>
                Navigate(currentForm, GetOrCreate(() => new frmPhys())));
            physiciansMenu.DropDownItems.Add("Edit Doctor", null, (sender, e) =>
                Navigate(currentForm, GetOrCreate(() => new EditDoctor())));
            patientsMenu.Owner.Items.Add(physiciansMenu);
        }

        public static void ReturnHome(Form currentForm)
        {
            frmHome home = GetHomeForm();
            if (!home.Visible)
            {
                home.Show();
            }

            home.Activate();
            if (currentForm != home)
            {
                currentForm.Hide();
            }
        }

        public static void RegisterFormForHomeReturn(Form currentForm)
        {
            if (currentForm is frmHome)
            {
                return;
            }

            currentForm.FormClosed += (sender, e) => ReturnHomeAfterClose();
        }

        private static void ReturnHomeAfterClose()
        {
            frmHome home = GetHomeForm();
            if (!home.Visible)
            {
                home.Show();
            }

            home.Activate();
        }

        private static frmHome GetHomeForm()
        {
            frmHome[] homeForms = Application.OpenForms.OfType<frmHome>().ToArray();
            frmHome home = homeForms.FirstOrDefault(form => form.Visible) ?? homeForms.FirstOrDefault();

            if (home == null)
            {
                return new frmHome();
            }

            foreach (frmHome otherHome in homeForms)
            {
                if (otherHome != home && otherHome.Visible)
                {
                    otherHome.Hide();
                }
            }

            return home;
        }

        private static T GetOrCreate<T>(Func<T> createForm) where T : Form
        {
            T existingForm = Application.OpenForms.OfType<T>().FirstOrDefault();
            return existingForm ?? createForm();
        }

        private static void Navigate(Form currentForm, Form destination)
        {
            if (destination == currentForm)
            {
                currentForm.Show();
                currentForm.Activate();
                return;
            }

            if (!destination.Visible)
            {
                destination.Show();
            }

            destination.Activate();
            currentForm.Hide();
        }

        private static void OpenAddPatient(Form currentForm)
        {
            frmPatients patientsForm = GetOrCreate(() => new frmPatients());
            if (!patientsForm.Visible)
            {
                patientsForm.Show();
            }

            if (!(currentForm is frmPatients) && !(currentForm is frmAddPatient))
            {
                currentForm.Hide();
            }

            frmAddPatient addForm = GetOrCreate(() => new frmAddPatient());
            if (!addForm.Visible)
            {
                addForm.Show(patientsForm);
            }
            else
            {
                addForm.Activate();
            }
        }

        private static void OpenAddPrescription(Form currentForm)
        {
            frmPrescriptions prescriptionsForm = GetOrCreate(() => new frmPrescriptions());
            if (!prescriptionsForm.Visible)
            {
                prescriptionsForm.Show();
            }

            if (!(currentForm is frmPrescriptions) && !(currentForm is addp))
            {
                currentForm.Hide();
            }

            addp addForm = GetOrCreate(() => new addp());
            if (!addForm.Visible)
            {
                addForm.Show(prescriptionsForm);
            }
            else
            {
                addForm.Activate();
            }
        }
    }
}
