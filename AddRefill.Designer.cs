namespace DoctorXYZ
{
    partial class AddRefill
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
            System.Windows.Forms.Label lblTitleAddRefill;
            this.pnlHome = new System.Windows.Forms.Panel();
            this.btnHomePatient = new System.Windows.Forms.Button();
            this.txtRefillID = new System.Windows.Forms.TextBox();
            this.txtPrescriptionID = new System.Windows.Forms.TextBox();
            this.txtRefillCost = new System.Windows.Forms.TextBox();
            this.txtPickupLocation = new System.Windows.Forms.TextBox();
            this.txtPickupIndividual = new System.Windows.Forms.TextBox();
            this.lblRefillID = new System.Windows.Forms.Label();
            this.lblPrescriptionID = new System.Windows.Forms.Label();
            this.lblRefillCost = new System.Windows.Forms.Label();
            this.lblPickupDate = new System.Windows.Forms.Label();
            this.lblPickupLocation = new System.Windows.Forms.Label();
            this.lblPickupIndividual = new System.Windows.Forms.Label();
            this.btnAddRefill = new System.Windows.Forms.Button();
            this.btnEditRefill = new System.Windows.Forms.Button();
            this.datePickupDate = new System.Windows.Forms.DateTimePicker();
            lblTitleAddRefill = new System.Windows.Forms.Label();
            this.pnlHome.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHome
            // 
            this.pnlHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.pnlHome.Controls.Add(this.datePickupDate);
            this.pnlHome.Controls.Add(this.btnEditRefill);
            this.pnlHome.Controls.Add(this.btnAddRefill);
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
            this.pnlHome.Location = new System.Drawing.Point(12, 12);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(776, 426);
            this.pnlHome.TabIndex = 3;
            // 
            // btnHomePatient
            // 
            this.btnHomePatient.Location = new System.Drawing.Point(683, 380);
            this.btnHomePatient.Name = "btnHomePatient";
            this.btnHomePatient.Size = new System.Drawing.Size(75, 23);
            this.btnHomePatient.TabIndex = 12;
            this.btnHomePatient.Text = "Home";
            this.btnHomePatient.UseVisualStyleBackColor = true;
            this.btnHomePatient.Click += new System.EventHandler(this.btnHomePatient_Click);
            // 
            // lblTitleAddRefill
            // 
            lblTitleAddRefill.AutoSize = true;
            lblTitleAddRefill.BackColor = System.Drawing.Color.Transparent;
            lblTitleAddRefill.ForeColor = System.Drawing.SystemColors.ControlText;
            lblTitleAddRefill.Location = new System.Drawing.Point(351, 20);
            lblTitleAddRefill.Name = "lblTitleAddRefill";
            lblTitleAddRefill.Size = new System.Drawing.Size(52, 13);
            lblTitleAddRefill.TabIndex = 1;
            lblTitleAddRefill.Text = "Add Refill";
            lblTitleAddRefill.Click += new System.EventHandler(this.lblTitlePatient_Click);
            // 
            // txtRefillID
            // 
            this.txtRefillID.Location = new System.Drawing.Point(230, 58);
            this.txtRefillID.Name = "txtRefillID";
            this.txtRefillID.Size = new System.Drawing.Size(242, 20);
            this.txtRefillID.TabIndex = 13;
            // 
            // txtPrescriptionID
            // 
            this.txtPrescriptionID.Location = new System.Drawing.Point(230, 109);
            this.txtPrescriptionID.Name = "txtPrescriptionID";
            this.txtPrescriptionID.Size = new System.Drawing.Size(242, 20);
            this.txtPrescriptionID.TabIndex = 14;
            // 
            // txtRefillCost
            // 
            this.txtRefillCost.Location = new System.Drawing.Point(230, 163);
            this.txtRefillCost.Name = "txtRefillCost";
            this.txtRefillCost.Size = new System.Drawing.Size(242, 20);
            this.txtRefillCost.TabIndex = 15;
            // 
            // txtPickupLocation
            // 
            this.txtPickupLocation.Location = new System.Drawing.Point(230, 281);
            this.txtPickupLocation.Name = "txtPickupLocation";
            this.txtPickupLocation.Size = new System.Drawing.Size(242, 20);
            this.txtPickupLocation.TabIndex = 17;
            // 
            // txtPickupIndividual
            // 
            this.txtPickupIndividual.Location = new System.Drawing.Point(230, 349);
            this.txtPickupIndividual.Name = "txtPickupIndividual";
            this.txtPickupIndividual.Size = new System.Drawing.Size(242, 20);
            this.txtPickupIndividual.TabIndex = 18;
            // 
            // lblRefillID
            // 
            this.lblRefillID.AutoSize = true;
            this.lblRefillID.Location = new System.Drawing.Point(94, 58);
            this.lblRefillID.Name = "lblRefillID";
            this.lblRefillID.Size = new System.Drawing.Size(44, 13);
            this.lblRefillID.TabIndex = 19;
            this.lblRefillID.Text = "Refill ID";
            // 
            // lblPrescriptionID
            // 
            this.lblPrescriptionID.AutoSize = true;
            this.lblPrescriptionID.Location = new System.Drawing.Point(94, 109);
            this.lblPrescriptionID.Name = "lblPrescriptionID";
            this.lblPrescriptionID.Size = new System.Drawing.Size(76, 13);
            this.lblPrescriptionID.TabIndex = 20;
            this.lblPrescriptionID.Text = "Prescription ID";
            // 
            // lblRefillCost
            // 
            this.lblRefillCost.AutoSize = true;
            this.lblRefillCost.Location = new System.Drawing.Point(94, 170);
            this.lblRefillCost.Name = "lblRefillCost";
            this.lblRefillCost.Size = new System.Drawing.Size(54, 13);
            this.lblRefillCost.TabIndex = 21;
            this.lblRefillCost.Text = "Refill Cost";
            // 
            // lblPickupDate
            // 
            this.lblPickupDate.AutoSize = true;
            this.lblPickupDate.Location = new System.Drawing.Point(94, 227);
            this.lblPickupDate.Name = "lblPickupDate";
            this.lblPickupDate.Size = new System.Drawing.Size(66, 13);
            this.lblPickupDate.TabIndex = 22;
            this.lblPickupDate.Text = "Pickup Date";
            // 
            // lblPickupLocation
            // 
            this.lblPickupLocation.AutoSize = true;
            this.lblPickupLocation.Location = new System.Drawing.Point(94, 288);
            this.lblPickupLocation.Name = "lblPickupLocation";
            this.lblPickupLocation.Size = new System.Drawing.Size(84, 13);
            this.lblPickupLocation.TabIndex = 23;
            this.lblPickupLocation.Text = "Pickup Location";
            // 
            // lblPickupIndividual
            // 
            this.lblPickupIndividual.AutoSize = true;
            this.lblPickupIndividual.Location = new System.Drawing.Point(94, 356);
            this.lblPickupIndividual.Name = "lblPickupIndividual";
            this.lblPickupIndividual.Size = new System.Drawing.Size(52, 13);
            this.lblPickupIndividual.TabIndex = 24;
            this.lblPickupIndividual.Text = "Individual";
            // 
            // btnAddRefill
            // 
            this.btnAddRefill.Location = new System.Drawing.Point(667, 53);
            this.btnAddRefill.Name = "btnAddRefill";
            this.btnAddRefill.Size = new System.Drawing.Size(91, 47);
            this.btnAddRefill.TabIndex = 25;
            this.btnAddRefill.Text = "Add Refill";
            this.btnAddRefill.UseVisualStyleBackColor = true;
            this.btnAddRefill.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnEditRefill
            // 
            this.btnEditRefill.Location = new System.Drawing.Point(667, 109);
            this.btnEditRefill.Name = "btnEditRefill";
            this.btnEditRefill.Size = new System.Drawing.Size(91, 47);
            this.btnEditRefill.TabIndex = 26;
            this.btnEditRefill.Text = "Edit Refill";
            this.btnEditRefill.UseVisualStyleBackColor = true;
            // 
            // datePickupDate
            // 
            this.datePickupDate.Location = new System.Drawing.Point(230, 227);
            this.datePickupDate.Name = "datePickupDate";
            this.datePickupDate.Size = new System.Drawing.Size(242, 20);
            this.datePickupDate.TabIndex = 27;
            // 
            // AddRefill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlHome);
            this.Name = "AddRefill";
            this.Text = "AddRefill";
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.Button btnHomePatient;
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
        private System.Windows.Forms.Button btnEditRefill;
        private System.Windows.Forms.Button btnAddRefill;
        private System.Windows.Forms.DateTimePicker datePickupDate;
    }
}