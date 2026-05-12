namespace FinalProject60
{
    partial class ManageDoctors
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageDoctors));
            this.lblMD = new System.Windows.Forms.Label();
            this.gpbDoctorInfo = new System.Windows.Forms.GroupBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.cboSched = new System.Windows.Forms.ComboBox();
            this.clbDays = new System.Windows.Forms.CheckedListBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.cboSpecialization = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblPass = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblSchedule = new System.Windows.Forms.Label();
            this.lblWD = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.lblSpecialization = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.dgvDoctors = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            this.gpbDoctorInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMD
            // 
            this.lblMD.AutoSize = true;
            this.lblMD.BackColor = System.Drawing.Color.Transparent;
            this.lblMD.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMD.Location = new System.Drawing.Point(12, 9);
            this.lblMD.Name = "lblMD";
            this.lblMD.Size = new System.Drawing.Size(233, 38);
            this.lblMD.TabIndex = 48;
            this.lblMD.Text = "Manage Doctors";
            this.lblMD.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // gpbDoctorInfo
            // 
            this.gpbDoctorInfo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.gpbDoctorInfo.Controls.Add(this.txtPass);
            this.gpbDoctorInfo.Controls.Add(this.txtUsername);
            this.gpbDoctorInfo.Controls.Add(this.cboSched);
            this.gpbDoctorInfo.Controls.Add(this.clbDays);
            this.gpbDoctorInfo.Controls.Add(this.txtContact);
            this.gpbDoctorInfo.Controls.Add(this.cboSpecialization);
            this.gpbDoctorInfo.Controls.Add(this.txtName);
            this.gpbDoctorInfo.Controls.Add(this.btnClear);
            this.gpbDoctorInfo.Controls.Add(this.btnDelete);
            this.gpbDoctorInfo.Controls.Add(this.btnUpdate);
            this.gpbDoctorInfo.Controls.Add(this.btnAdd);
            this.gpbDoctorInfo.Controls.Add(this.lblPass);
            this.gpbDoctorInfo.Controls.Add(this.lblUsername);
            this.gpbDoctorInfo.Controls.Add(this.lblSchedule);
            this.gpbDoctorInfo.Controls.Add(this.lblWD);
            this.gpbDoctorInfo.Controls.Add(this.lblContact);
            this.gpbDoctorInfo.Controls.Add(this.lblSpecialization);
            this.gpbDoctorInfo.Controls.Add(this.lblName);
            this.gpbDoctorInfo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbDoctorInfo.Location = new System.Drawing.Point(19, 54);
            this.gpbDoctorInfo.Name = "gpbDoctorInfo";
            this.gpbDoctorInfo.Size = new System.Drawing.Size(387, 517);
            this.gpbDoctorInfo.TabIndex = 49;
            this.gpbDoctorInfo.TabStop = false;
            // 
            // txtPass
            // 
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPass.Location = new System.Drawing.Point(147, 388);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(220, 30);
            this.txtPass.TabIndex = 17;
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.Location = new System.Drawing.Point(147, 331);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(220, 30);
            this.txtUsername.TabIndex = 16;
            // 
            // cboSched
            // 
            this.cboSched.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSched.FormattingEnabled = true;
            this.cboSched.Items.AddRange(new object[] {
            "8:00 AM – 11:00 AM",
            "9:00 AM – 12:00 PM",
            "10:00 AM – 2:00 PM",
            "1:00 PM – 4:00 PM",
            "2:00 PM – 6:00 PM"});
            this.cboSched.Location = new System.Drawing.Point(147, 280);
            this.cboSched.Name = "cboSched";
            this.cboSched.Size = new System.Drawing.Size(220, 31);
            this.cboSched.TabIndex = 15;
            // 
            // clbDays
            // 
            this.clbDays.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbDays.FormattingEnabled = true;
            this.clbDays.Items.AddRange(new object[] {
            "Monday",
            "Tuesday",
            "Wednesday",
            "Thrusday",
            "Friday",
            "Saturday"});
            this.clbDays.Location = new System.Drawing.Point(147, 164);
            this.clbDays.Name = "clbDays";
            this.clbDays.Size = new System.Drawing.Size(220, 104);
            this.clbDays.TabIndex = 14;
            // 
            // txtContact
            // 
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContact.Location = new System.Drawing.Point(147, 124);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(220, 30);
            this.txtContact.TabIndex = 13;
            // 
            // cboSpecialization
            // 
            this.cboSpecialization.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSpecialization.FormattingEnabled = true;
            this.cboSpecialization.Items.AddRange(new object[] {
            "General Physician",
            "Pediatrician",
            "OB-Gynecologist",
            "Internal Medicine Physician"});
            this.cboSpecialization.Location = new System.Drawing.Point(147, 70);
            this.cboSpecialization.Name = "cboSpecialization";
            this.cboSpecialization.Size = new System.Drawing.Size(220, 31);
            this.cboSpecialization.TabIndex = 12;
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(147, 22);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(220, 30);
            this.txtName.TabIndex = 11;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(292, 454);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 41);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(191, 454);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(95, 41);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(90, 454);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(95, 41);
            this.btnUpdate.TabIndex = 8;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(9, 454);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 41);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Location = new System.Drawing.Point(6, 393);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(97, 25);
            this.lblPass.TabIndex = 6;
            this.lblPass.Text = "Password:";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(6, 332);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(102, 25);
            this.lblUsername.TabIndex = 5;
            this.lblUsername.Text = "Username:";
            // 
            // lblSchedule
            // 
            this.lblSchedule.AutoSize = true;
            this.lblSchedule.Location = new System.Drawing.Point(6, 280);
            this.lblSchedule.Name = "lblSchedule";
            this.lblSchedule.Size = new System.Drawing.Size(94, 25);
            this.lblSchedule.TabIndex = 4;
            this.lblSchedule.Text = "Schedule:";
            // 
            // lblWD
            // 
            this.lblWD.AutoSize = true;
            this.lblWD.Location = new System.Drawing.Point(6, 186);
            this.lblWD.Name = "lblWD";
            this.lblWD.Size = new System.Drawing.Size(136, 25);
            this.lblWD.TabIndex = 3;
            this.lblWD.Text = "Working Days:";
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(6, 129);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(83, 25);
            this.lblContact.TabIndex = 2;
            this.lblContact.Text = "Contact:";
            // 
            // lblSpecialization
            // 
            this.lblSpecialization.AutoSize = true;
            this.lblSpecialization.Location = new System.Drawing.Point(6, 76);
            this.lblSpecialization.Name = "lblSpecialization";
            this.lblSpecialization.Size = new System.Drawing.Size(135, 25);
            this.lblSpecialization.TabIndex = 1;
            this.lblSpecialization.Text = "Specialization:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(6, 27);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(67, 25);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // dgvDoctors
            // 
            this.dgvDoctors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoctors.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvDoctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoctors.Location = new System.Drawing.Point(425, 54);
            this.dgvDoctors.MultiSelect = false;
            this.dgvDoctors.Name = "dgvDoctors";
            this.dgvDoctors.ReadOnly = true;
            this.dgvDoctors.RowHeadersWidth = 51;
            this.dgvDoctors.RowTemplate.Height = 24;
            this.dgvDoctors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoctors.Size = new System.Drawing.Size(540, 487);
            this.dgvDoctors.TabIndex = 50;
            this.dgvDoctors.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDoctors_CellContentClick);
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(871, 545);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(94, 34);
            this.btnBack.TabIndex = 51;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // ManageDoctors
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(977, 583);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dgvDoctors);
            this.Controls.Add(this.gpbDoctorInfo);
            this.Controls.Add(this.lblMD);
            this.DoubleBuffered = true;
            this.Name = "ManageDoctors";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Doctors";
            this.Load += new System.EventHandler(this.ManageDoctors_Load);
            this.gpbDoctorInfo.ResumeLayout(false);
            this.gpbDoctorInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMD;
        private System.Windows.Forms.GroupBox gpbDoctorInfo;
        private System.Windows.Forms.Label lblWD;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.Label lblSpecialization;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblSchedule;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.ComboBox cboSpecialization;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.ComboBox cboSched;
        private System.Windows.Forms.CheckedListBox clbDays;
        private System.Windows.Forms.DataGridView dgvDoctors;
        private System.Windows.Forms.Button btnBack;
    }
}