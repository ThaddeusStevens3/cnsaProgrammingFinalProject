namespace DoctorXYZ
{
    partial class frmPatients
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
            System.Windows.Forms.Label lblTitlePatient;
            this.pnlHome = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pATIENTIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTFIRSTNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTLASTNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTMIDDLENAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dOBDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTCELLPHONEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTHOMEPHONEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTEMAIL1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTEMAIL2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTGENDERDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTACCOUNTBALANCEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iNSURANCEPROVIDERDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTCITYDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTSTATEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTSTREETDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTZIPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.finalDatabaseV1DataSet = new DoctorXYZ.FinalDatabaseV1DataSet();
            this.btnHomePatient = new System.Windows.Forms.Button();
            this.btnEditPatient = new System.Windows.Forms.Button();
            this.btnAddPatient = new System.Windows.Forms.Button();
            this.pATIENTBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.xYZINCDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.xYZINCDataSet = new DoctorXYZ.XYZINCDataSet();
            this.pATIENTBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pATIENTTableAdapter = new DoctorXYZ.XYZINCDataSetTableAdapters.PATIENTTableAdapter();
            this.pATIENTTableAdapter1 = new DoctorXYZ.FinalDatabaseV1DataSetTableAdapters.PATIENTTableAdapter();
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            lblTitlePatient = new System.Windows.Forms.Label();
            this.pnlHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.finalDatabaseV1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xYZINCDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xYZINCDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource)).BeginInit();
            this.mnuHome.SuspendLayout();
            this.SuspendLayout();
            lblTitlePatient.AutoSize = true;
            lblTitlePatient.BackColor = System.Drawing.Color.Transparent;
            lblTitlePatient.ForeColor = System.Drawing.SystemColors.ControlText;
            lblTitlePatient.Location = new System.Drawing.Point(353, 39);
            lblTitlePatient.Name = "lblTitlePatient";
            lblTitlePatient.Size = new System.Drawing.Size(45, 13);
            lblTitlePatient.TabIndex = 1;
            lblTitlePatient.Text = "Patients";
            lblTitlePatient.Click += new System.EventHandler(this.lblTitlePatient_Click);
            this.pnlHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.pnlHome.Controls.Add(this.mnuHome);
            this.pnlHome.Controls.Add(this.dataGridView1);
            this.pnlHome.Controls.Add(this.btnHomePatient);
            this.pnlHome.Controls.Add(this.btnEditPatient);
            this.pnlHome.Controls.Add(this.btnAddPatient);
            this.pnlHome.Controls.Add(lblTitlePatient);
            this.pnlHome.Location = new System.Drawing.Point(12, 12);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(776, 426);
            this.pnlHome.TabIndex = 2;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.pATIENTIDDataGridViewTextBoxColumn,
            this.pATIENTFIRSTNAMEDataGridViewTextBoxColumn,
            this.pATIENTLASTNAMEDataGridViewTextBoxColumn,
            this.pATIENTMIDDLENAMEDataGridViewTextBoxColumn,
            this.dOBDataGridViewTextBoxColumn,
            this.pATIENTCELLPHONEDataGridViewTextBoxColumn,
            this.pATIENTHOMEPHONEDataGridViewTextBoxColumn,
            this.pATIENTEMAIL1DataGridViewTextBoxColumn,
            this.pATIENTEMAIL2DataGridViewTextBoxColumn,
            this.pATIENTGENDERDataGridViewTextBoxColumn,
            this.pATIENTACCOUNTBALANCEDataGridViewTextBoxColumn,
            this.iNSURANCEPROVIDERDataGridViewTextBoxColumn,
            this.pATIENTCITYDataGridViewTextBoxColumn,
            this.pATIENTSTATEDataGridViewTextBoxColumn,
            this.pATIENTSTREETDataGridViewTextBoxColumn,
            this.pATIENTZIPDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.pATIENTBindingSource2;
            this.dataGridView1.Location = new System.Drawing.Point(50, 68);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(625, 291);
            this.dataGridView1.TabIndex = 13;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.pATIENTIDDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_ID";
            this.pATIENTIDDataGridViewTextBoxColumn.HeaderText = "PATIENT_ID";
            this.pATIENTIDDataGridViewTextBoxColumn.Name = "pATIENTIDDataGridViewTextBoxColumn";
            this.pATIENTFIRSTNAMEDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_FIRST_NAME";
            this.pATIENTFIRSTNAMEDataGridViewTextBoxColumn.HeaderText = "PATIENT_FIRST_NAME";
            this.pATIENTFIRSTNAMEDataGridViewTextBoxColumn.Name = "pATIENTFIRSTNAMEDataGridViewTextBoxColumn";
            this.pATIENTLASTNAMEDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_LAST_NAME";
            this.pATIENTLASTNAMEDataGridViewTextBoxColumn.HeaderText = "PATIENT_LAST_NAME";
            this.pATIENTLASTNAMEDataGridViewTextBoxColumn.Name = "pATIENTLASTNAMEDataGridViewTextBoxColumn";
            this.pATIENTMIDDLENAMEDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_MIDDLE_NAME";
            this.pATIENTMIDDLENAMEDataGridViewTextBoxColumn.HeaderText = "PATIENT_MIDDLE_NAME";
            this.pATIENTMIDDLENAMEDataGridViewTextBoxColumn.Name = "pATIENTMIDDLENAMEDataGridViewTextBoxColumn";
            this.dOBDataGridViewTextBoxColumn.DataPropertyName = "DOB";
            this.dOBDataGridViewTextBoxColumn.HeaderText = "DOB";
            this.dOBDataGridViewTextBoxColumn.Name = "dOBDataGridViewTextBoxColumn";
            this.pATIENTCELLPHONEDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_CELL_PHONE";
            this.pATIENTCELLPHONEDataGridViewTextBoxColumn.HeaderText = "PATIENT_CELL_PHONE";
            this.pATIENTCELLPHONEDataGridViewTextBoxColumn.Name = "pATIENTCELLPHONEDataGridViewTextBoxColumn";
            this.pATIENTHOMEPHONEDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_HOME_PHONE";
            this.pATIENTHOMEPHONEDataGridViewTextBoxColumn.HeaderText = "PATIENT_HOME_PHONE";
            this.pATIENTHOMEPHONEDataGridViewTextBoxColumn.Name = "pATIENTHOMEPHONEDataGridViewTextBoxColumn";
            this.pATIENTEMAIL1DataGridViewTextBoxColumn.DataPropertyName = "PATIENT_EMAIL1";
            this.pATIENTEMAIL1DataGridViewTextBoxColumn.HeaderText = "PATIENT_EMAIL1";
            this.pATIENTEMAIL1DataGridViewTextBoxColumn.Name = "pATIENTEMAIL1DataGridViewTextBoxColumn";
            this.pATIENTEMAIL2DataGridViewTextBoxColumn.DataPropertyName = "PATIENT_EMAIL2";
            this.pATIENTEMAIL2DataGridViewTextBoxColumn.HeaderText = "PATIENT_EMAIL2";
            this.pATIENTEMAIL2DataGridViewTextBoxColumn.Name = "pATIENTEMAIL2DataGridViewTextBoxColumn";
            this.pATIENTGENDERDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_GENDER";
            this.pATIENTGENDERDataGridViewTextBoxColumn.HeaderText = "PATIENT_GENDER";
            this.pATIENTGENDERDataGridViewTextBoxColumn.Name = "pATIENTGENDERDataGridViewTextBoxColumn";
            this.pATIENTACCOUNTBALANCEDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_ACCOUNT_BALANCE";
            this.pATIENTACCOUNTBALANCEDataGridViewTextBoxColumn.HeaderText = "PATIENT_ACCOUNT_BALANCE";
            this.pATIENTACCOUNTBALANCEDataGridViewTextBoxColumn.Name = "pATIENTACCOUNTBALANCEDataGridViewTextBoxColumn";
            this.iNSURANCEPROVIDERDataGridViewTextBoxColumn.DataPropertyName = "INSURANCE_PROVIDER";
            this.iNSURANCEPROVIDERDataGridViewTextBoxColumn.HeaderText = "INSURANCE_PROVIDER";
            this.iNSURANCEPROVIDERDataGridViewTextBoxColumn.Name = "iNSURANCEPROVIDERDataGridViewTextBoxColumn";
            this.pATIENTCITYDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_CITY";
            this.pATIENTCITYDataGridViewTextBoxColumn.HeaderText = "PATIENT_CITY";
            this.pATIENTCITYDataGridViewTextBoxColumn.Name = "pATIENTCITYDataGridViewTextBoxColumn";
            this.pATIENTSTATEDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_STATE";
            this.pATIENTSTATEDataGridViewTextBoxColumn.HeaderText = "PATIENT_STATE";
            this.pATIENTSTATEDataGridViewTextBoxColumn.Name = "pATIENTSTATEDataGridViewTextBoxColumn";
            this.pATIENTSTREETDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_STREET";
            this.pATIENTSTREETDataGridViewTextBoxColumn.HeaderText = "PATIENT_STREET";
            this.pATIENTSTREETDataGridViewTextBoxColumn.Name = "pATIENTSTREETDataGridViewTextBoxColumn";
            this.pATIENTZIPDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_ZIP";
            this.pATIENTZIPDataGridViewTextBoxColumn.HeaderText = "PATIENT_ZIP";
            this.pATIENTZIPDataGridViewTextBoxColumn.Name = "pATIENTZIPDataGridViewTextBoxColumn";
            this.pATIENTBindingSource2.DataMember = "PATIENT";
            this.pATIENTBindingSource2.DataSource = this.finalDatabaseV1DataSet;
            this.finalDatabaseV1DataSet.DataSetName = "FinalDatabaseV1DataSet";
            this.finalDatabaseV1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            this.btnHomePatient.Location = new System.Drawing.Point(684, 387);
            this.btnHomePatient.Name = "btnHomePatient";
            this.btnHomePatient.Size = new System.Drawing.Size(75, 23);
            this.btnHomePatient.TabIndex = 12;
            this.btnHomePatient.Text = "Home";
            this.btnHomePatient.UseVisualStyleBackColor = true;
            this.btnHomePatient.Click += new System.EventHandler(this.btnHomePatient_Click);
            this.btnEditPatient.Location = new System.Drawing.Point(141, 374);
            this.btnEditPatient.Name = "btnEditPatient";
            this.btnEditPatient.Size = new System.Drawing.Size(75, 49);
            this.btnEditPatient.TabIndex = 11;
            this.btnEditPatient.Text = "Edit Patient";
            this.btnEditPatient.UseVisualStyleBackColor = true;
            this.btnEditPatient.Click += new System.EventHandler(this.btnEditPatient_Click);
            this.btnAddPatient.Location = new System.Drawing.Point(50, 374);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(75, 49);
            this.btnAddPatient.TabIndex = 10;
            this.btnAddPatient.Text = "Add Patient";
            this.btnAddPatient.UseVisualStyleBackColor = true;
            this.btnAddPatient.Click += new System.EventHandler(this.btnAddPatient_Click);
            this.pATIENTBindingSource1.DataMember = "PATIENT";
            this.pATIENTBindingSource1.DataSource = this.xYZINCDataSetBindingSource;
            this.xYZINCDataSetBindingSource.DataSource = this.xYZINCDataSet;
            this.xYZINCDataSetBindingSource.Position = 0;
            this.xYZINCDataSet.DataSetName = "XYZINCDataSet";
            this.xYZINCDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            this.pATIENTBindingSource.DataMember = "PATIENT";
            this.pATIENTBindingSource.DataSource = this.xYZINCDataSet;
            this.pATIENTTableAdapter.ClearBeforeFill = true;
            this.pATIENTTableAdapter1.ClearBeforeFill = true;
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
            this.mnuFileExit.Size = new System.Drawing.Size(180, 22);
            this.mnuFileExit.Text = "&Exit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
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
            this.mnuFileHome.Name = "mnuFileHome";
            this.mnuFileHome.Size = new System.Drawing.Size(180, 22);
            this.mnuFileHome.Text = "&Home";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlHome);
            this.Name = "frmPatients";
            this.Text = "frmPatients";
            this.Load += new System.EventHandler(this.frmPatients_Load);
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.finalDatabaseV1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xYZINCDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xYZINCDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource)).EndInit();
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            this.ResumeLayout(false);

        }


        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.Button btnEditPatient;
        private System.Windows.Forms.Button btnAddPatient;
        private System.Windows.Forms.Button btnHomePatient;
        private System.Windows.Forms.DataGridView dataGridView1;
        private XYZINCDataSet xYZINCDataSet;
        private System.Windows.Forms.BindingSource pATIENTBindingSource;
        private XYZINCDataSetTableAdapters.PATIENTTableAdapter pATIENTTableAdapter;
        private System.Windows.Forms.BindingSource pATIENTBindingSource1;
        private System.Windows.Forms.BindingSource xYZINCDataSetBindingSource;
        private FinalDatabaseV1DataSet finalDatabaseV1DataSet;
        private System.Windows.Forms.BindingSource pATIENTBindingSource2;
        private FinalDatabaseV1DataSetTableAdapters.PATIENTTableAdapter pATIENTTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTFIRSTNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTLASTNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTMIDDLENAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dOBDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTCELLPHONEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTHOMEPHONEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTEMAIL1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTEMAIL2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTGENDERDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTACCOUNTBALANCEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iNSURANCEPROVIDERDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTCITYDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTSTATEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTSTREETDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTZIPDataGridViewTextBoxColumn;
        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
    }
}
