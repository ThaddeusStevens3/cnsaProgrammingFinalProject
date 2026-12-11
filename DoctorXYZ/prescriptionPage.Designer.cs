namespace DoctorXYZ
{
    partial class frmPrescriptions
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHome = new System.Windows.Forms.Panel();
            this.btnEditPrescription = new System.Windows.Forms.Button();
            this.btnAddPrescription = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pRESCRIPTIONIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pRESCRIPTIONNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cONSUMPTIONMETHODDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rEFILLNUMBERDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pRESCRIPTIONDATEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cOSTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cAPSULECOUNTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mgPERCAPSULEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pRESCRIPTIONBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.finalDatabaseV1DataSet1 = new DoctorXYZ.FinalDatabaseV1DataSet1();
            this.lblTitlePrescription = new System.Windows.Forms.Label();
            this.finalDatabaseV1DataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.finalDatabaseV1DataSet = new DoctorXYZ.FinalDatabaseV1DataSet();
            this.pRESCRIPTIONTableAdapter = new DoctorXYZ.FinalDatabaseV1DataSet1TableAdapters.PRESCRIPTIONTableAdapter();
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRESCRIPTIONBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.finalDatabaseV1DataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.finalDatabaseV1DataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.finalDatabaseV1DataSet)).BeginInit();
            this.mnuHome.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHome
            // 
            this.pnlHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.pnlHome.Controls.Add(this.mnuHome);
            this.pnlHome.Controls.Add(this.btnEditPrescription);
            this.pnlHome.Controls.Add(this.btnAddPrescription);
            this.pnlHome.Controls.Add(this.btnHome);
            this.pnlHome.Controls.Add(this.dataGridView1);
            this.pnlHome.Controls.Add(this.lblTitlePrescription);
            this.pnlHome.Location = new System.Drawing.Point(12, 12);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(776, 426);
            this.pnlHome.TabIndex = 3;
            // 
            // btnEditPrescription
            // 
            this.btnEditPrescription.Location = new System.Drawing.Point(476, 369);
            this.btnEditPrescription.Name = "btnEditPrescription";
            this.btnEditPrescription.Size = new System.Drawing.Size(75, 49);
            this.btnEditPrescription.TabIndex = 19;
            this.btnEditPrescription.Text = "Edit Prescription";
            this.btnEditPrescription.UseVisualStyleBackColor = true;
            // 
            // btnAddPrescription
            // 
            this.btnAddPrescription.Location = new System.Drawing.Point(124, 372);
            this.btnAddPrescription.Name = "btnAddPrescription";
            this.btnAddPrescription.Size = new System.Drawing.Size(75, 42);
            this.btnAddPrescription.TabIndex = 18;
            this.btnAddPrescription.Text = "Add Prescription";
            this.btnAddPrescription.UseVisualStyleBackColor = true;
            this.btnAddPrescription.Click += new System.EventHandler(this.btnAddPrescription_Click);
            // 
            // btnHome
            // 
            this.btnHome.Location = new System.Drawing.Point(682, 382);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(75, 23);
            this.btnHome.TabIndex = 17;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.pRESCRIPTIONIDDataGridViewTextBoxColumn,
            this.pATIENTIDDataGridViewTextBoxColumn,
            this.pRESCRIPTIONNAMEDataGridViewTextBoxColumn,
            this.cONSUMPTIONMETHODDataGridViewTextBoxColumn,
            this.rEFILLNUMBERDataGridViewTextBoxColumn,
            this.pRESCRIPTIONDATEDataGridViewTextBoxColumn,
            this.cOSTDataGridViewTextBoxColumn,
            this.cAPSULECOUNTDataGridViewTextBoxColumn,
            this.mgPERCAPSULEDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.pRESCRIPTIONBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(39, 88);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(674, 263);
            this.dataGridView1.TabIndex = 14;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // pRESCRIPTIONIDDataGridViewTextBoxColumn
            // 
            this.pRESCRIPTIONIDDataGridViewTextBoxColumn.DataPropertyName = "PRESCRIPTION_ID";
            this.pRESCRIPTIONIDDataGridViewTextBoxColumn.HeaderText = "PRESCRIPTION_ID";
            this.pRESCRIPTIONIDDataGridViewTextBoxColumn.Name = "pRESCRIPTIONIDDataGridViewTextBoxColumn";
            // 
            // pATIENTIDDataGridViewTextBoxColumn
            // 
            this.pATIENTIDDataGridViewTextBoxColumn.DataPropertyName = "PATIENT_ID";
            this.pATIENTIDDataGridViewTextBoxColumn.HeaderText = "PATIENT_ID";
            this.pATIENTIDDataGridViewTextBoxColumn.Name = "pATIENTIDDataGridViewTextBoxColumn";
            // 
            // pRESCRIPTIONNAMEDataGridViewTextBoxColumn
            // 
            this.pRESCRIPTIONNAMEDataGridViewTextBoxColumn.DataPropertyName = "PRESCRIPTION_NAME";
            this.pRESCRIPTIONNAMEDataGridViewTextBoxColumn.HeaderText = "PRESCRIPTION_NAME";
            this.pRESCRIPTIONNAMEDataGridViewTextBoxColumn.Name = "pRESCRIPTIONNAMEDataGridViewTextBoxColumn";
            // 
            // cONSUMPTIONMETHODDataGridViewTextBoxColumn
            // 
            this.cONSUMPTIONMETHODDataGridViewTextBoxColumn.DataPropertyName = "CONSUMPTION_METHOD";
            this.cONSUMPTIONMETHODDataGridViewTextBoxColumn.HeaderText = "CONSUMPTION_METHOD";
            this.cONSUMPTIONMETHODDataGridViewTextBoxColumn.Name = "cONSUMPTIONMETHODDataGridViewTextBoxColumn";
            // 
            // rEFILLNUMBERDataGridViewTextBoxColumn
            // 
            this.rEFILLNUMBERDataGridViewTextBoxColumn.DataPropertyName = "REFILL_NUMBER";
            this.rEFILLNUMBERDataGridViewTextBoxColumn.HeaderText = "REFILL_NUMBER";
            this.rEFILLNUMBERDataGridViewTextBoxColumn.Name = "rEFILLNUMBERDataGridViewTextBoxColumn";
            // 
            // pRESCRIPTIONDATEDataGridViewTextBoxColumn
            // 
            this.pRESCRIPTIONDATEDataGridViewTextBoxColumn.DataPropertyName = "PRESCRIPTION_DATE";
            this.pRESCRIPTIONDATEDataGridViewTextBoxColumn.HeaderText = "PRESCRIPTION_DATE";
            this.pRESCRIPTIONDATEDataGridViewTextBoxColumn.Name = "pRESCRIPTIONDATEDataGridViewTextBoxColumn";
            // 
            // cOSTDataGridViewTextBoxColumn
            // 
            this.cOSTDataGridViewTextBoxColumn.DataPropertyName = "COST";
            this.cOSTDataGridViewTextBoxColumn.HeaderText = "COST";
            this.cOSTDataGridViewTextBoxColumn.Name = "cOSTDataGridViewTextBoxColumn";
            // 
            // cAPSULECOUNTDataGridViewTextBoxColumn
            // 
            this.cAPSULECOUNTDataGridViewTextBoxColumn.DataPropertyName = "CAPSULE_COUNT";
            this.cAPSULECOUNTDataGridViewTextBoxColumn.HeaderText = "CAPSULE_COUNT";
            this.cAPSULECOUNTDataGridViewTextBoxColumn.Name = "cAPSULECOUNTDataGridViewTextBoxColumn";
            // 
            // mgPERCAPSULEDataGridViewTextBoxColumn
            // 
            this.mgPERCAPSULEDataGridViewTextBoxColumn.DataPropertyName = "mg_PER_CAPSULE";
            this.mgPERCAPSULEDataGridViewTextBoxColumn.HeaderText = "mg_PER_CAPSULE";
            this.mgPERCAPSULEDataGridViewTextBoxColumn.Name = "mgPERCAPSULEDataGridViewTextBoxColumn";
            // 
            // pRESCRIPTIONBindingSource
            // 
            this.pRESCRIPTIONBindingSource.DataMember = "PRESCRIPTION";
            this.pRESCRIPTIONBindingSource.DataSource = this.finalDatabaseV1DataSet1;
            // 
            // finalDatabaseV1DataSet1
            // 
            this.finalDatabaseV1DataSet1.DataSetName = "FinalDatabaseV1DataSet1";
            this.finalDatabaseV1DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lblTitlePrescription
            // 
            this.lblTitlePrescription.AutoSize = true;
            this.lblTitlePrescription.BackColor = System.Drawing.Color.Transparent;
            this.lblTitlePrescription.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTitlePrescription.Location = new System.Drawing.Point(356, 52);
            this.lblTitlePrescription.Name = "lblTitlePrescription";
            this.lblTitlePrescription.Size = new System.Drawing.Size(67, 13);
            this.lblTitlePrescription.TabIndex = 2;
            this.lblTitlePrescription.Text = "Prescriptions";
            // 
            // finalDatabaseV1DataSetBindingSource
            // 
            this.finalDatabaseV1DataSetBindingSource.DataSource = this.finalDatabaseV1DataSet;
            this.finalDatabaseV1DataSetBindingSource.Position = 0;
            // 
            // finalDatabaseV1DataSet
            // 
            this.finalDatabaseV1DataSet.DataSetName = "FinalDatabaseV1DataSet";
            this.finalDatabaseV1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pRESCRIPTIONTableAdapter
            // 
            this.pRESCRIPTIONTableAdapter.ClearBeforeFill = true;
            // 
            // mnuHome
            // 
            this.mnuHome.BackColor = System.Drawing.Color.Indigo;
            this.mnuHome.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuPatients,
            this.mnuPrescriptions,
            this.mnuRefills});
            this.mnuHome.Location = new System.Drawing.Point(0, 0);
            this.mnuHome.Name = "mnuHome";
            this.mnuHome.Size = new System.Drawing.Size(776, 24);
            this.mnuHome.TabIndex = 20;
            this.mnuHome.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileExit,
            this.mnuFileHome});
            this.mnuFile.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            // 
            // mnuFileExit
            // 
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(180, 22);
            this.mnuFileExit.Text = "&Exit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            // 
            // mnuPatients
            // 
            this.mnuPatients.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuPatients.Name = "mnuPatients";
            this.mnuPatients.Size = new System.Drawing.Size(61, 20);
            this.mnuPatients.Text = "&Patients";
            // 
            // mnuPrescriptions
            // 
            this.mnuPrescriptions.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuPrescriptions.Name = "mnuPrescriptions";
            this.mnuPrescriptions.Size = new System.Drawing.Size(87, 20);
            this.mnuPrescriptions.Text = "&Prescriptions";
            // 
            // mnuRefills
            // 
            this.mnuRefills.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuRefills.Name = "mnuRefills";
            this.mnuRefills.Size = new System.Drawing.Size(50, 20);
            this.mnuRefills.Text = "&Refills";
            // 
            // mnuFileHome
            // 
            this.mnuFileHome.Name = "mnuFileHome";
            this.mnuFileHome.Size = new System.Drawing.Size(180, 22);
            this.mnuFileHome.Text = "&Home";
            // 
            // frmPrescriptions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlHome);
            this.Name = "frmPrescriptions";
            this.Text = "frmPrescriptions";
            this.Load += new System.EventHandler(this.frmPrescriptions_Load);
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRESCRIPTIONBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.finalDatabaseV1DataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.finalDatabaseV1DataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.finalDatabaseV1DataSet)).EndInit();
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.Label lblTitlePrescription;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource finalDatabaseV1DataSetBindingSource;
        private FinalDatabaseV1DataSet finalDatabaseV1DataSet;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnAddPrescription;
        private System.Windows.Forms.Button btnEditPrescription;
        private FinalDatabaseV1DataSet1 finalDatabaseV1DataSet1;
        private System.Windows.Forms.BindingSource pRESCRIPTIONBindingSource;
        private FinalDatabaseV1DataSet1TableAdapters.PRESCRIPTIONTableAdapter pRESCRIPTIONTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn pRESCRIPTIONIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pATIENTIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pRESCRIPTIONNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cONSUMPTIONMETHODDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rEFILLNUMBERDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pRESCRIPTIONDATEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cOSTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cAPSULECOUNTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mgPERCAPSULEDataGridViewTextBoxColumn;
        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
    }
}