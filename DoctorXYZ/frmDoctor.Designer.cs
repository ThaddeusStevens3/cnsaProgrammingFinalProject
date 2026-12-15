namespace DoctorXYZ
{
    partial class frmDoctor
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label lblTitleDoctor;
            this.pnlHome = new System.Windows.Forms.Panel();
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.xYZINCFINALV3BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.xYZINCDataSet = new DoctorXYZ.XYZINCDataSet();
            this.btnHomePatient = new System.Windows.Forms.Button();
            this.btnEditDoctor = new System.Windows.Forms.Button();
            this.btnAddDoctor = new System.Windows.Forms.Button();
            this.dOCTORIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORFIRSTNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORLASTNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORMIDDLENAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOBDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORCELLPHONEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORHOMEPHONEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTOREMAIL1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTOREMAIL2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORSALARYDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORSPECIALTY1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORSPECIALTY2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORGENDERDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORCITYDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORSTATEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORSTREETDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOCTORZIPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblTitleDoctor = new System.Windows.Forms.Label();
            this.pnlHome.SuspendLayout();
            this.mnuHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xYZINCFINALV3BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xYZINCDataSet)).BeginInit();
            this.SuspendLayout();
            lblTitleDoctor.AutoSize = true;
            lblTitleDoctor.BackColor = System.Drawing.Color.Transparent;
            lblTitleDoctor.ForeColor = System.Drawing.SystemColors.ControlText;
            lblTitleDoctor.Location = new System.Drawing.Point(353, 39);
            lblTitleDoctor.Name = "lblTitleDoctor";
            lblTitleDoctor.Size = new System.Drawing.Size(44, 13);
            lblTitleDoctor.TabIndex = 1;
            lblTitleDoctor.Text = "Doctors";
            this.pnlHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.pnlHome.Controls.Add(this.mnuHome);
            this.pnlHome.Controls.Add(this.dataGridView1);
            this.pnlHome.Controls.Add(this.btnHomePatient);
            this.pnlHome.Controls.Add(this.btnEditDoctor);
            this.pnlHome.Controls.Add(this.btnAddDoctor);
            this.pnlHome.Controls.Add(lblTitleDoctor);
            this.pnlHome.Location = new System.Drawing.Point(12, 12);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(776, 426);
            this.pnlHome.TabIndex = 3;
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
            this.mnuHome.TabIndex = 14;
            this.mnuHome.Text = "menuStrip1";
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileExit,
            this.mnuFileHome});
            this.mnuFile.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(107, 22);
            this.mnuFileExit.Text = "&Exit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            this.mnuFileHome.Name = "mnuFileHome";
            this.mnuFileHome.Size = new System.Drawing.Size(107, 22);
            this.mnuFileHome.Text = "&Home";
            this.mnuPatients.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuPatients.Name = "mnuPatients";
            this.mnuPatients.Size = new System.Drawing.Size(61, 20);
            this.mnuPatients.Text = "&Patients";
            this.mnuPrescriptions.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuPrescriptions.Name = "mnuPrescriptions";
            this.mnuPrescriptions.Size = new System.Drawing.Size(87, 20);
            this.mnuPrescriptions.Text = "&Prescriptions";
            this.mnuRefills.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuRefills.Name = "mnuRefills";
            this.mnuRefills.Size = new System.Drawing.Size(50, 20);
            this.mnuRefills.Text = "&Refills";
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dOCTORIDDataGridViewTextBoxColumn,
            this.dOCTORFIRSTNAMEDataGridViewTextBoxColumn,
            this.dOCTORLASTNAMEDataGridViewTextBoxColumn,
            this.dOCTORMIDDLENAMEDataGridViewTextBoxColumn,
            this.dOBDataGridViewTextBoxColumn,
            this.dOCTORCELLPHONEDataGridViewTextBoxColumn,
            this.dOCTORHOMEPHONEDataGridViewTextBoxColumn,
            this.dOCTOREMAIL1DataGridViewTextBoxColumn,
            this.dOCTOREMAIL2DataGridViewTextBoxColumn,
            this.dOCTORSALARYDataGridViewTextBoxColumn,
            this.dOCTORSPECIALTY1DataGridViewTextBoxColumn,
            this.dOCTORSPECIALTY2DataGridViewTextBoxColumn,
            this.dOCTORGENDERDataGridViewTextBoxColumn,
            this.dOCTORCITYDataGridViewTextBoxColumn,
            this.dOCTORSTATEDataGridViewTextBoxColumn,
            this.dOCTORSTREETDataGridViewTextBoxColumn,
            this.dOCTORZIPDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.xYZINCFINALV3BindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(17, 61);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(741, 276);
            this.dataGridView1.TabIndex = 13;
            this.xYZINCFINALV3BindingSource.DataMember = "DOCTOR";
            this.xYZINCFINALV3BindingSource.DataSource = this.xYZINCDataSet;
            this.xYZINCDataSet.DataSetName = "XYZINCDataSet";
            this.xYZINCDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            this.btnHomePatient.Location = new System.Drawing.Point(683, 380);
            this.btnHomePatient.Name = "btnHomePatient";
            this.btnHomePatient.Size = new System.Drawing.Size(75, 23);
            this.btnHomePatient.TabIndex = 12;
            this.btnHomePatient.Text = "Home";
            this.btnHomePatient.UseVisualStyleBackColor = true;
            this.btnHomePatient.Click += new System.EventHandler(this.btnHomePatient_Click);
            this.btnEditDoctor.Location = new System.Drawing.Point(465, 354);
            this.btnEditDoctor.Name = "btnEditDoctor";
            this.btnEditDoctor.Size = new System.Drawing.Size(75, 49);
            this.btnEditDoctor.TabIndex = 11;
            this.btnEditDoctor.Text = "Edit Doctor";
            this.btnEditDoctor.UseVisualStyleBackColor = true;
            this.btnEditDoctor.Click += new System.EventHandler(this.btnEditDoctor_Click);
            this.btnAddDoctor.Location = new System.Drawing.Point(200, 354);
            this.btnAddDoctor.Name = "btnAddDoctor";
            this.btnAddDoctor.Size = new System.Drawing.Size(75, 49);
            this.btnAddDoctor.TabIndex = 10;
            this.btnAddDoctor.Text = "Add Doctor";
            this.btnAddDoctor.UseVisualStyleBackColor = true;
            this.btnAddDoctor.Click += new System.EventHandler(this.btnAddDoctor_Click);
            this.dOCTORIDDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_ID";
            this.dOCTORIDDataGridViewTextBoxColumn.HeaderText = "DOCTOR_ID";
            this.dOCTORIDDataGridViewTextBoxColumn.Name = "dOCTORIDDataGridViewTextBoxColumn";
            this.dOCTORFIRSTNAMEDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_FIRST_NAME";
            this.dOCTORFIRSTNAMEDataGridViewTextBoxColumn.HeaderText = "DOCTOR_FIRST_NAME";
            this.dOCTORFIRSTNAMEDataGridViewTextBoxColumn.Name = "dOCTORFIRSTNAMEDataGridViewTextBoxColumn";
            this.dOCTORLASTNAMEDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_LAST_NAME";
            this.dOCTORLASTNAMEDataGridViewTextBoxColumn.HeaderText = "DOCTOR_LAST_NAME";
            this.dOCTORLASTNAMEDataGridViewTextBoxColumn.Name = "dOCTORLASTNAMEDataGridViewTextBoxColumn";
            this.dOCTORMIDDLENAMEDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_MIDDLE_NAME";
            this.dOCTORMIDDLENAMEDataGridViewTextBoxColumn.HeaderText = "DOCTOR_MIDDLE_NAME";
            this.dOCTORMIDDLENAMEDataGridViewTextBoxColumn.Name = "dOCTORMIDDLENAMEDataGridViewTextBoxColumn";
            this.dOBDataGridViewTextBoxColumn.DataPropertyName = "DOB";
            this.dOBDataGridViewTextBoxColumn.HeaderText = "DOB";
            this.dOBDataGridViewTextBoxColumn.Name = "dOBDataGridViewTextBoxColumn";
            this.dOCTORCELLPHONEDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_CELL_PHONE";
            this.dOCTORCELLPHONEDataGridViewTextBoxColumn.HeaderText = "DOCTOR_CELL_PHONE";
            this.dOCTORCELLPHONEDataGridViewTextBoxColumn.Name = "dOCTORCELLPHONEDataGridViewTextBoxColumn";
            this.dOCTORHOMEPHONEDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_HOME_PHONE";
            this.dOCTORHOMEPHONEDataGridViewTextBoxColumn.HeaderText = "DOCTOR_HOME_PHONE";
            this.dOCTORHOMEPHONEDataGridViewTextBoxColumn.Name = "dOCTORHOMEPHONEDataGridViewTextBoxColumn";
            this.dOCTOREMAIL1DataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_EMAIL1";
            this.dOCTOREMAIL1DataGridViewTextBoxColumn.HeaderText = "DOCTOR_EMAIL1";
            this.dOCTOREMAIL1DataGridViewTextBoxColumn.Name = "dOCTOREMAIL1DataGridViewTextBoxColumn";
            this.dOCTOREMAIL2DataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_EMAIL2";
            this.dOCTOREMAIL2DataGridViewTextBoxColumn.HeaderText = "DOCTOR_EMAIL2";
            this.dOCTOREMAIL2DataGridViewTextBoxColumn.Name = "dOCTOREMAIL2DataGridViewTextBoxColumn";
            this.dOCTORSALARYDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_SALARY";
            this.dOCTORSALARYDataGridViewTextBoxColumn.HeaderText = "DOCTOR_SALARY";
            this.dOCTORSALARYDataGridViewTextBoxColumn.Name = "dOCTORSALARYDataGridViewTextBoxColumn";
            this.dOCTORSPECIALTY1DataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_SPECIALTY_1";
            this.dOCTORSPECIALTY1DataGridViewTextBoxColumn.HeaderText = "DOCTOR_SPECIALTY_1";
            this.dOCTORSPECIALTY1DataGridViewTextBoxColumn.Name = "dOCTORSPECIALTY1DataGridViewTextBoxColumn";
            this.dOCTORSPECIALTY2DataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_SPECIALTY_2";
            this.dOCTORSPECIALTY2DataGridViewTextBoxColumn.HeaderText = "DOCTOR_SPECIALTY_2";
            this.dOCTORSPECIALTY2DataGridViewTextBoxColumn.Name = "dOCTORSPECIALTY2DataGridViewTextBoxColumn";
            this.dOCTORGENDERDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_GENDER";
            this.dOCTORGENDERDataGridViewTextBoxColumn.HeaderText = "DOCTOR_GENDER";
            this.dOCTORGENDERDataGridViewTextBoxColumn.Name = "dOCTORGENDERDataGridViewTextBoxColumn";
            this.dOCTORCITYDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_CITY";
            this.dOCTORCITYDataGridViewTextBoxColumn.HeaderText = "DOCTOR_CITY";
            this.dOCTORCITYDataGridViewTextBoxColumn.Name = "dOCTORCITYDataGridViewTextBoxColumn";
            this.dOCTORSTATEDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_STATE";
            this.dOCTORSTATEDataGridViewTextBoxColumn.HeaderText = "DOCTOR_STATE";
            this.dOCTORSTATEDataGridViewTextBoxColumn.Name = "dOCTORSTATEDataGridViewTextBoxColumn";
            this.dOCTORSTREETDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_STREET";
            this.dOCTORSTREETDataGridViewTextBoxColumn.HeaderText = "DOCTOR_STREET";
            this.dOCTORSTREETDataGridViewTextBoxColumn.Name = "dOCTORSTREETDataGridViewTextBoxColumn";
            this.dOCTORZIPDataGridViewTextBoxColumn.DataPropertyName = "DOCTOR_ZIP";
            this.dOCTORZIPDataGridViewTextBoxColumn.HeaderText = "DOCTOR_ZIP";
            this.dOCTORZIPDataGridViewTextBoxColumn.Name = "dOCTORZIPDataGridViewTextBoxColumn";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlHome);
            this.Name = "frmDoctor";
            this.Text = "Doctors";
            this.Load += new System.EventHandler(this.frmDoctor_Load);
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xYZINCFINALV3BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xYZINCDataSet)).EndInit();
            this.ResumeLayout(false);

        }


        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.Button btnHomePatient;
        private System.Windows.Forms.Button btnEditDoctor;
        private System.Windows.Forms.Button btnAddDoctor;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource xYZINCFINALV3BindingSource;
        private XYZINCDataSet xYZINCDataSet;
        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORFIRSTNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORLASTNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORMIDDLENAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOBDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORCELLPHONEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORHOMEPHONEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTOREMAIL1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTOREMAIL2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORSALARYDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORSPECIALTY1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORSPECIALTY2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORGENDERDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORCITYDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORSTATEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORSTREETDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOCTORZIPDataGridViewTextBoxColumn;
    }
}
