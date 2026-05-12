namespace FinalProject60
{
    partial class DoctorDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DoctorDashboard));
            this.lblDoctorDash = new System.Windows.Forms.Label();
            this.pnlDmenu = new System.Windows.Forms.Panel();
            this.btnViewRecord = new System.Windows.Forms.Button();
            this.pbViewRec = new System.Windows.Forms.PictureBox();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAddRecord = new System.Windows.Forms.Button();
            this.btnManageApp = new System.Windows.Forms.Button();
            this.pbDmenu = new System.Windows.Forms.PictureBox();
            this.pbLogOut = new System.Windows.Forms.PictureBox();
            this.pbAddRec = new System.Windows.Forms.PictureBox();
            this.pbManageApp = new System.Windows.Forms.PictureBox();
            this.pnlDmenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbViewRec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDmenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogOut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAddRec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageApp)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDoctorDash
            // 
            this.lblDoctorDash.AutoSize = true;
            this.lblDoctorDash.BackColor = System.Drawing.Color.Transparent;
            this.lblDoctorDash.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctorDash.Location = new System.Drawing.Point(372, 38);
            this.lblDoctorDash.Name = "lblDoctorDash";
            this.lblDoctorDash.Size = new System.Drawing.Size(303, 45);
            this.lblDoctorDash.TabIndex = 25;
            this.lblDoctorDash.Text = "Doctor Dashboard";
            this.lblDoctorDash.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlDmenu
            // 
            this.pnlDmenu.BackColor = System.Drawing.Color.LightSteelBlue;
            this.pnlDmenu.Controls.Add(this.btnViewRecord);
            this.pnlDmenu.Controls.Add(this.pbViewRec);
            this.pnlDmenu.Controls.Add(this.btnLogout);
            this.pnlDmenu.Controls.Add(this.btnAddRecord);
            this.pnlDmenu.Controls.Add(this.btnManageApp);
            this.pnlDmenu.Controls.Add(this.pbDmenu);
            this.pnlDmenu.Controls.Add(this.pbLogOut);
            this.pnlDmenu.Controls.Add(this.pbAddRec);
            this.pnlDmenu.Controls.Add(this.pbManageApp);
            this.pnlDmenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlDmenu.Location = new System.Drawing.Point(0, 0);
            this.pnlDmenu.Name = "pnlDmenu";
            this.pnlDmenu.Size = new System.Drawing.Size(228, 583);
            this.pnlDmenu.TabIndex = 26;
            // 
            // btnViewRecord
            // 
            this.btnViewRecord.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewRecord.Location = new System.Drawing.Point(75, 382);
            this.btnViewRecord.Name = "btnViewRecord";
            this.btnViewRecord.Size = new System.Drawing.Size(147, 61);
            this.btnViewRecord.TabIndex = 8;
            this.btnViewRecord.Text = "View Patient Record";
            this.btnViewRecord.UseVisualStyleBackColor = true;
            this.btnViewRecord.Click += new System.EventHandler(this.btnViewRecord_Click);
            // 
            // pbViewRec
            // 
            this.pbViewRec.BackColor = System.Drawing.Color.Transparent;
            this.pbViewRec.Image = ((System.Drawing.Image)(resources.GetObject("pbViewRec.Image")));
            this.pbViewRec.Location = new System.Drawing.Point(0, 365);
            this.pbViewRec.Name = "pbViewRec";
            this.pbViewRec.Size = new System.Drawing.Size(98, 98);
            this.pbViewRec.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbViewRec.TabIndex = 7;
            this.pbViewRec.TabStop = false;
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(75, 499);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(147, 61);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnAddRecord
            // 
            this.btnAddRecord.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRecord.Location = new System.Drawing.Point(75, 261);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(147, 61);
            this.btnAddRecord.TabIndex = 5;
            this.btnAddRecord.Text = "Add Record";
            this.btnAddRecord.UseVisualStyleBackColor = true;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            // 
            // btnManageApp
            // 
            this.btnManageApp.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageApp.Location = new System.Drawing.Point(75, 139);
            this.btnManageApp.Name = "btnManageApp";
            this.btnManageApp.Size = new System.Drawing.Size(147, 61);
            this.btnManageApp.TabIndex = 4;
            this.btnManageApp.Text = "Manage Appointments";
            this.btnManageApp.UseVisualStyleBackColor = true;
            this.btnManageApp.Click += new System.EventHandler(this.btnManageApp_Click);
            // 
            // pbDmenu
            // 
            this.pbDmenu.BackColor = System.Drawing.Color.Transparent;
            this.pbDmenu.Image = ((System.Drawing.Image)(resources.GetObject("pbDmenu.Image")));
            this.pbDmenu.Location = new System.Drawing.Point(0, 0);
            this.pbDmenu.Name = "pbDmenu";
            this.pbDmenu.Size = new System.Drawing.Size(80, 84);
            this.pbDmenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbDmenu.TabIndex = 3;
            this.pbDmenu.TabStop = false;
            // 
            // pbLogOut
            // 
            this.pbLogOut.BackColor = System.Drawing.Color.Transparent;
            this.pbLogOut.Image = ((System.Drawing.Image)(resources.GetObject("pbLogOut.Image")));
            this.pbLogOut.Location = new System.Drawing.Point(0, 482);
            this.pbLogOut.Name = "pbLogOut";
            this.pbLogOut.Size = new System.Drawing.Size(98, 98);
            this.pbLogOut.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogOut.TabIndex = 2;
            this.pbLogOut.TabStop = false;
            // 
            // pbAddRec
            // 
            this.pbAddRec.BackColor = System.Drawing.Color.Transparent;
            this.pbAddRec.Image = ((System.Drawing.Image)(resources.GetObject("pbAddRec.Image")));
            this.pbAddRec.Location = new System.Drawing.Point(0, 244);
            this.pbAddRec.Name = "pbAddRec";
            this.pbAddRec.Size = new System.Drawing.Size(98, 98);
            this.pbAddRec.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbAddRec.TabIndex = 1;
            this.pbAddRec.TabStop = false;
            // 
            // pbManageApp
            // 
            this.pbManageApp.BackColor = System.Drawing.Color.Transparent;
            this.pbManageApp.Image = ((System.Drawing.Image)(resources.GetObject("pbManageApp.Image")));
            this.pbManageApp.Location = new System.Drawing.Point(0, 119);
            this.pbManageApp.Name = "pbManageApp";
            this.pbManageApp.Size = new System.Drawing.Size(98, 98);
            this.pbManageApp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbManageApp.TabIndex = 0;
            this.pbManageApp.TabStop = false;
            // 
            // DoctorDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(977, 583);
            this.Controls.Add(this.pnlDmenu);
            this.Controls.Add(this.lblDoctorDash);
            this.DoubleBuffered = true;
            this.Name = "DoctorDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doctor Dashboard";
            this.pnlDmenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbViewRec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDmenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogOut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAddRec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageApp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDoctorDash;
        private System.Windows.Forms.Panel pnlDmenu;
        private System.Windows.Forms.PictureBox pbManageApp;
        private System.Windows.Forms.PictureBox pbDmenu;
        private System.Windows.Forms.PictureBox pbLogOut;
        private System.Windows.Forms.PictureBox pbAddRec;
        private System.Windows.Forms.Button btnManageApp;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnAddRecord;
        private System.Windows.Forms.Button btnViewRecord;
        private System.Windows.Forms.PictureBox pbViewRec;
    }
}