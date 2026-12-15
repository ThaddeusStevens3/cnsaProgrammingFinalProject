namespace DoctorXYZ
{
    partial class Form2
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
            this.pnlHome = new System.Windows.Forms.Panel();
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            this.btnEditRefill = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnAddRefill = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblTitleRefills = new System.Windows.Forms.Label();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHome.SuspendLayout();
            this.mnuHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            this.pnlHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.pnlHome.Controls.Add(this.mnuHome);
            this.pnlHome.Controls.Add(this.dataGridView1);
            this.pnlHome.Controls.Add(this.btnEditRefill);
            this.pnlHome.Controls.Add(this.btnHome);
            this.pnlHome.Controls.Add(this.btnAddRefill);
            this.pnlHome.Controls.Add(this.lblTitleRefills);
            this.pnlHome.Location = new System.Drawing.Point(12, 12);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(776, 426);
            this.pnlHome.TabIndex = 4;
            this.pnlHome.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHome_Paint);
            this.mnuHome.BackColor = System.Drawing.Color.Indigo;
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
            this.mnuHome.Size = new System.Drawing.Size(776, 24);
            this.mnuHome.TabIndex = 17;
            this.mnuHome.Text = "menuStrip1";
            this.mnuHome.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.mnuHome_ItemClicked_3);
            this.mnuPatients.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuPatients.Name = "mnuPatients";
            this.mnuPatients.Size = new System.Drawing.Size(61, 20);
            this.mnuPatients.Text = "&Patients";
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem,
            this.mnuFileHome});
            this.mnuFile.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.exitToolStripMenuItem.Text = "&Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            this.mnuFileHome.Name = "mnuFileHome";
            this.mnuFileHome.Size = new System.Drawing.Size(107, 22);
            this.mnuFileHome.Text = "&Home";
            this.mnuPrescriptions.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuPrescriptions.Name = "mnuPrescriptions";
            this.mnuPrescriptions.Size = new System.Drawing.Size(87, 20);
            this.mnuPrescriptions.Text = "&Prescriptions";
            this.mnuRefills.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuRefills.Name = "mnuRefills";
            this.mnuRefills.Size = new System.Drawing.Size(50, 20);
            this.mnuRefills.Text = "&Refills";
            this.btnEditRefill.Location = new System.Drawing.Point(323, 372);
            this.btnEditRefill.Name = "btnEditRefill";
            this.btnEditRefill.Size = new System.Drawing.Size(130, 40);
            this.btnEditRefill.TabIndex = 12;
            this.btnEditRefill.Text = "Edit Refill";
            this.btnEditRefill.UseVisualStyleBackColor = true;
            this.btnEditRefill.Click += new System.EventHandler(this.btnEditRefill_Click);
            this.btnHome.Location = new System.Drawing.Point(566, 372);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(130, 40);
            this.btnHome.TabIndex = 16;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            this.btnAddRefill.Location = new System.Drawing.Point(80, 372);
            this.btnAddRefill.Name = "btnAddRefill";
            this.btnAddRefill.Size = new System.Drawing.Size(130, 40);
            this.btnAddRefill.TabIndex = 15;
            this.btnAddRefill.Text = "Add Refill";
            this.btnAddRefill.UseVisualStyleBackColor = true;
            this.btnAddRefill.Click += new System.EventHandler(this.button1_Click);
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(39, 68);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(698, 285);
            this.dataGridView1.TabIndex = 14;
            this.lblTitleRefills.AutoSize = true;
            this.lblTitleRefills.BackColor = System.Drawing.Color.Transparent;
            this.lblTitleRefills.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTitleRefills.Location = new System.Drawing.Point(353, 39);
            this.lblTitleRefills.Name = "lblTitleRefills";
            this.lblTitleRefills.Size = new System.Drawing.Size(35, 13);
            this.lblTitleRefills.TabIndex = 2;
            this.lblTitleRefills.Text = "Refills";
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(92, 22);
            this.mnuFileExit.Text = "&Exit";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlHome);
            this.Name = "Form2";
            this.Text = "frmRefills";
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }


        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblTitleRefills;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnAddRefill;
        private System.Windows.Forms.Button btnEditRefill;
        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
    }
}
