namespace RentACar
{
    partial class frmAdminEditUser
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
            pnlTabEditUser = new TableLayoutPanel();
            lblName = new Label();
            txtFname = new TextBox();
            txtLname = new TextBox();
            pnlTabAddress = new TableLayoutPanel();
            txtCity = new TextBox();
            txtZipCode = new TextBox();
            lblAddress = new Label();
            lblEmail = new Label();
            txtStreetname = new TextBox();
            txtEmail = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            btnUpdateUser = new Button();
            btnCancel = new Button();
            lblStatus = new Label();
            lstStatus = new ListBox();
            pnlTabEditUser.SuspendLayout();
            pnlTabAddress.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTabEditUser
            // 
            pnlTabEditUser.BackColor = Color.FromArgb(244, 245, 247);
            pnlTabEditUser.ColumnCount = 3;
            pnlTabEditUser.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlTabEditUser.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabEditUser.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabEditUser.Controls.Add(lblName, 0, 0);
            pnlTabEditUser.Controls.Add(txtFname, 1, 0);
            pnlTabEditUser.Controls.Add(txtLname, 2, 0);
            pnlTabEditUser.Controls.Add(pnlTabAddress, 1, 1);
            pnlTabEditUser.Controls.Add(lblAddress, 0, 1);
            pnlTabEditUser.Controls.Add(lblEmail, 0, 2);
            pnlTabEditUser.Controls.Add(txtStreetname, 2, 1);
            pnlTabEditUser.Controls.Add(txtEmail, 1, 2);
            pnlTabEditUser.Controls.Add(lblRole, 0, 3);
            pnlTabEditUser.Controls.Add(cmbRole, 1, 3);
            pnlTabEditUser.Controls.Add(btnUpdateUser, 1, 5);
            pnlTabEditUser.Controls.Add(btnCancel, 0, 5);
            pnlTabEditUser.Controls.Add(lblStatus, 0, 4);
            pnlTabEditUser.Controls.Add(lstStatus, 1, 4);
            pnlTabEditUser.Dock = DockStyle.Fill;
            pnlTabEditUser.Location = new Point(0, 0);
            pnlTabEditUser.Name = "pnlTabEditUser";
            pnlTabEditUser.RowCount = 6;
            pnlTabEditUser.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            pnlTabEditUser.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            pnlTabEditUser.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            pnlTabEditUser.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            pnlTabEditUser.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            pnlTabEditUser.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            pnlTabEditUser.Size = new Size(1147, 471);
            pnlTabEditUser.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.Dock = DockStyle.Fill;
            lblName.Font = new Font("Segoe UI", 10.5F);
            lblName.ForeColor = Color.FromArgb(73, 80, 87);
            lblName.Location = new Point(3, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(223, 78);
            lblName.TabIndex = 0;
            lblName.Text = "Naam";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtFname
            // 
            txtFname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFname.BackColor = Color.White;
            txtFname.BorderStyle = BorderStyle.FixedSingle;
            txtFname.Font = new Font("Segoe UI", 11F);
            txtFname.ForeColor = Color.FromArgb(33, 37, 41);
            txtFname.Location = new Point(239, 23);
            txtFname.Margin = new Padding(10);
            txtFname.Name = "txtFname";
            txtFname.PlaceholderText = "Voornaam";
            txtFname.Size = new Size(438, 31);
            txtFname.TabIndex = 1;
            // 
            // txtLname
            // 
            txtLname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLname.BackColor = Color.White;
            txtLname.BorderStyle = BorderStyle.FixedSingle;
            txtLname.Font = new Font("Segoe UI", 11F);
            txtLname.ForeColor = Color.FromArgb(33, 37, 41);
            txtLname.Location = new Point(697, 23);
            txtLname.Margin = new Padding(10);
            txtLname.Name = "txtLname";
            txtLname.PlaceholderText = "Achternaam";
            txtLname.Size = new Size(440, 31);
            txtLname.TabIndex = 4;
            // 
            // pnlTabAddress
            // 
            pnlTabAddress.BackColor = Color.Transparent;
            pnlTabAddress.ColumnCount = 2;
            pnlTabAddress.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlTabAddress.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlTabAddress.Controls.Add(txtCity, 0, 0);
            pnlTabAddress.Controls.Add(txtZipCode, 1, 0);
            pnlTabAddress.Dock = DockStyle.Fill;
            pnlTabAddress.Location = new Point(232, 81);
            pnlTabAddress.Name = "pnlTabAddress";
            pnlTabAddress.RowCount = 1;
            pnlTabAddress.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlTabAddress.Size = new Size(452, 72);
            pnlTabAddress.TabIndex = 5;
            // 
            // txtCity
            // 
            txtCity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCity.BackColor = Color.White;
            txtCity.BorderStyle = BorderStyle.FixedSingle;
            txtCity.Font = new Font("Segoe UI", 11F);
            txtCity.ForeColor = Color.FromArgb(33, 37, 41);
            txtCity.Location = new Point(10, 20);
            txtCity.Margin = new Padding(10);
            txtCity.Name = "txtCity";
            txtCity.PlaceholderText = "Stad";
            txtCity.Size = new Size(206, 31);
            txtCity.TabIndex = 0;
            // 
            // txtZipCode
            // 
            txtZipCode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtZipCode.BackColor = Color.White;
            txtZipCode.BorderStyle = BorderStyle.FixedSingle;
            txtZipCode.Font = new Font("Segoe UI", 11F);
            txtZipCode.ForeColor = Color.FromArgb(33, 37, 41);
            txtZipCode.Location = new Point(236, 20);
            txtZipCode.Margin = new Padding(10);
            txtZipCode.Name = "txtZipCode";
            txtZipCode.PlaceholderText = "Postcode";
            txtZipCode.Size = new Size(206, 31);
            txtZipCode.TabIndex = 1;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Dock = DockStyle.Fill;
            lblAddress.Font = new Font("Segoe UI", 10.5F);
            lblAddress.ForeColor = Color.FromArgb(73, 80, 87);
            lblAddress.Location = new Point(3, 78);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(223, 78);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Adresgegevens:";
            lblAddress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 10.5F);
            lblEmail.ForeColor = Color.FromArgb(73, 80, 87);
            lblEmail.Location = new Point(3, 156);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(223, 78);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtStreetname
            // 
            txtStreetname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtStreetname.BackColor = Color.White;
            txtStreetname.BorderStyle = BorderStyle.FixedSingle;
            txtStreetname.Font = new Font("Segoe UI", 11F);
            txtStreetname.ForeColor = Color.FromArgb(33, 37, 41);
            txtStreetname.Location = new Point(697, 101);
            txtStreetname.Margin = new Padding(10);
            txtStreetname.Name = "txtStreetname";
            txtStreetname.PlaceholderText = "Straatnaam en huisnummer";
            txtStreetname.Size = new Size(440, 31);
            txtStreetname.TabIndex = 9;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.ForeColor = Color.FromArgb(33, 37, 41);
            txtEmail.Location = new Point(239, 179);
            txtEmail.Margin = new Padding(10);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email-adres";
            txtEmail.Size = new Size(438, 31);
            txtEmail.TabIndex = 10;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.BackColor = Color.Transparent;
            lblRole.Dock = DockStyle.Fill;
            lblRole.Font = new Font("Segoe UI", 10.5F);
            lblRole.ForeColor = Color.FromArgb(73, 80, 87);
            lblRole.Location = new Point(3, 234);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(223, 78);
            lblRole.TabIndex = 11;
            lblRole.Text = "Rol";
            lblRole.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbRole
            // 
            cmbRole.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbRole.BackColor = Color.White;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 11F);
            cmbRole.ForeColor = Color.FromArgb(33, 37, 41);
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(239, 258);
            cmbRole.Margin = new Padding(10);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(438, 33);
            cmbRole.TabIndex = 13;
            // 
            // btnUpdateUser
            // 
            btnUpdateUser.BackColor = Color.FromArgb(0, 120, 212);
            btnUpdateUser.Cursor = Cursors.Hand;
            btnUpdateUser.Dock = DockStyle.Fill;
            btnUpdateUser.FlatAppearance.BorderSize = 0;
            btnUpdateUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 138, 222);
            btnUpdateUser.FlatStyle = FlatStyle.Flat;
            btnUpdateUser.Font = new Font("Segoe UI", 10.5F);
            btnUpdateUser.ForeColor = Color.White;
            btnUpdateUser.Location = new Point(244, 405);
            btnUpdateUser.Margin = new Padding(15);
            btnUpdateUser.Name = "btnUpdateUser";
            btnUpdateUser.Size = new Size(428, 51);
            btnUpdateUser.TabIndex = 2;
            btnUpdateUser.Text = "Update gebruiker";
            btnUpdateUser.UseVisualStyleBackColor = false;
            btnUpdateUser.Click += btnUpdateUser_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Dock = DockStyle.Fill;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 139, 147);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.5F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(15, 405);
            btnCancel.Margin = new Padding(15);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(199, 51);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Annuleren";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 10.5F);
            lblStatus.ForeColor = Color.FromArgb(73, 80, 87);
            lblStatus.Location = new Point(3, 312);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(223, 78);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lstStatus
            // 
            lstStatus.BackColor = Color.White;
            lstStatus.BorderStyle = BorderStyle.FixedSingle;
            lstStatus.Font = new Font("Segoe UI", 10.5F);
            lstStatus.ForeColor = Color.FromArgb(33, 37, 41);
            lstStatus.FormattingEnabled = true;
            lstStatus.Location = new Point(239, 322);
            lstStatus.Margin = new Padding(10);
            lstStatus.Name = "lstStatus";
            lstStatus.Size = new Size(150, 62);
            lstStatus.TabIndex = 15;
            // 
            // frmAdminEditUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1147, 471);
            Controls.Add(pnlTabEditUser);
            Name = "frmAdminEditUser";
            Text = "Bewerk gebruiker";
            pnlTabEditUser.ResumeLayout(false);
            pnlTabEditUser.PerformLayout();
            pnlTabAddress.ResumeLayout(false);
            pnlTabAddress.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlTabEditUser;
        private Label lblName;
        private TextBox txtFname;
        private Button btnUpdateUser;
        private Button btnCancel;
        private TextBox txtLname;
        private TableLayoutPanel pnlTabAddress;
        private TextBox txtCity;
        private TextBox txtZipCode;
        private Label lblAddress;
        private Label lblEmail;
        private TextBox txtStreetname;
        private TextBox txtEmail;
        private Label lblRole;
        private ComboBox cmbRole;
        private Label lblStatus;
        private ListBox lstStatus;
    }
}