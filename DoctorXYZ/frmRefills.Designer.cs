namespace DoctorXYZ
{
    partial class Form2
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
            this.pnlHome = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblTitleRefills = new System.Windows.Forms.Label();
            this.btnAddRefill = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnEditRefill = new System.Windows.Forms.Button();
            this.pnlHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHome
            // 
            this.pnlHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(240)))), ((int)(((byte)(194)))));
            this.pnlHome.Controls.Add(this.btnEditRefill);
            this.pnlHome.Controls.Add(this.btnHome);
            this.pnlHome.Controls.Add(this.btnAddRefill);
            this.pnlHome.Controls.Add(this.dataGridView1);
            this.pnlHome.Controls.Add(this.lblTitleRefills);
            this.pnlHome.Location = new System.Drawing.Point(125, 65);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(551, 320);
            this.pnlHome.TabIndex = 4;
            this.pnlHome.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHome_Paint);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(28, 77);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(366, 217);
            this.dataGridView1.TabIndex = 14;
            // 
            // lblTitleRefills
            // 
            this.lblTitleRefills.AutoSize = true;
            this.lblTitleRefills.BackColor = System.Drawing.Color.Transparent;
            this.lblTitleRefills.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTitleRefills.Location = new System.Drawing.Point(237, 41);
            this.lblTitleRefills.Name = "lblTitleRefills";
            this.lblTitleRefills.Size = new System.Drawing.Size(35, 13);
            this.lblTitleRefills.TabIndex = 2;
            this.lblTitleRefills.Text = "Refills";
            // 
            // btnAddRefill
            // 
            this.btnAddRefill.Location = new System.Drawing.Point(441, 104);
            this.btnAddRefill.Name = "btnAddRefill";
            this.btnAddRefill.Size = new System.Drawing.Size(75, 23);
            this.btnAddRefill.TabIndex = 15;
            this.btnAddRefill.Text = "Add Refill";
            this.btnAddRefill.UseVisualStyleBackColor = true;
            this.btnAddRefill.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnHome
            // 
            this.btnHome.Location = new System.Drawing.Point(441, 239);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(75, 23);
            this.btnHome.TabIndex = 16;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnEditRefill
            // 
            this.btnEditRefill.Location = new System.Drawing.Point(441, 152);
            this.btnEditRefill.Name = "btnEditRefill";
            this.btnEditRefill.Size = new System.Drawing.Size(75, 49);
            this.btnEditRefill.TabIndex = 12;
            this.btnEditRefill.Text = "Edit Refill";
            this.btnEditRefill.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlHome);
            this.Name = "Form2";
            this.Text = "frmRefills";
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblTitleRefills;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnAddRefill;
        private System.Windows.Forms.Button btnEditRefill;
    }
}