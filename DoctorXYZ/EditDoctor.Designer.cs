namespace DoctorXYZ
{
    partial class EditDoctor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditDoctor));
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhysicians = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContext = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContextExit = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.labelFindDoctor = new System.Windows.Forms.Label();
            this.labelDoctorID = new System.Windows.Forms.Label();
            this.labelFirstName = new System.Windows.Forms.Label();
            this.labelMiddleName = new System.Windows.Forms.Label();
            this.labelLastName = new System.Windows.Forms.Label();
            this.labelDOB = new System.Windows.Forms.Label();
            this.labelCellPhone = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelSalary = new System.Windows.Forms.Label();
            this.labelSpecialty = new System.Windows.Forms.Label();
            this.labelGender = new System.Windows.Forms.Label();
            this.labelStreet = new System.Windows.Forms.Label();
            this.labelCity = new System.Windows.Forms.Label();
            this.labelState = new System.Windows.Forms.Label();
            this.labelZip = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDoctorID = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.txtCellPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.txtSpecialty = new System.Windows.Forms.TextBox();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.txtStreet = new System.Windows.Forms.TextBox();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.cmbState = new System.Windows.Forms.ComboBox();
            this.txtZip = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.mnuHome.SuspendLayout();
            this.mnuContext.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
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
            this.mnuHome.TabIndex = 0;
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
            this.mnuFileExit.Click += new System.EventHandler(this.btnClose_Click);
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
            this.mnuContextExit.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Indigo;
            this.lblTitle.Location = new System.Drawing.Point(28, 36);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(144, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Edit Doctor";
            // 
            // labelFindDoctor
            // 
            this.labelFindDoctor.AutoSize = true;
            this.labelFindDoctor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelFindDoctor.Location = new System.Drawing.Point(16, 27);
            this.labelFindDoctor.Name = "labelFindDoctor";
            this.labelFindDoctor.Size = new System.Drawing.Size(118, 15);
            this.labelFindDoctor.TabIndex = 0;
            this.labelFindDoctor.Text = "Find Existing Doctor";
            // 
            // labelDoctorID
            // 
            this.labelDoctorID.AutoSize = true;
            this.labelDoctorID.Location = new System.Drawing.Point(16, 54);
            this.labelDoctorID.Name = "labelDoctorID";
            this.labelDoctorID.Size = new System.Drawing.Size(62, 15);
            this.labelDoctorID.TabIndex = 1;
            this.labelDoctorID.Text = "Doctor ID";
            // 
            // labelFirstName
            // 
            this.labelFirstName.AutoSize = true;
            this.labelFirstName.Location = new System.Drawing.Point(16, 100);
            this.labelFirstName.Name = "labelFirstName";
            this.labelFirstName.Size = new System.Drawing.Size(67, 15);
            this.labelFirstName.TabIndex = 3;
            this.labelFirstName.Text = "First Name";
            // 
            // labelMiddleName
            // 
            this.labelMiddleName.AutoSize = true;
            this.labelMiddleName.Location = new System.Drawing.Point(264, 100);
            this.labelMiddleName.Name = "labelMiddleName";
            this.labelMiddleName.Size = new System.Drawing.Size(81, 15);
            this.labelMiddleName.TabIndex = 4;
            this.labelMiddleName.Text = "Middle Name";
            // 
            // labelLastName
            // 
            this.labelLastName.AutoSize = true;
            this.labelLastName.Location = new System.Drawing.Point(512, 100);
            this.labelLastName.Name = "labelLastName";
            this.labelLastName.Size = new System.Drawing.Size(65, 15);
            this.labelLastName.TabIndex = 5;
            this.labelLastName.Text = "Last Name";
            // 
            // labelDOB
            // 
            this.labelDOB.AutoSize = true;
            this.labelDOB.Location = new System.Drawing.Point(16, 164);
            this.labelDOB.Name = "labelDOB";
            this.labelDOB.Size = new System.Drawing.Size(80, 15);
            this.labelDOB.TabIndex = 6;
            this.labelDOB.Text = "Date of Birth";
            // 
            // labelCellPhone
            // 
            this.labelCellPhone.AutoSize = true;
            this.labelCellPhone.Location = new System.Drawing.Point(264, 164);
            this.labelCellPhone.Name = "labelCellPhone";
            this.labelCellPhone.Size = new System.Drawing.Size(65, 15);
            this.labelCellPhone.TabIndex = 7;
            this.labelCellPhone.Text = "Cell Phone";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(512, 164);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(36, 15);
            this.labelEmail.TabIndex = 8;
            this.labelEmail.Text = "Email";
            // 
            // labelSalary
            // 
            this.labelSalary.AutoSize = true;
            this.labelSalary.Location = new System.Drawing.Point(16, 228);
            this.labelSalary.Name = "labelSalary";
            this.labelSalary.Size = new System.Drawing.Size(40, 15);
            this.labelSalary.TabIndex = 9;
            this.labelSalary.Text = "Salary";
            // 
            // labelSpecialty
            // 
            this.labelSpecialty.AutoSize = true;
            this.labelSpecialty.Location = new System.Drawing.Point(264, 228);
            this.labelSpecialty.Name = "labelSpecialty";
            this.labelSpecialty.Size = new System.Drawing.Size(57, 15);
            this.labelSpecialty.TabIndex = 10;
            this.labelSpecialty.Text = "Specialty";
            // 
            // labelGender
            // 
            this.labelGender.AutoSize = true;
            this.labelGender.Location = new System.Drawing.Point(512, 228);
            this.labelGender.Name = "labelGender";
            this.labelGender.Size = new System.Drawing.Size(49, 15);
            this.labelGender.TabIndex = 11;
            this.labelGender.Text = "Gender";
            // 
            // labelStreet
            // 
            this.labelStreet.AutoSize = true;
            this.labelStreet.Location = new System.Drawing.Point(16, 292);
            this.labelStreet.Name = "labelStreet";
            this.labelStreet.Size = new System.Drawing.Size(43, 15);
            this.labelStreet.TabIndex = 12;
            this.labelStreet.Text = "Street";
            // 
            // labelCity
            // 
            this.labelCity.AutoSize = true;
            this.labelCity.Location = new System.Drawing.Point(202, 292);
            this.labelCity.Name = "labelCity";
            this.labelCity.Size = new System.Drawing.Size(28, 15);
            this.labelCity.TabIndex = 15;
            this.labelCity.Text = "City";
            // 
            // labelState
            // 
            this.labelState.AutoSize = true;
            this.labelState.Location = new System.Drawing.Point(388, 292);
            this.labelState.Name = "labelState";
            this.labelState.Size = new System.Drawing.Size(37, 15);
            this.labelState.TabIndex = 16;
            this.labelState.Text = "State";
            // 
            // labelZip
            // 
            this.labelZip.AutoSize = true;
            this.labelZip.Location = new System.Drawing.Point(574, 292);
            this.labelZip.Name = "labelZip";
            this.labelZip.Size = new System.Drawing.Size(56, 15);
            this.labelZip.TabIndex = 17;
            this.labelZip.Text = "ZIP Code";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.ContextMenuStrip = this.mnuContext;
            this.groupBox1.Controls.Add(this.labelFindDoctor);
            this.groupBox1.Controls.Add(this.labelDoctorID);
            this.groupBox1.Controls.Add(this.txtDoctorID);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.labelFirstName);
            this.groupBox1.Controls.Add(this.txtFirstName);
            this.groupBox1.Controls.Add(this.labelMiddleName);
            this.groupBox1.Controls.Add(this.txtMiddleName);
            this.groupBox1.Controls.Add(this.labelLastName);
            this.groupBox1.Controls.Add(this.txtLastName);
            this.groupBox1.Controls.Add(this.labelDOB);
            this.groupBox1.Controls.Add(this.dtpDOB);
            this.groupBox1.Controls.Add(this.labelCellPhone);
            this.groupBox1.Controls.Add(this.txtCellPhone);
            this.groupBox1.Controls.Add(this.labelEmail);
            this.groupBox1.Controls.Add(this.txtEmail);
            this.groupBox1.Controls.Add(this.labelSalary);
            this.groupBox1.Controls.Add(this.txtSalary);
            this.groupBox1.Controls.Add(this.labelSpecialty);
            this.groupBox1.Controls.Add(this.txtSpecialty);
            this.groupBox1.Controls.Add(this.labelGender);
            this.groupBox1.Controls.Add(this.cmbGender);
            this.groupBox1.Controls.Add(this.labelStreet);
            this.groupBox1.Controls.Add(this.txtStreet);
            this.groupBox1.Controls.Add(this.labelCity);
            this.groupBox1.Controls.Add(this.txtCity);
            this.groupBox1.Controls.Add(this.labelState);
            this.groupBox1.Controls.Add(this.cmbState);
            this.groupBox1.Controls.Add(this.labelZip);
            this.groupBox1.Controls.Add(this.txtZip);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnClose);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(12, 82);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 426);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Doctor information";
            // 
            // txtDoctorID
            // 
            this.txtDoctorID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDoctorID.ContextMenuStrip = this.mnuContext;
            this.txtDoctorID.Location = new System.Drawing.Point(98, 50);
            this.txtDoctorID.MaxLength = 7;
            this.txtDoctorID.Name = "txtDoctorID";
            this.txtDoctorID.Size = new System.Drawing.Size(455, 23);
            this.txtDoctorID.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Indigo;
            this.btnSearch.ContextMenuStrip = this.mnuContext;
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.Indigo;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(570, 48);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(92, 30);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtFirstName
            // 
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirstName.ContextMenuStrip = this.mnuContext;
            this.txtFirstName.Location = new System.Drawing.Point(16, 120);
            this.txtFirstName.MaxLength = 25;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(220, 23);
            this.txtFirstName.TabIndex = 3;
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMiddleName.ContextMenuStrip = this.mnuContext;
            this.txtMiddleName.Location = new System.Drawing.Point(264, 120);
            this.txtMiddleName.MaxLength = 25;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(220, 23);
            this.txtMiddleName.TabIndex = 4;
            // 
            // txtLastName
            // 
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLastName.ContextMenuStrip = this.mnuContext;
            this.txtLastName.Location = new System.Drawing.Point(512, 120);
            this.txtLastName.MaxLength = 25;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(220, 23);
            this.txtLastName.TabIndex = 5;
            // 
            // dtpDOB
            // 
            this.dtpDOB.ContextMenuStrip = this.mnuContext;
            this.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDOB.Location = new System.Drawing.Point(16, 184);
            this.dtpDOB.Name = "dtpDOB";
            this.dtpDOB.Size = new System.Drawing.Size(220, 23);
            this.dtpDOB.TabIndex = 6;
            // 
            // txtCellPhone
            // 
            this.txtCellPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCellPhone.ContextMenuStrip = this.mnuContext;
            this.txtCellPhone.Location = new System.Drawing.Point(264, 184);
            this.txtCellPhone.MaxLength = 20;
            this.txtCellPhone.Name = "txtCellPhone";
            this.txtCellPhone.Size = new System.Drawing.Size(220, 23);
            this.txtCellPhone.TabIndex = 7;
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.ContextMenuStrip = this.mnuContext;
            this.txtEmail.Location = new System.Drawing.Point(512, 184);
            this.txtEmail.MaxLength = 50;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(220, 23);
            this.txtEmail.TabIndex = 8;
            // 
            // txtSalary
            // 
            this.txtSalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSalary.ContextMenuStrip = this.mnuContext;
            this.txtSalary.Location = new System.Drawing.Point(16, 248);
            this.txtSalary.MaxLength = 16;
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(220, 23);
            this.txtSalary.TabIndex = 9;
            // 
            // txtSpecialty
            // 
            this.txtSpecialty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSpecialty.ContextMenuStrip = this.mnuContext;
            this.txtSpecialty.Location = new System.Drawing.Point(264, 248);
            this.txtSpecialty.MaxLength = 30;
            this.txtSpecialty.Name = "txtSpecialty";
            this.txtSpecialty.Size = new System.Drawing.Size(220, 23);
            this.txtSpecialty.TabIndex = 10;
            // 
            // cmbGender
            // 
            this.cmbGender.ContextMenuStrip = this.mnuContext;
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Other"});
            this.cmbGender.Location = new System.Drawing.Point(512, 248);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(220, 23);
            this.cmbGender.TabIndex = 11;
            // 
            // txtStreet
            // 
            this.txtStreet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStreet.ContextMenuStrip = this.mnuContext;
            this.txtStreet.Location = new System.Drawing.Point(16, 312);
            this.txtStreet.MaxLength = 50;
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Size = new System.Drawing.Size(170, 23);
            this.txtStreet.TabIndex = 14;
            // 
            // txtCity
            // 
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.ContextMenuStrip = this.mnuContext;
            this.txtCity.Location = new System.Drawing.Point(202, 312);
            this.txtCity.MaxLength = 30;
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(170, 23);
            this.txtCity.TabIndex = 15;
            // 
            // cmbState
            // 
            this.cmbState.ContextMenuStrip = this.mnuContext;
            this.cmbState.DisplayMember = "Key";
            this.cmbState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbState.FormattingEnabled = true;
            this.cmbState.Items.AddRange(new object[] {
            ((object)(resources.GetObject("cmbState.Items"))),
            ((object)(resources.GetObject("cmbState.Items1"))),
            ((object)(resources.GetObject("cmbState.Items2"))),
            ((object)(resources.GetObject("cmbState.Items3"))),
            ((object)(resources.GetObject("cmbState.Items4"))),
            ((object)(resources.GetObject("cmbState.Items5"))),
            ((object)(resources.GetObject("cmbState.Items6"))),
            ((object)(resources.GetObject("cmbState.Items7"))),
            ((object)(resources.GetObject("cmbState.Items8"))),
            ((object)(resources.GetObject("cmbState.Items9"))),
            ((object)(resources.GetObject("cmbState.Items10"))),
            ((object)(resources.GetObject("cmbState.Items11"))),
            ((object)(resources.GetObject("cmbState.Items12"))),
            ((object)(resources.GetObject("cmbState.Items13"))),
            ((object)(resources.GetObject("cmbState.Items14"))),
            ((object)(resources.GetObject("cmbState.Items15"))),
            ((object)(resources.GetObject("cmbState.Items16"))),
            ((object)(resources.GetObject("cmbState.Items17"))),
            ((object)(resources.GetObject("cmbState.Items18"))),
            ((object)(resources.GetObject("cmbState.Items19"))),
            ((object)(resources.GetObject("cmbState.Items20"))),
            ((object)(resources.GetObject("cmbState.Items21"))),
            ((object)(resources.GetObject("cmbState.Items22"))),
            ((object)(resources.GetObject("cmbState.Items23"))),
            ((object)(resources.GetObject("cmbState.Items24"))),
            ((object)(resources.GetObject("cmbState.Items25"))),
            ((object)(resources.GetObject("cmbState.Items26"))),
            ((object)(resources.GetObject("cmbState.Items27"))),
            ((object)(resources.GetObject("cmbState.Items28"))),
            ((object)(resources.GetObject("cmbState.Items29"))),
            ((object)(resources.GetObject("cmbState.Items30"))),
            ((object)(resources.GetObject("cmbState.Items31"))),
            ((object)(resources.GetObject("cmbState.Items32"))),
            ((object)(resources.GetObject("cmbState.Items33"))),
            ((object)(resources.GetObject("cmbState.Items34"))),
            ((object)(resources.GetObject("cmbState.Items35"))),
            ((object)(resources.GetObject("cmbState.Items36"))),
            ((object)(resources.GetObject("cmbState.Items37"))),
            ((object)(resources.GetObject("cmbState.Items38"))),
            ((object)(resources.GetObject("cmbState.Items39"))),
            ((object)(resources.GetObject("cmbState.Items40"))),
            ((object)(resources.GetObject("cmbState.Items41"))),
            ((object)(resources.GetObject("cmbState.Items42"))),
            ((object)(resources.GetObject("cmbState.Items43"))),
            ((object)(resources.GetObject("cmbState.Items44"))),
            ((object)(resources.GetObject("cmbState.Items45"))),
            ((object)(resources.GetObject("cmbState.Items46"))),
            ((object)(resources.GetObject("cmbState.Items47"))),
            ((object)(resources.GetObject("cmbState.Items48"))),
            ((object)(resources.GetObject("cmbState.Items49")))});
            this.cmbState.Location = new System.Drawing.Point(388, 312);
            this.cmbState.Name = "cmbState";
            this.cmbState.Size = new System.Drawing.Size(170, 23);
            this.cmbState.TabIndex = 16;
            this.cmbState.ValueMember = "Value";
            // 
            // txtZip
            // 
            this.txtZip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtZip.ContextMenuStrip = this.mnuContext;
            this.txtZip.Location = new System.Drawing.Point(574, 312);
            this.txtZip.MaxLength = 7;
            this.txtZip.Name = "txtZip";
            this.txtZip.Size = new System.Drawing.Size(170, 23);
            this.txtZip.TabIndex = 17;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnDelete.ContextMenuStrip = this.mnuContext;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(16, 370);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(112, 32);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Text = "Delete Doctor";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.ContextMenuStrip = this.mnuContext;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(432, 370);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 32);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "Clear Form";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.ContextMenuStrip = this.mnuContext;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(548, 370);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 32);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Indigo;
            this.btnSave.ContextMenuStrip = this.mnuContext;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(644, 370);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(116, 32);
            this.btnSave.TabIndex = 21;
            this.btnSave.Text = "Save Changes";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // EditDoctor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.ContextMenuStrip = this.mnuContext;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.mnuHome);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.mnuHome;
            this.MaximizeBox = false;
            this.Name = "EditDoctor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Doctor";
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            this.mnuContext.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
        private System.Windows.Forms.ToolStripMenuItem mnuPhysicians;
        private System.Windows.Forms.ContextMenuStrip mnuContext;
        private System.Windows.Forms.ToolStripMenuItem mnuContextExit;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label labelFindDoctor;
        private System.Windows.Forms.Label labelDoctorID;
        private System.Windows.Forms.Label labelFirstName;
        private System.Windows.Forms.Label labelMiddleName;
        private System.Windows.Forms.Label labelLastName;
        private System.Windows.Forms.Label labelDOB;
        private System.Windows.Forms.Label labelCellPhone;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelSalary;
        private System.Windows.Forms.Label labelSpecialty;
        private System.Windows.Forms.Label labelGender;
        private System.Windows.Forms.Label labelStreet;
        private System.Windows.Forms.Label labelCity;
        private System.Windows.Forms.Label labelState;
        private System.Windows.Forms.Label labelZip;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtDoctorID;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.TextBox txtCellPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.TextBox txtSpecialty;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.TextBox txtStreet;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.ComboBox cmbState;
        private System.Windows.Forms.TextBox txtZip;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
    }
}
