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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtPrescriptionID = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtPrescriptionName = new System.Windows.Forms.TextBox();
            this.txtRefillNumber = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.txtCapsuleCount = new System.Windows.Forms.TextBox();
            this.dtpPrescriptionDate = new System.Windows.Forms.DateTimePicker();
            this.txtMgPerCapsule = new System.Windows.Forms.TextBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.cmbConsumptionMethod = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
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
            this.groupBox1.Location = new System.Drawing.Point(68, -2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(665, 460);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtPrescriptionID
            // 
            this.txtPrescriptionID.Location = new System.Drawing.Point(70, 91);
            this.txtPrescriptionID.Name = "txtPrescriptionID";
            this.txtPrescriptionID.Size = new System.Drawing.Size(100, 20);
            this.txtPrescriptionID.TabIndex = 0;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Location = new System.Drawing.Point(70, 171);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(100, 20);
            this.txtPatientID.TabIndex = 1;
            // 
            // txtPrescriptionName
            // 
            this.txtPrescriptionName.Location = new System.Drawing.Point(70, 230);
            this.txtPrescriptionName.Name = "txtPrescriptionName";
            this.txtPrescriptionName.Size = new System.Drawing.Size(100, 20);
            this.txtPrescriptionName.TabIndex = 2;
            // 
            // txtRefillNumber
            // 
            this.txtRefillNumber.Location = new System.Drawing.Point(319, 90);
            this.txtRefillNumber.Name = "txtRefillNumber";
            this.txtRefillNumber.Size = new System.Drawing.Size(100, 20);
            this.txtRefillNumber.TabIndex = 4;
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(305, 171);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(100, 20);
            this.txtCost.TabIndex = 5;
            // 
            // txtCapsuleCount
            // 
            this.txtCapsuleCount.Location = new System.Drawing.Point(319, 257);
            this.txtCapsuleCount.Name = "txtCapsuleCount";
            this.txtCapsuleCount.Size = new System.Drawing.Size(100, 20);
            this.txtCapsuleCount.TabIndex = 6;
            // 
            // dtpPrescriptionDate
            // 
            this.dtpPrescriptionDate.Location = new System.Drawing.Point(204, 338);
            this.dtpPrescriptionDate.Name = "dtpPrescriptionDate";
            this.dtpPrescriptionDate.Size = new System.Drawing.Size(200, 20);
            this.dtpPrescriptionDate.TabIndex = 7;
            // 
            // txtMgPerCapsule
            // 
            this.txtMgPerCapsule.Location = new System.Drawing.Point(440, 338);
            this.txtMgPerCapsule.Name = "txtMgPerCapsule";
            this.txtMgPerCapsule.Size = new System.Drawing.Size(100, 20);
            this.txtMgPerCapsule.TabIndex = 8;
            // 
            // btnadd
            // 
            this.btnadd.Location = new System.Drawing.Point(514, 399);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(75, 23);
            this.btnadd.TabIndex = 9;
            this.btnadd.Text = "button1";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // cmbConsumptionMethod
            // 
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
            this.cmbConsumptionMethod.Location = new System.Drawing.Point(49, 337);
            this.cmbConsumptionMethod.Name = "cmbConsumptionMethod";
            this.cmbConsumptionMethod.Size = new System.Drawing.Size(121, 21);
            this.cmbConsumptionMethod.TabIndex = 10;
            // 
            // addp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "addp";
            this.Text = "addp";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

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
    }
}