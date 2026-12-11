namespace DoctorXYZ
{
    partial class addp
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.mnuContext = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContextExit = new System.Windows.Forms.ToolStripMenuItem();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbConsumptionMethod = new System.Windows.Forms.ComboBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.txtMgPerCapsule = new System.Windows.Forms.TextBox();
            this.dtpPrescriptionDate = new System.Windows.Forms.DateTimePicker();
            this.txtCapsuleCount = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.txtRefillNumber = new System.Windows.Forms.TextBox();
            this.txtPrescriptionName = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtPrescriptionID = new System.Windows.Forms.TextBox();
            this.lblMgPerCapsule = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            this.mnuContext.SuspendLayout();
            this.mnuHome.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.ContextMenuStrip = this.mnuContext;
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbConsumptionMethod);
            this.groupBox1.Controls.Add(this.btnadd);
            this.groupBox1.Controls.Add(this.txtMgPerCapsule);
            this.groupBox1.Controls.Add(this.dtpPrescriptionDate);
            this.groupBox1.Controls.Add(this.txtCapsuleCount);
            this.groupBox1.Controls.Add(this.txtCost);
            this.groupBox1.Controls.Add(this.txtRefillNumber);
            this.groupBox1.Controls.Add(this.txtPrescriptionName);
            this.groupBox1.Controls.Add(this.txtPatientID);
            this.groupBox1.Controls.Add(this.txtPrescriptionID);
            this.groupBox1.Controls.Add(this.lblMgPerCapsule);
            this.groupBox1.Controls.Add(this.btnCancel);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.groupBox1.Location = new System.Drawing.Point(24, 82);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(752, 425);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Prescription details";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ContextMenuStrip = this.mnuContext;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label8.Location = new System.Drawing.Point(30, 238);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 15);
            this.label8.TabIndex = 18;
            this.label8.Text = "Prescription date";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // mnuContext
            // 
            this.mnuContext.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuContextExit});
            this.mnuContext.Name = "mnuContext";
            this.mnuContext.Size = new System.Drawing.Size(93, 26);
            // 
            // mnuContextExit
            // 
            this.mnuContextExit.Name = "mnuContextExit";
            this.mnuContextExit.Size = new System.Drawing.Size(92, 22);
            this.mnuContextExit.Text = "Exit";
            this.mnuContextExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ContextMenuStrip = this.mnuContext;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label7.Location = new System.Drawing.Point(385, 102);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 15);
            this.label7.TabIndex = 17;
            this.label7.Text = "Intake method";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ContextMenuStrip = this.mnuContext;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label6.Location = new System.Drawing.Point(385, 238);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 15);
            this.label6.TabIndex = 16;
            this.label6.Text = "Capsule count";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ContextMenuStrip = this.mnuContext;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label5.Location = new System.Drawing.Point(30, 102);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 15);
            this.label5.TabIndex = 15;
            this.label5.Text = "Prescription name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ContextMenuStrip = this.mnuContext;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label4.Location = new System.Drawing.Point(385, 170);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 15);
            this.label4.TabIndex = 14;
            this.label4.Text = "Cost";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ContextMenuStrip = this.mnuContext;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label3.Location = new System.Drawing.Point(385, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "Patient ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ContextMenuStrip = this.mnuContext;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label2.Location = new System.Drawing.Point(30, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "Refill number";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ContextMenuStrip = this.mnuContext;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.label1.Location = new System.Drawing.Point(30, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 15);
            this.label1.TabIndex = 11;
            this.label1.Text = "Prescription ID";
            // 
            // cmbConsumptionMethod
            // 
            this.cmbConsumptionMethod.ContextMenuStrip = this.mnuContext;
            this.cmbConsumptionMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConsumptionMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbConsumptionMethod.FormattingEnabled = true;
            this.cmbConsumptionMethod.Items.AddRange(new object[] {
            "Oral",
            "Inhalation",
            "Injection",
            "Sublingual",
            "Topical",
            "Nasal",
            "Rectal",
            "Vaginal"});
            this.cmbConsumptionMethod.Location = new System.Drawing.Point(385, 123);
            this.cmbConsumptionMethod.Name = "cmbConsumptionMethod";
            this.cmbConsumptionMethod.Size = new System.Drawing.Size(310, 25);
            this.cmbConsumptionMethod.TabIndex = 3;
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.Indigo;
            this.btnadd.ContextMenuStrip = this.mnuContext;
            this.btnadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnadd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnadd.ForeColor = System.Drawing.Color.White;
            this.btnadd.Location = new System.Drawing.Point(515, 372);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(120, 34);
            this.btnadd.TabIndex = 9;
            this.btnadd.Text = "Add prescription";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // txtMgPerCapsule
            // 
            this.txtMgPerCapsule.ContextMenuStrip = this.mnuContext;
            this.txtMgPerCapsule.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMgPerCapsule.Location = new System.Drawing.Point(385, 327);
            this.txtMgPerCapsule.Name = "txtMgPerCapsule";
            this.txtMgPerCapsule.Size = new System.Drawing.Size(310, 25);
            this.txtMgPerCapsule.TabIndex = 8;
            // 
            // dtpPrescriptionDate
            // 
            this.dtpPrescriptionDate.ContextMenuStrip = this.mnuContext;
            this.dtpPrescriptionDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpPrescriptionDate.Location = new System.Drawing.Point(30, 259);
            this.dtpPrescriptionDate.Name = "dtpPrescriptionDate";
            this.dtpPrescriptionDate.Size = new System.Drawing.Size(310, 25);
            this.dtpPrescriptionDate.TabIndex = 6;
            // 
            // txtCapsuleCount
            // 
            this.txtCapsuleCount.ContextMenuStrip = this.mnuContext;
            this.txtCapsuleCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCapsuleCount.Location = new System.Drawing.Point(385, 259);
            this.txtCapsuleCount.Name = "txtCapsuleCount";
            this.txtCapsuleCount.Size = new System.Drawing.Size(310, 25);
            this.txtCapsuleCount.TabIndex = 7;
            // 
            // txtCost
            // 
            this.txtCost.ContextMenuStrip = this.mnuContext;
            this.txtCost.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCost.Location = new System.Drawing.Point(385, 191);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(310, 25);
            this.txtCost.TabIndex = 5;
            // 
            // txtRefillNumber
            // 
            this.txtRefillNumber.ContextMenuStrip = this.mnuContext;
            this.txtRefillNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRefillNumber.Location = new System.Drawing.Point(30, 191);
            this.txtRefillNumber.Name = "txtRefillNumber";
            this.txtRefillNumber.Size = new System.Drawing.Size(310, 25);
            this.txtRefillNumber.TabIndex = 4;
            // 
            // txtPrescriptionName
            // 
            this.txtPrescriptionName.ContextMenuStrip = this.mnuContext;
            this.txtPrescriptionName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrescriptionName.Location = new System.Drawing.Point(30, 123);
            this.txtPrescriptionName.Name = "txtPrescriptionName";
            this.txtPrescriptionName.Size = new System.Drawing.Size(310, 25);
            this.txtPrescriptionName.TabIndex = 2;
            // 
            // txtPatientID
            // 
            this.txtPatientID.ContextMenuStrip = this.mnuContext;
            this.txtPatientID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPatientID.Location = new System.Drawing.Point(385, 55);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(310, 25);
            this.txtPatientID.TabIndex = 1;
            // 
            // txtPrescriptionID
            // 
            this.txtPrescriptionID.ContextMenuStrip = this.mnuContext;
            this.txtPrescriptionID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrescriptionID.Location = new System.Drawing.Point(30, 55);
            this.txtPrescriptionID.Name = "txtPrescriptionID";
            this.txtPrescriptionID.Size = new System.Drawing.Size(310, 25);
            this.txtPrescriptionID.TabIndex = 0;
            // 
            // lblMgPerCapsule
            // 
            this.lblMgPerCapsule.AutoSize = true;
            this.lblMgPerCapsule.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMgPerCapsule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblMgPerCapsule.Location = new System.Drawing.Point(385, 306);
            this.lblMgPerCapsule.Name = "lblMgPerCapsule";
            this.lblMgPerCapsule.Size = new System.Drawing.Size(126, 15);
            this.lblMgPerCapsule.TabIndex = 19;
            this.lblMgPerCapsule.Text = "Milligrams per capsule";
            // 
            // btnCancel
            // 
            this.btnCancel.ContextMenuStrip = this.mnuContext;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.Location = new System.Drawing.Point(385, 372);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(115, 34);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Indigo;
            this.lblTitle.Location = new System.Drawing.Point(28, 36);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(207, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Add Prescription";
            // 
            // mnuHome
            // 
            this.mnuHome.BackColor = System.Drawing.Color.Indigo;
            this.mnuHome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mnuHome.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuPatients,
            this.mnuPrescriptions,
            this.mnuRefills});
            this.mnuHome.Location = new System.Drawing.Point(0, 0);
            this.mnuHome.Name = "mnuHome";
            this.mnuHome.Size = new System.Drawing.Size(800, 24);
            this.mnuHome.TabIndex = 2;
            this.mnuHome.Text = "Navigation menu";
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileHome,
            this.mnuFileExit});
            this.mnuFile.ForeColor = System.Drawing.Color.White;
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            // 
            // mnuFileHome
            // 
            this.mnuFileHome.Name = "mnuFileHome";
            this.mnuFileHome.Size = new System.Drawing.Size(107, 22);
            this.mnuFileHome.Text = "&Home";
            // 
            // mnuFileExit
            // 
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(107, 22);
            this.mnuFileExit.Text = "E&xit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            // 
            // mnuPatients
            // 
            this.mnuPatients.ForeColor = System.Drawing.Color.White;
            this.mnuPatients.Name = "mnuPatients";
            this.mnuPatients.Size = new System.Drawing.Size(61, 20);
            this.mnuPatients.Text = "&Patients";
            // 
            // mnuPrescriptions
            // 
            this.mnuPrescriptions.ForeColor = System.Drawing.Color.White;
            this.mnuPrescriptions.Name = "mnuPrescriptions";
            this.mnuPrescriptions.Size = new System.Drawing.Size(87, 20);
            this.mnuPrescriptions.Text = "&Prescriptions";
            // 
            // mnuRefills
            // 
            this.mnuRefills.ForeColor = System.Drawing.Color.White;
            this.mnuRefills.Name = "mnuRefills";
            this.mnuRefills.Size = new System.Drawing.Size(50, 20);
            this.mnuRefills.Text = "&Refills";
            // 
            // addp
            // 
            this.AcceptButton = this.btnadd;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.ContextMenuStrip = this.mnuContext;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.mnuHome);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.mnuHome;
            this.MaximizeBox = false;
            this.Name = "addp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Prescription";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.mnuContext.ResumeLayout(false);
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtPrescriptionID;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.TextBox txtRefillNumber;
        private System.Windows.Forms.TextBox txtPrescriptionName;
        private System.Windows.Forms.TextBox txtCapsuleCount;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.DateTimePicker dtpPrescriptionDate;
        private System.Windows.Forms.TextBox txtMgPerCapsule;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.ComboBox cmbConsumptionMethod;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMgPerCapsule;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
        private System.Windows.Forms.ContextMenuStrip mnuContext;
        private System.Windows.Forms.ToolStripMenuItem mnuContextExit;
    }
}