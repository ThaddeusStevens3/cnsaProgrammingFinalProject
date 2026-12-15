namespace DoctorXYZ
{
    partial class EditRefill
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            System.Windows.Forms.Label lblTitleAddRefill;
            this.pnlHome = new System.Windows.Forms.Panel();
            this.datePickupDate = new System.Windows.Forms.DateTimePicker();
            this.btnEditRefill = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblPickupIndividual = new System.Windows.Forms.Label();
            this.lblPickupLocation = new System.Windows.Forms.Label();
            this.lblPickupDate = new System.Windows.Forms.Label();
            this.lblRefillCost = new System.Windows.Forms.Label();
            this.lblPrescriptionID = new System.Windows.Forms.Label();
            this.lblRefillID = new System.Windows.Forms.Label();
            this.txtPickupIndividual = new System.Windows.Forms.TextBox();
            this.txtPickupLocation = new System.Windows.Forms.TextBox();
            this.txtRefillCost = new System.Windows.Forms.TextBox();
            this.txtPrescriptionID = new System.Windows.Forms.TextBox();
            this.txtRefillID = new System.Windows.Forms.TextBox();
            this.btnHomePatient = new System.Windows.Forms.Button();
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            lblTitleAddRefill = new System.Windows.Forms.Label();
            this.pnlHome.SuspendLayout();
            this.mnuHome.SuspendLayout();
            this.SuspendLayout();
            this.pnlHome.BackColor = System.Drawing.Color.White;
            this.pnlHome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pnlHome.Controls.Add(this.datePickupDate);
            this.pnlHome.Controls.Add(this.btnEditRefill);
            this.pnlHome.Controls.Add(this.btnSearch);
            this.pnlHome.Controls.Add(this.btnClear);
            this.pnlHome.Controls.Add(this.lblPickupIndividual);
            this.pnlHome.Controls.Add(this.lblPickupLocation);
            this.pnlHome.Controls.Add(this.lblPickupDate);
            this.pnlHome.Controls.Add(this.lblRefillCost);
            this.pnlHome.Controls.Add(this.lblPrescriptionID);
            this.pnlHome.Controls.Add(this.lblRefillID);
            this.pnlHome.Controls.Add(this.txtPickupIndividual);
            this.pnlHome.Controls.Add(this.txtPickupLocation);
            this.pnlHome.Controls.Add(this.txtRefillCost);
            this.pnlHome.Controls.Add(this.txtPrescriptionID);
            this.pnlHome.Controls.Add(this.txtRefillID);
            this.pnlHome.Controls.Add(this.btnHomePatient);
            this.pnlHome.Controls.Add(lblTitleAddRefill);
            this.pnlHome.Location = new System.Drawing.Point(24, 84);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(752, 382);
            this.pnlHome.TabIndex = 4;
            this.datePickupDate.Location = new System.Drawing.Point(230, 195);
            this.datePickupDate.Name = "datePickupDate";
            this.datePickupDate.Size = new System.Drawing.Size(242, 25);
            this.datePickupDate.TabIndex = 27;
            this.btnEditRefill.BackColor = System.Drawing.Color.Indigo;
            this.btnEditRefill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditRefill.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditRefill.ForeColor = System.Drawing.Color.White;
            this.btnEditRefill.Location = new System.Drawing.Point(230, 340);
            this.btnEditRefill.Name = "btnEditRefill";
            this.btnEditRefill.Size = new System.Drawing.Size(105, 32);
            this.btnEditRefill.TabIndex = 26;
            this.btnEditRefill.Text = "Save Changes";
            this.btnEditRefill.UseVisualStyleBackColor = false;
            this.btnEditRefill.Click += new System.EventHandler(this.btnEditRefill_Click);
            this.btnSearch.BackColor = System.Drawing.Color.Indigo;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(488, 55);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 27);
            this.btnSearch.TabIndex = 28;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.Indigo;
            this.btnClear.Location = new System.Drawing.Point(350, 340);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 32);
            this.btnClear.TabIndex = 29;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.lblPickupIndividual.AutoSize = true;
            this.lblPickupIndividual.Location = new System.Drawing.Point(94, 291);
            this.lblPickupIndividual.Name = "lblPickupIndividual";
            this.lblPickupIndividual.Size = new System.Drawing.Size(91, 13);
            this.lblPickupIndividual.TabIndex = 24;
            this.lblPickupIndividual.Text = "Pickup Individual";
            this.lblPickupLocation.AutoSize = true;
            this.lblPickupLocation.Location = new System.Drawing.Point(94, 245);
            this.lblPickupLocation.Name = "lblPickupLocation";
            this.lblPickupLocation.Size = new System.Drawing.Size(84, 13);
            this.lblPickupLocation.TabIndex = 23;
            this.lblPickupLocation.Text = "Pickup Location";
            this.lblPickupDate.AutoSize = true;
            this.lblPickupDate.Location = new System.Drawing.Point(94, 199);
            this.lblPickupDate.Name = "lblPickupDate";
            this.lblPickupDate.Size = new System.Drawing.Size(66, 13);
            this.lblPickupDate.TabIndex = 22;
            this.lblPickupDate.Text = "Pickup Date";
            this.lblRefillCost.AutoSize = true;
            this.lblRefillCost.Location = new System.Drawing.Point(94, 153);
            this.lblRefillCost.Name = "lblRefillCost";
            this.lblRefillCost.Size = new System.Drawing.Size(54, 13);
            this.lblRefillCost.TabIndex = 21;
            this.lblRefillCost.Text = "Refill Cost";
            this.lblPrescriptionID.AutoSize = true;
            this.lblPrescriptionID.Location = new System.Drawing.Point(94, 107);
            this.lblPrescriptionID.Name = "lblPrescriptionID";
            this.lblPrescriptionID.Size = new System.Drawing.Size(76, 13);
            this.lblPrescriptionID.TabIndex = 20;
            this.lblPrescriptionID.Text = "Prescription ID";
            this.lblRefillID.AutoSize = true;
            this.lblRefillID.Location = new System.Drawing.Point(94, 61);
            this.lblRefillID.Name = "lblRefillID";
            this.lblRefillID.Size = new System.Drawing.Size(44, 13);
            this.lblRefillID.TabIndex = 19;
            this.lblRefillID.Text = "Refill ID";
            this.txtPickupIndividual.Location = new System.Drawing.Point(230, 287);
            this.txtPickupIndividual.Name = "txtPickupIndividual";
            this.txtPickupIndividual.Size = new System.Drawing.Size(242, 25);
            this.txtPickupIndividual.TabIndex = 18;
            this.txtPickupLocation.Location = new System.Drawing.Point(230, 241);
            this.txtPickupLocation.Name = "txtPickupLocation";
            this.txtPickupLocation.Size = new System.Drawing.Size(242, 25);
            this.txtPickupLocation.TabIndex = 17;
            this.txtRefillCost.Location = new System.Drawing.Point(230, 149);
            this.txtRefillCost.Name = "txtRefillCost";
            this.txtRefillCost.Size = new System.Drawing.Size(242, 25);
            this.txtRefillCost.TabIndex = 15;
            this.txtPrescriptionID.Location = new System.Drawing.Point(230, 103);
            this.txtPrescriptionID.Name = "txtPrescriptionID";
            this.txtPrescriptionID.Size = new System.Drawing.Size(242, 25);
            this.txtPrescriptionID.TabIndex = 14;
            this.txtRefillID.Location = new System.Drawing.Point(230, 57);
            this.txtRefillID.Name = "txtRefillID";
            this.txtRefillID.Size = new System.Drawing.Size(242, 25);
            this.txtRefillID.TabIndex = 13;
            this.btnHomePatient.Location = new System.Drawing.Point(650, 337);
            this.btnHomePatient.Name = "btnHomePatient";
            this.btnHomePatient.Size = new System.Drawing.Size(75, 27);
            this.btnHomePatient.TabIndex = 12;
            this.btnHomePatient.Text = "Home";
            this.btnHomePatient.UseVisualStyleBackColor = true;
            this.btnHomePatient.Click += new System.EventHandler(this.btnHomePatient_Click);
            lblTitleAddRefill.AutoSize = true;
            lblTitleAddRefill.BackColor = System.Drawing.Color.Transparent;
            lblTitleAddRefill.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitleAddRefill.ForeColor = System.Drawing.Color.Indigo;
            lblTitleAddRefill.Location = new System.Drawing.Point(305, 18);
            lblTitleAddRefill.Name = "lblTitleAddRefill";
            lblTitleAddRefill.Size = new System.Drawing.Size(126, 32);
            lblTitleAddRefill.TabIndex = 1;
            lblTitleAddRefill.Text = "Edit Refill";
            lblTitleAddRefill.Click += new System.EventHandler(this.lblTitleAddRefill_Click);
            this.mnuHome.BackColor = System.Drawing.Color.Indigo;
            this.mnuHome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mnuHome.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuPatients,
            this.mnuPrescriptions,
            this.mnuRefills});
            System.Windows.Forms.ToolStripMenuItem mnuPhysicians = new System.Windows.Forms.ToolStripMenuItem("&Physicians");
            mnuPhysicians.Name = "mnuPhysicians";
            mnuPhysicians.ForeColor = System.Drawing.Color.White;
            mnuPhysicians.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                new System.Windows.Forms.ToolStripMenuItem("View Doctors", null, this.mnuNavigation_Click) { Name = "viewDoctorsToolStripMenuItem" },
                new System.Windows.Forms.ToolStripMenuItem("Add Physician", null, this.mnuNavigation_Click) { Name = "addPhysicianToolStripMenuItem" },
                new System.Windows.Forms.ToolStripMenuItem("Edit Doctor", null, this.mnuNavigation_Click) { Name = "editDoctorToolStripMenuItem" }});
            this.mnuPatients.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                new System.Windows.Forms.ToolStripMenuItem("View Patients", null, this.mnuNavigation_Click) { Name = "viewPatientsToolStripMenuItem" },
                new System.Windows.Forms.ToolStripMenuItem("Add Patient", null, this.mnuNavigation_Click) { Name = "addPatientToolStripMenuItem" },
                new System.Windows.Forms.ToolStripMenuItem("Edit Patient", null, this.mnuNavigation_Click) { Name = "editPatientToolStripMenuItem" }});
            this.mnuPrescriptions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                new System.Windows.Forms.ToolStripMenuItem("View Prescriptions", null, this.mnuNavigation_Click) { Name = "viewPrescriptionsToolStripMenuItem" },
                new System.Windows.Forms.ToolStripMenuItem("Add Prescription", null, this.mnuNavigation_Click) { Name = "addPrescriptionToolStripMenuItem" }});
            this.mnuRefills.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                new System.Windows.Forms.ToolStripMenuItem("View Refills", null, this.mnuNavigation_Click) { Name = "viewRefillsToolStripMenuItem" },
                new System.Windows.Forms.ToolStripMenuItem("Add Refill", null, this.mnuNavigation_Click) { Name = "addRefillToolStripMenuItem" }});
            this.mnuHome.Items.Add(mnuPhysicians);
            this.mnuFileHome.Click += new System.EventHandler(this.mnuFileHome_Click);
            this.mnuHome.Location = new System.Drawing.Point(0, 0);
            this.mnuHome.Name = "mnuHome";
            this.mnuHome.Size = new System.Drawing.Size(800, 24);
            this.mnuHome.TabIndex = 2;
            this.mnuHome.Text = "Navigation menu";
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileHome,
            this.mnuFileExit});
            this.mnuFile.ForeColor = System.Drawing.Color.White;
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            this.mnuFileHome.Name = "mnuFileHome";
            this.mnuFileHome.Size = new System.Drawing.Size(107, 22);
            this.mnuFileHome.Text = "&Home";
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(107, 22);
            this.mnuFileExit.Text = "E&xit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            this.mnuPatients.ForeColor = System.Drawing.Color.White;
            this.mnuPatients.Name = "mnuPatients";
            this.mnuPatients.Size = new System.Drawing.Size(61, 20);
            this.mnuPatients.Text = "&Patients";
            this.mnuPrescriptions.ForeColor = System.Drawing.Color.White;
            this.mnuPrescriptions.Name = "mnuPrescriptions";
            this.mnuPrescriptions.Size = new System.Drawing.Size(87, 20);
            this.mnuPrescriptions.Text = "&Prescriptions";
            this.mnuRefills.ForeColor = System.Drawing.Color.White;
            this.mnuRefills.Name = "mnuRefills";
            this.mnuRefills.Size = new System.Drawing.Size(50, 20);
            this.mnuRefills.Text = "&Refills";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.ClientSize = new System.Drawing.Size(800, 490);
            this.AcceptButton = this.btnSearch;
            this.Controls.Add(this.mnuHome);
            this.Controls.Add(this.pnlHome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.mnuHome;
            this.MaximizeBox = false;
            this.Name = "EditRefill";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Refill";
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.DateTimePicker datePickupDate;
        private System.Windows.Forms.Button btnEditRefill;
        private System.Windows.Forms.Label lblPickupIndividual;
        private System.Windows.Forms.Label lblPickupLocation;
        private System.Windows.Forms.Label lblPickupDate;
        private System.Windows.Forms.Label lblRefillCost;
        private System.Windows.Forms.Label lblPrescriptionID;
        private System.Windows.Forms.Label lblRefillID;
        private System.Windows.Forms.TextBox txtPickupIndividual;
        private System.Windows.Forms.TextBox txtPickupLocation;
        private System.Windows.Forms.TextBox txtRefillCost;
        private System.Windows.Forms.TextBox txtPrescriptionID;
        private System.Windows.Forms.TextBox txtRefillID;
        private System.Windows.Forms.Button btnHomePatient;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
    }
}
