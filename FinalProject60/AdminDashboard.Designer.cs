namespace FinalProject60
{
    partial class AdminDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            this.pnlAmenu = new System.Windows.Forms.Panel();
            this.btnManageDoc = new System.Windows.Forms.Button();
            this.pbManageDoc = new System.Windows.Forms.PictureBox();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnViewApp = new System.Windows.Forms.Button();
            this.btnManagePatient = new System.Windows.Forms.Button();
            this.pbAmenu = new System.Windows.Forms.PictureBox();
            this.pbLogOut = new System.Windows.Forms.PictureBox();
            this.pbViewApp = new System.Windows.Forms.PictureBox();
            this.pbManagePatient = new System.Windows.Forms.PictureBox();
            this.lblAdminDash = new System.Windows.Forms.Label();
            this.pnlAmenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbManageDoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAmenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogOut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbViewApp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbManagePatient)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAmenu
            // 
            this.pnlAmenu.BackColor = System.Drawing.Color.LightSteelBlue;
            this.pnlAmenu.Controls.Add(this.btnManageDoc);
            this.pnlAmenu.Controls.Add(this.pbManageDoc);
            this.pnlAmenu.Controls.Add(this.btnLogout);
            this.pnlAmenu.Controls.Add(this.btnViewApp);
            this.pnlAmenu.Controls.Add(this.btnManagePatient);
            this.pnlAmenu.Controls.Add(this.pbAmenu);
            this.pnlAmenu.Controls.Add(this.pbLogOut);
            this.pnlAmenu.Controls.Add(this.pbViewApp);
            this.pnlAmenu.Controls.Add(this.pbManagePatient);
            this.pnlAmenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAmenu.Location = new System.Drawing.Point(0, 0);
            this.pnlAmenu.Name = "pnlAmenu";
            this.pnlAmenu.Size = new System.Drawing.Size(228, 583);
            this.pnlAmenu.TabIndex = 28;
            // 
            // btnManageDoc
            // 
            this.btnManageDoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageDoc.Location = new System.Drawing.Point(75, 381);
            this.btnManageDoc.Name = "btnManageDoc";
            this.btnManageDoc.Size = new System.Drawing.Size(147, 61);
            this.btnManageDoc.TabIndex = 8;
            this.btnManageDoc.Text = "Manage Doctors";
            this.btnManageDoc.UseVisualStyleBackColor = true;
            this.btnManageDoc.Click += new System.EventHandler(this.btnManageDoc_Click);
            // 
            // pbManageDoc
            // 
            this.pbManageDoc.BackColor = System.Drawing.Color.Transparent;
            this.pbManageDoc.Image = ((System.Drawing.Image)(resources.GetObject("pbManageDoc.Image")));
            this.pbManageDoc.Location = new System.Drawing.Point(0, 364);
            this.pbManageDoc.Name = "pbManageDoc";
            this.pbManageDoc.Size = new System.Drawing.Size(98, 98);
            this.pbManageDoc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbManageDoc.TabIndex = 7;
            this.pbManageDoc.TabStop = false;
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
            // btnViewApp
            // 
            this.btnViewApp.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewApp.Location = new System.Drawing.Point(75, 261);
            this.btnViewApp.Name = "btnViewApp";
            this.btnViewApp.Size = new System.Drawing.Size(147, 61);
            this.btnViewApp.TabIndex = 5;
            this.btnViewApp.Text = "View Appointments";
            this.btnViewApp.UseVisualStyleBackColor = true;
            this.btnViewApp.Click += new System.EventHandler(this.btnViewApp_Click);
            // 
            // btnManagePatient
            // 
            this.btnManagePatient.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManagePatient.Location = new System.Drawing.Point(75, 139);
            this.btnManagePatient.Name = "btnManagePatient";
            this.btnManagePatient.Size = new System.Drawing.Size(147, 61);
            this.btnManagePatient.TabIndex = 4;
            this.btnManagePatient.Text = "Manage Patients";
            this.btnManagePatient.UseVisualStyleBackColor = true;
            this.btnManagePatient.Click += new System.EventHandler(this.btnManagePatient_Click);
            // 
            // pbAmenu
            // 
            this.pbAmenu.BackColor = System.Drawing.Color.Transparent;
            this.pbAmenu.Image = ((System.Drawing.Image)(resources.GetObject("pbAmenu.Image")));
            this.pbAmenu.Location = new System.Drawing.Point(0, 0);
            this.pbAmenu.Name = "pbAmenu";
            this.pbAmenu.Size = new System.Drawing.Size(80, 84);
            this.pbAmenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbAmenu.TabIndex = 3;
            this.pbAmenu.TabStop = false;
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
            // pbViewApp
            // 
            this.pbViewApp.BackColor = System.Drawing.Color.Transparent;
            this.pbViewApp.Image = ((System.Drawing.Image)(resources.GetObject("pbViewApp.Image")));
            this.pbViewApp.Location = new System.Drawing.Point(0, 244);
            this.pbViewApp.Name = "pbViewApp";
            this.pbViewApp.Size = new System.Drawing.Size(98, 98);
            this.pbViewApp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbViewApp.TabIndex = 1;
            this.pbViewApp.TabStop = false;
            // 
            // pbManagePatient
            // 
            this.pbManagePatient.BackColor = System.Drawing.Color.Transparent;
            this.pbManagePatient.Image = ((System.Drawing.Image)(resources.GetObject("pbManagePatient.Image")));
            this.pbManagePatient.Location = new System.Drawing.Point(0, 119);
            this.pbManagePatient.Name = "pbManagePatient";
            this.pbManagePatient.Size = new System.Drawing.Size(98, 98);
            this.pbManagePatient.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbManagePatient.TabIndex = 0;
            this.pbManagePatient.TabStop = false;
            // 
            // lblAdminDash
            // 
            this.lblAdminDash.AutoSize = true;
            this.lblAdminDash.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminDash.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminDash.Location = new System.Drawing.Point(386, 39);
            this.lblAdminDash.Name = "lblAdminDash";
            this.lblAdminDash.Size = new System.Drawing.Size(299, 45);
            this.lblAdminDash.TabIndex = 27;
            this.lblAdminDash.Text = "Admin Dashboard";
            this.lblAdminDash.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(977, 583);
            this.Controls.Add(this.pnlAmenu);
            this.Controls.Add(this.lblAdminDash);
            this.DoubleBuffered = true;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.pnlAmenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbManageDoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAmenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogOut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbViewApp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbManagePatient)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlAmenu;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnViewApp;
        private System.Windows.Forms.Button btnManagePatient;
        private System.Windows.Forms.PictureBox pbAmenu;
        private System.Windows.Forms.PictureBox pbLogOut;
        private System.Windows.Forms.PictureBox pbViewApp;
        private System.Windows.Forms.PictureBox pbManagePatient;
        private System.Windows.Forms.Label lblAdminDash;
        private System.Windows.Forms.Button btnManageDoc;
        private System.Windows.Forms.PictureBox pbManageDoc;
    }
}