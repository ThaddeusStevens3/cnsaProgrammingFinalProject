namespace DoctorXYZ
{
    partial class frmPhys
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPhys));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.mnuContext = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContextExit = new System.Windows.Forms.ToolStripMenuItem();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSpecialty = new System.Windows.Forms.TextBox();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDoctorID = new System.Windows.Forms.TextBox();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.txtZip = new System.Windows.Forms.TextBox();
            this.txtStreet = new System.Windows.Forms.TextBox();
            this.cboState = new System.Windows.Forms.ComboBox();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtCellPhone = new System.Windows.Forms.TextBox();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhysicians = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            this.mnuContext.SuspendLayout();
            this.mnuHome.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.ContextMenuStrip = this.mnuContext;
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtSpecialty);
            this.groupBox1.Controls.Add(this.txtSalary);
            this.groupBox1.Controls.Add(this.btnClose);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtDoctorID);
            this.groupBox1.Controls.Add(this.cboGender);
            this.groupBox1.Controls.Add(this.dtpDOB);
            this.groupBox1.Controls.Add(this.txtZip);
            this.groupBox1.Controls.Add(this.txtStreet);
            this.groupBox1.Controls.Add(this.cboState);
            this.groupBox1.Controls.Add(this.txtCity);
            this.groupBox1.Controls.Add(this.txtEmail);
            this.groupBox1.Controls.Add(this.txtCellPhone);
            this.groupBox1.Controls.Add(this.txtMiddleName);
            this.groupBox1.Controls.Add(this.txtLastName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtFirstName);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(12, 82);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 426);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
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
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ContextMenuStrip = this.mnuContext;
            this.label10.Location = new System.Drawing.Point(345, 150);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(57, 15);
            this.label10.TabIndex = 35;
            this.label10.Text = "Specialty";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ContextMenuStrip = this.mnuContext;
            this.label9.Location = new System.Drawing.Point(345, 103);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 15);
            this.label9.TabIndex = 34;
            this.label9.Text = "Salary";
            // 
            // txtSpecialty
            // 
            this.txtSpecialty.ContextMenuStrip = this.mnuContext;
            this.txtSpecialty.Location = new System.Drawing.Point(452, 147);
            this.txtSpecialty.Name = "txtSpecialty";
            this.txtSpecialty.Size = new System.Drawing.Size(188, 23);
            this.txtSpecialty.TabIndex = 33;
            // 
            // txtSalary
            // 
            this.txtSalary.ContextMenuStrip = this.mnuContext;
            this.txtSalary.Location = new System.Drawing.Point(452, 101);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(188, 23);
            this.txtSalary.TabIndex = 32;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Indigo;
            this.btnClose.ContextMenuStrip = this.mnuContext;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(640, 385);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(106, 30);
            this.btnClose.TabIndex = 31;
            this.btnClose.Text = "Return";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ContextMenuStrip = this.mnuContext;
            this.label14.Location = new System.Drawing.Point(343, 340);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(27, 15);
            this.label14.TabIndex = 30;
            this.label14.Text = "Zip:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ContextMenuStrip = this.mnuContext;
            this.label13.Location = new System.Drawing.Point(343, 288);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(43, 15);
            this.label13.TabIndex = 29;
            this.label13.Text = "Street";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ContextMenuStrip = this.mnuContext;
            this.label12.Location = new System.Drawing.Point(343, 237);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(37, 15);
            this.label12.TabIndex = 28;
            this.label12.Text = "State";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ContextMenuStrip = this.mnuContext;
            this.label11.Location = new System.Drawing.Point(343, 190);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(28, 15);
            this.label11.TabIndex = 27;
            this.label11.Text = "City";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ContextMenuStrip = this.mnuContext;
            this.label8.Location = new System.Drawing.Point(343, 50);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 15);
            this.label8.TabIndex = 24;
            this.label8.Text = "Email";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ContextMenuStrip = this.mnuContext;
            this.label7.Location = new System.Drawing.Point(39, 340);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(42, 15);
            this.label7.TabIndex = 23;
            this.label7.Text = "Phone";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ContextMenuStrip = this.mnuContext;
            this.label6.Location = new System.Drawing.Point(30, 51);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 15);
            this.label6.TabIndex = 22;
            this.label6.Text = "Physician ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ContextMenuStrip = this.mnuContext;
            this.label5.Location = new System.Drawing.Point(36, 296);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 15);
            this.label5.TabIndex = 21;
            this.label5.Text = "Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ContextMenuStrip = this.mnuContext;
            this.label4.Location = new System.Drawing.Point(36, 248);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 15);
            this.label4.TabIndex = 20;
            this.label4.Text = "Gender";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ContextMenuStrip = this.mnuContext;
            this.label3.Location = new System.Drawing.Point(30, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 15);
            this.label3.TabIndex = 19;
            this.label3.Text = "Middle Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ContextMenuStrip = this.mnuContext;
            this.label2.Location = new System.Drawing.Point(30, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 15);
            this.label2.TabIndex = 18;
            this.label2.Text = "Last Name";
            // 
            // txtDoctorID
            // 
            this.txtDoctorID.ContextMenuStrip = this.mnuContext;
            this.txtDoctorID.Location = new System.Drawing.Point(126, 48);
            this.txtDoctorID.Name = "txtDoctorID";
            this.txtDoctorID.Size = new System.Drawing.Size(121, 23);
            this.txtDoctorID.TabIndex = 17;
            // 
            // cboGender
            // 
            this.cboGender.ContextMenuStrip = this.mnuContext;
            this.cboGender.FormattingEnabled = true;
            this.cboGender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Other"});
            this.cboGender.Location = new System.Drawing.Point(126, 245);
            this.cboGender.Name = "cboGender";
            this.cboGender.Size = new System.Drawing.Size(121, 23);
            this.cboGender.TabIndex = 16;
            // 
            // dtpDOB
            // 
            this.dtpDOB.ContextMenuStrip = this.mnuContext;
            this.dtpDOB.Location = new System.Drawing.Point(126, 296);
            this.dtpDOB.Name = "dtpDOB";
            this.dtpDOB.Size = new System.Drawing.Size(200, 23);
            this.dtpDOB.TabIndex = 15;
            // 
            // txtZip
            // 
            this.txtZip.ContextMenuStrip = this.mnuContext;
            this.txtZip.Location = new System.Drawing.Point(452, 337);
            this.txtZip.Name = "txtZip";
            this.txtZip.Size = new System.Drawing.Size(100, 23);
            this.txtZip.TabIndex = 14;
            // 
            // txtStreet
            // 
            this.txtStreet.ContextMenuStrip = this.mnuContext;
            this.txtStreet.Location = new System.Drawing.Point(452, 283);
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Size = new System.Drawing.Size(188, 23);
            this.txtStreet.TabIndex = 13;
            // 
            // cboState
            // 
            this.cboState.ContextMenuStrip = this.mnuContext;
            this.cboState.DisplayMember = "Key";
            this.cboState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboState.Items.AddRange(new object[] {
            ((object)(resources.GetObject("cboState.Items"))),
            ((object)(resources.GetObject("cboState.Items1"))),
            ((object)(resources.GetObject("cboState.Items2"))),
            ((object)(resources.GetObject("cboState.Items3"))),
            ((object)(resources.GetObject("cboState.Items4"))),
            ((object)(resources.GetObject("cboState.Items5"))),
            ((object)(resources.GetObject("cboState.Items6"))),
            ((object)(resources.GetObject("cboState.Items7"))),
            ((object)(resources.GetObject("cboState.Items8"))),
            ((object)(resources.GetObject("cboState.Items9"))),
            ((object)(resources.GetObject("cboState.Items10"))),
            ((object)(resources.GetObject("cboState.Items11"))),
            ((object)(resources.GetObject("cboState.Items12"))),
            ((object)(resources.GetObject("cboState.Items13"))),
            ((object)(resources.GetObject("cboState.Items14"))),
            ((object)(resources.GetObject("cboState.Items15"))),
            ((object)(resources.GetObject("cboState.Items16"))),
            ((object)(resources.GetObject("cboState.Items17"))),
            ((object)(resources.GetObject("cboState.Items18"))),
            ((object)(resources.GetObject("cboState.Items19"))),
            ((object)(resources.GetObject("cboState.Items20"))),
            ((object)(resources.GetObject("cboState.Items21"))),
            ((object)(resources.GetObject("cboState.Items22"))),
            ((object)(resources.GetObject("cboState.Items23"))),
            ((object)(resources.GetObject("cboState.Items24"))),
            ((object)(resources.GetObject("cboState.Items25"))),
            ((object)(resources.GetObject("cboState.Items26"))),
            ((object)(resources.GetObject("cboState.Items27"))),
            ((object)(resources.GetObject("cboState.Items28"))),
            ((object)(resources.GetObject("cboState.Items29"))),
            ((object)(resources.GetObject("cboState.Items30"))),
            ((object)(resources.GetObject("cboState.Items31"))),
            ((object)(resources.GetObject("cboState.Items32"))),
            ((object)(resources.GetObject("cboState.Items33"))),
            ((object)(resources.GetObject("cboState.Items34"))),
            ((object)(resources.GetObject("cboState.Items35"))),
            ((object)(resources.GetObject("cboState.Items36"))),
            ((object)(resources.GetObject("cboState.Items37"))),
            ((object)(resources.GetObject("cboState.Items38"))),
            ((object)(resources.GetObject("cboState.Items39"))),
            ((object)(resources.GetObject("cboState.Items40"))),
            ((object)(resources.GetObject("cboState.Items41"))),
            ((object)(resources.GetObject("cboState.Items42"))),
            ((object)(resources.GetObject("cboState.Items43"))),
            ((object)(resources.GetObject("cboState.Items44"))),
            ((object)(resources.GetObject("cboState.Items45"))),
            ((object)(resources.GetObject("cboState.Items46"))),
            ((object)(resources.GetObject("cboState.Items47"))),
            ((object)(resources.GetObject("cboState.Items48"))),
            ((object)(resources.GetObject("cboState.Items49")))});
            this.cboState.Location = new System.Drawing.Point(452, 232);
            this.cboState.Name = "cboState";
            this.cboState.Size = new System.Drawing.Size(188, 23);
            this.cboState.TabIndex = 12;
            this.cboState.ValueMember = "Value";
            // 
            // txtCity
            // 
            this.txtCity.ContextMenuStrip = this.mnuContext;
            this.txtCity.Location = new System.Drawing.Point(452, 185);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(188, 23);
            this.txtCity.TabIndex = 11;
            // 
            // txtEmail
            // 
            this.txtEmail.ContextMenuStrip = this.mnuContext;
            this.txtEmail.Location = new System.Drawing.Point(452, 45);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(188, 23);
            this.txtEmail.TabIndex = 7;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // txtCellPhone
            // 
            this.txtCellPhone.ContextMenuStrip = this.mnuContext;
            this.txtCellPhone.Location = new System.Drawing.Point(126, 337);
            this.txtCellPhone.Name = "txtCellPhone";
            this.txtCellPhone.Size = new System.Drawing.Size(172, 23);
            this.txtCellPhone.TabIndex = 6;
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.ContextMenuStrip = this.mnuContext;
            this.txtMiddleName.Location = new System.Drawing.Point(126, 194);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(172, 23);
            this.txtMiddleName.TabIndex = 4;
            // 
            // txtLastName
            // 
            this.txtLastName.ContextMenuStrip = this.mnuContext;
            this.txtLastName.Location = new System.Drawing.Point(126, 147);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(172, 23);
            this.txtLastName.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ContextMenuStrip = this.mnuContext;
            this.label1.Location = new System.Drawing.Point(30, 104);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "First Name";
            // 
            // txtFirstName
            // 
            this.txtFirstName.ContextMenuStrip = this.mnuContext;
            this.txtFirstName.Location = new System.Drawing.Point(126, 101);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(172, 23);
            this.txtFirstName.TabIndex = 1;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Indigo;
            this.btnAdd.ContextMenuStrip = this.mnuContext;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(515, 385);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(115, 30);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Add Physician";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Indigo;
            this.lblTitle.Location = new System.Drawing.Point(28, 36);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(175, 32);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Add Physician";
            // 
            // mnuHome
            // 
            this.mnuHome.BackColor = System.Drawing.Color.Indigo;
            this.mnuHome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mnuHome.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuPatients,
            this.mnuPrescriptions,
            this.mnuRefills,
            this.mnuPhysicians});
            this.mnuHome.Location = new System.Drawing.Point(0, 0);
            this.mnuHome.Name = "mnuHome";
            this.mnuHome.Size = new System.Drawing.Size(800, 24);
            this.mnuHome.TabIndex = 3;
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
            this.mnuFileHome.Click += new System.EventHandler(this.mnuFileHome_Click);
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
            // mnuPhysicians
            // 
            this.mnuPhysicians.ForeColor = System.Drawing.Color.White;
            this.mnuPhysicians.Name = "mnuPhysicians";
            this.mnuPhysicians.Size = new System.Drawing.Size(74, 20);
            this.mnuPhysicians.Text = "&Physicians";
            // 
            // frmPhys
            // 
            this.AcceptButton = this.btnAdd;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.ContextMenuStrip = this.mnuContext;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.mnuHome);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.mnuHome;
            this.MaximizeBox = false;
            this.Name = "frmPhys";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Physician";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.mnuContext.ResumeLayout(false);
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDoctorID;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.TextBox txtZip;
        private System.Windows.Forms.TextBox txtStreet;
        private System.Windows.Forms.ComboBox cboState;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtCellPhone;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtSpecialty;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
        private System.Windows.Forms.ContextMenuStrip mnuContext;
        private System.Windows.Forms.ToolStripMenuItem mnuContextExit;
        private System.Windows.Forms.ToolStripMenuItem mnuPhysicians;
    }
}
