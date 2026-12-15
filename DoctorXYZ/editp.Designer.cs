namespace DoctorXYZ
{
    partial class editp
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPrescriptionID;
        private System.Windows.Forms.Label lblPatientID;
        private System.Windows.Forms.Label lblPrescriptionName;
        private System.Windows.Forms.Label lblConsumptionMethod;
        private System.Windows.Forms.Label lblRefillNumber;
        private System.Windows.Forms.Label lblPrescriptionDate;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblCapsuleCount;
        private System.Windows.Forms.Label lblMgPerCapsule;
        private System.Windows.Forms.TextBox txtPrescriptionID;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.TextBox txtPrescriptionName;
        private System.Windows.Forms.ComboBox cmbConsumptionMethod;
        private System.Windows.Forms.TextBox txtRefillNumber;
        private System.Windows.Forms.DateTimePicker dtpPrescriptionDate;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.TextBox txtCapsuleCount;
        private System.Windows.Forms.TextBox txtMgPerCapsule;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPrescriptionID = new System.Windows.Forms.Label();
            this.lblPatientID = new System.Windows.Forms.Label();
            this.lblPrescriptionName = new System.Windows.Forms.Label();
            this.lblConsumptionMethod = new System.Windows.Forms.Label();
            this.lblRefillNumber = new System.Windows.Forms.Label();
            this.lblPrescriptionDate = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblCapsuleCount = new System.Windows.Forms.Label();
            this.lblMgPerCapsule = new System.Windows.Forms.Label();
            this.txtPrescriptionID = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtPrescriptionName = new System.Windows.Forms.TextBox();
            this.cmbConsumptionMethod = new System.Windows.Forms.ComboBox();
            this.txtRefillNumber = new System.Windows.Forms.TextBox();
            this.dtpPrescriptionDate = new System.Windows.Forms.DateTimePicker();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.txtCapsuleCount = new System.Windows.Forms.TextBox();
            this.txtMgPerCapsule = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(196, 240, 194);
            this.ClientSize = new System.Drawing.Size(800, 475);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "editp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Prescription";
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Indigo;
            this.lblTitle.Location = new System.Drawing.Point(28, 20);
            this.lblTitle.Text = "Edit Prescription";
            this.lblPrescriptionID.AutoSize = true;
            this.lblPrescriptionID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrescriptionID.Location = new System.Drawing.Point(30, 75);
            this.lblPrescriptionID.Name = "lblPrescriptionID";
            this.lblPrescriptionID.Text = "Prescription ID";
            this.lblPatientID.AutoSize = true;
            this.lblPatientID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPatientID.Location = new System.Drawing.Point(410, 75);
            this.lblPatientID.Name = "lblPatientID";
            this.lblPatientID.Text = "Patient ID";
            this.lblPrescriptionName.AutoSize = true;
            this.lblPrescriptionName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrescriptionName.Location = new System.Drawing.Point(30, 145);
            this.lblPrescriptionName.Name = "lblPrescriptionName";
            this.lblPrescriptionName.Text = "Prescription name";
            this.lblConsumptionMethod.AutoSize = true;
            this.lblConsumptionMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblConsumptionMethod.Location = new System.Drawing.Point(410, 145);
            this.lblConsumptionMethod.Name = "lblConsumptionMethod";
            this.lblConsumptionMethod.Text = "Consumption method";
            this.lblRefillNumber.AutoSize = true;
            this.lblRefillNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRefillNumber.Location = new System.Drawing.Point(30, 215);
            this.lblRefillNumber.Name = "lblRefillNumber";
            this.lblRefillNumber.Text = "Refill number";
            this.lblPrescriptionDate.AutoSize = true;
            this.lblPrescriptionDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrescriptionDate.Location = new System.Drawing.Point(410, 215);
            this.lblPrescriptionDate.Name = "lblPrescriptionDate";
            this.lblPrescriptionDate.Text = "Prescription date";
            this.lblCost.AutoSize = true;
            this.lblCost.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCost.Location = new System.Drawing.Point(30, 285);
            this.lblCost.Name = "lblCost";
            this.lblCost.Text = "Cost";
            this.lblCapsuleCount.AutoSize = true;
            this.lblCapsuleCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCapsuleCount.Location = new System.Drawing.Point(410, 285);
            this.lblCapsuleCount.Name = "lblCapsuleCount";
            this.lblCapsuleCount.Text = "Capsule count";
            this.lblMgPerCapsule.AutoSize = true;
            this.lblMgPerCapsule.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMgPerCapsule.Location = new System.Drawing.Point(30, 355);
            this.lblMgPerCapsule.Name = "lblMgPerCapsule";
            this.lblMgPerCapsule.Text = "Milligrams per capsule";
            this.txtPrescriptionID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrescriptionID.Location = new System.Drawing.Point(30, 98);
            this.txtPrescriptionID.Name = "txtPrescriptionID";
            this.txtPrescriptionID.Size = new System.Drawing.Size(250, 25);
            this.txtPatientID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPatientID.Location = new System.Drawing.Point(410, 98);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(340, 25);
            this.txtPrescriptionName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrescriptionName.Location = new System.Drawing.Point(30, 168);
            this.txtPrescriptionName.Name = "txtPrescriptionName";
            this.txtPrescriptionName.Size = new System.Drawing.Size(340, 25);
            this.txtRefillNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRefillNumber.Location = new System.Drawing.Point(30, 238);
            this.txtRefillNumber.Name = "txtRefillNumber";
            this.txtRefillNumber.Size = new System.Drawing.Size(340, 25);
            this.txtCost.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCost.Location = new System.Drawing.Point(30, 308);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(340, 25);
            this.txtCapsuleCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCapsuleCount.Location = new System.Drawing.Point(410, 308);
            this.txtCapsuleCount.Name = "txtCapsuleCount";
            this.txtCapsuleCount.Size = new System.Drawing.Size(340, 25);
            this.txtMgPerCapsule.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMgPerCapsule.Location = new System.Drawing.Point(30, 378);
            this.txtMgPerCapsule.Name = "txtMgPerCapsule";
            this.txtMgPerCapsule.Size = new System.Drawing.Size(340, 25);
            this.cmbConsumptionMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConsumptionMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbConsumptionMethod.Items.AddRange(new object[] { "Oral", "Inhalation", "Injection", "Sublingual", "Topical", "Nasal", "Rectal", "Vaginal" });
            this.cmbConsumptionMethod.Location = new System.Drawing.Point(410, 168);
            this.cmbConsumptionMethod.Size = new System.Drawing.Size(340, 25);
            this.dtpPrescriptionDate.Location = new System.Drawing.Point(410, 238);
            this.dtpPrescriptionDate.Size = new System.Drawing.Size(340, 25);
            this.btnSearch.Location = new System.Drawing.Point(290, 97);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 32);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnDelete.Location = new System.Drawing.Point(290, 420);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 32);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnSave.Location = new System.Drawing.Point(410, 420);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 32);
            this.btnSave.Text = "Save Changes";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnClear.Location = new System.Drawing.Point(545, 420);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 32);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnCancel.Location = new System.Drawing.Point(650, 420);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.lblPrescriptionID, this.lblPatientID, this.lblPrescriptionName,
                this.lblConsumptionMethod, this.lblRefillNumber, this.lblPrescriptionDate, this.lblCost,
                this.lblCapsuleCount, this.lblMgPerCapsule, this.txtPrescriptionID, this.txtPatientID,
                this.txtPrescriptionName, this.cmbConsumptionMethod, this.txtRefillNumber,
                this.dtpPrescriptionDate, this.txtCost, this.txtCapsuleCount, this.txtMgPerCapsule,
                this.btnSearch, this.btnSave, this.btnDelete, this.btnClear, this.btnCancel });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }
}
