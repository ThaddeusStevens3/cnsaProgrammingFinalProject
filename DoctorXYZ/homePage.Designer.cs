namespace DoctorXYZ
{
    partial class frmHome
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
            this.pnlHome = new System.Windows.Forms.Panel();
            this.lblTitleHome = new System.Windows.Forms.Label();
            this.btnPhys = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnRefills = new System.Windows.Forms.Button();
            this.btnToPrescriptions = new System.Windows.Forms.Button();
            this.btnToPatients = new System.Windows.Forms.Button();
            this.mnuHome = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileHome = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPatients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrescriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefills = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhysicians = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuContext = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuContextExit = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.mnuHome.SuspendLayout();
            this.mnuContext.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHome
            // 
            this.pnlHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.pnlHome.Controls.Add(this.lblTitleHome);
            this.pnlHome.Controls.Add(this.btnPhys);
            this.pnlHome.Controls.Add(this.pictureBox1);
            this.pnlHome.Controls.Add(this.btnRefills);
            this.pnlHome.Controls.Add(this.btnToPrescriptions);
            this.pnlHome.Controls.Add(this.btnToPatients);
            this.pnlHome.Controls.Add(this.mnuHome);
            this.pnlHome.Location = new System.Drawing.Point(12, 12);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(760, 426);
            this.pnlHome.TabIndex = 1;
            // 
            // lblTitleHome
            // 
            this.lblTitleHome.AutoSize = true;
            this.lblTitleHome.BackColor = System.Drawing.Color.Transparent;
            this.lblTitleHome.Font = new System.Drawing.Font("Georgia", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleHome.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTitleHome.Location = new System.Drawing.Point(298, 24);
            this.lblTitleHome.Name = "lblTitleHome";
            this.lblTitleHome.Size = new System.Drawing.Size(235, 56);
            this.lblTitleHome.TabIndex = 0;
            this.lblTitleHome.Text = "Louis MD";
            this.lblTitleHome.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // btnPhys
            // 
            this.btnPhys.BackColor = System.Drawing.Color.Indigo;
            this.btnPhys.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnPhys.Location = new System.Drawing.Point(26, 222);
            this.btnPhys.Name = "btnPhys";
            this.btnPhys.Size = new System.Drawing.Size(94, 86);
            this.btnPhys.TabIndex = 7;
            this.btnPhys.Text = "Physician";
            this.btnPhys.UseVisualStyleBackColor = false;
            this.btnPhys.Click += new System.EventHandler(this.btnPhys_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox1.Image = global::DoctorXYZ.Properties.Resources.d2;
            this.pictureBox1.Location = new System.Drawing.Point(198, 49);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(398, 399);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // btnRefills
            // 
            this.btnRefills.BackColor = System.Drawing.Color.Indigo;
            this.btnRefills.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnRefills.Location = new System.Drawing.Point(26, 314);
            this.btnRefills.Name = "btnRefills";
            this.btnRefills.Size = new System.Drawing.Size(94, 93);
            this.btnRefills.TabIndex = 3;
            this.btnRefills.Text = "Refills";
            this.btnRefills.UseVisualStyleBackColor = false;
            this.btnRefills.Click += new System.EventHandler(this.btnRefills_Click);
            // 
            // btnToPrescriptions
            // 
            this.btnToPrescriptions.BackColor = System.Drawing.Color.Indigo;
            this.btnToPrescriptions.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnToPrescriptions.Location = new System.Drawing.Point(26, 130);
            this.btnToPrescriptions.Name = "btnToPrescriptions";
            this.btnToPrescriptions.Size = new System.Drawing.Size(94, 86);
            this.btnToPrescriptions.TabIndex = 2;
            this.btnToPrescriptions.Text = "Prescriptions";
            this.btnToPrescriptions.UseVisualStyleBackColor = false;
            this.btnToPrescriptions.Click += new System.EventHandler(this.btnToPrescriptions_Click);
            // 
            // btnToPatients
            // 
            this.btnToPatients.BackColor = System.Drawing.Color.Indigo;
            this.btnToPatients.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnToPatients.Location = new System.Drawing.Point(26, 38);
            this.btnToPatients.Name = "btnToPatients";
            this.btnToPatients.Size = new System.Drawing.Size(94, 86);
            this.btnToPatients.TabIndex = 1;
            this.btnToPatients.Text = "Patients";
            this.btnToPatients.UseVisualStyleBackColor = false;
            this.btnToPatients.Click += new System.EventHandler(this.btnToPatients_Click);
            // 
            // mnuHome
            // 
            this.mnuHome.BackColor = System.Drawing.Color.Indigo;
            this.mnuHome.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuPatients,
            this.mnuPrescriptions,
            this.mnuRefills,
            this.mnuPhysicians});
            this.mnuHome.Location = new System.Drawing.Point(0, 0);
            this.mnuHome.Name = "mnuHome";
            this.mnuHome.Size = new System.Drawing.Size(760, 24);
            this.mnuHome.TabIndex = 5;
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
            this.mnuFile.Click += new System.EventHandler(this.mnuFile_Click);
            // 
            // mnuFileExit
            // 
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(107, 22);
            this.mnuFileExit.Text = "&Exit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            // 
            // mnuFileHome
            // 
            this.mnuFileHome.Name = "mnuFileHome";
            this.mnuFileHome.Size = new System.Drawing.Size(107, 22);
            this.mnuFileHome.Text = "&Home";
            this.mnuFileHome.Click += new System.EventHandler(this.mnuFileHome_Click);
            // 
            // mnuPatients
            // 
            this.mnuPatients.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuPatients.Name = "mnuPatients";
            this.mnuPatients.Size = new System.Drawing.Size(61, 20);
            this.mnuPatients.Text = "&Patients";
            this.mnuPatients.ToolTipText = "Navigate to the patient page.";
            // 
            // mnuPrescriptions
            // 
            this.mnuPrescriptions.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuPrescriptions.Name = "mnuPrescriptions";
            this.mnuPrescriptions.Size = new System.Drawing.Size(87, 20);
            this.mnuPrescriptions.Text = "&Prescriptions";
            this.mnuPrescriptions.ToolTipText = "Navigate to the prescription page.";
            // 
            // mnuRefills
            // 
            this.mnuRefills.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.mnuRefills.Name = "mnuRefills";
            this.mnuRefills.Size = new System.Drawing.Size(50, 20);
            this.mnuRefills.Text = "&Refills";
            this.mnuRefills.ToolTipText = "Navviate to the Refills Page.";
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
            this.mnuContextExit.Click += new System.EventHandler(this.mnuContextExit_Click);
            // 
            // frmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ContextMenuStrip = this.mnuContext;
            this.Controls.Add(this.pnlHome);
            this.Name = "frmHome";
            this.Text = "frmHome";
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.mnuHome.ResumeLayout(false);
            this.mnuHome.PerformLayout();
            this.mnuContext.ResumeLayout(false);
            this.ResumeLayout(false);

        }


        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.Button btnRefills;
        private System.Windows.Forms.Button btnToPrescriptions;
        private System.Windows.Forms.Button btnToPatients;
        private System.Windows.Forms.Label lblTitleHome;
        private System.Windows.Forms.MenuStrip mnuHome;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ContextMenuStrip mnuContext;
        private System.Windows.Forms.ToolStripMenuItem mnuContextExit;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripMenuItem mnuPatients;
        private System.Windows.Forms.ToolStripMenuItem mnuPrescriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuRefills;
        private System.Windows.Forms.ToolStripMenuItem mnuFileHome;
        private System.Windows.Forms.Button btnPhys;
        private System.Windows.Forms.ToolStripMenuItem mnuPhysicians;
    }
}
