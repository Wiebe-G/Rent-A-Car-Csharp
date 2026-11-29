namespace RentACar
{
    partial class frmUserProfile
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTabProfile = new TableLayoutPanel();
            lblName = new Label();
            txtFname = new TextBox();
            txtLname = new TextBox();
            lblAddress = new Label();
            pnlTabAddress = new TableLayoutPanel();
            txtCity = new TextBox();
            txtZipCode = new TextBox();
            txtStreetname = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            txtPasswordConfirm = new TextBox();
            btnEdit = new Button();
            btnCancel = new Button();
            pnlTabProfile.SuspendLayout();
            pnlTabAddress.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTabProfile
            // 
            pnlTabProfile.BackColor = Color.FromArgb(244, 245, 247);
            pnlTabProfile.ColumnCount = 3;
            pnlTabProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlTabProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabProfile.Controls.Add(lblName, 0, 0);
            pnlTabProfile.Controls.Add(txtFname, 1, 0);
            pnlTabProfile.Controls.Add(txtLname, 2, 0);
            pnlTabProfile.Controls.Add(lblAddress, 0, 1);
            pnlTabProfile.Controls.Add(pnlTabAddress, 1, 1);
            pnlTabProfile.Controls.Add(txtStreetname, 2, 1);
            pnlTabProfile.Controls.Add(lblEmail, 0, 2);
            pnlTabProfile.Controls.Add(txtEmail, 1, 2);
            pnlTabProfile.Controls.Add(lblPassword, 0, 3);
            pnlTabProfile.Controls.Add(txtPassword, 1, 3);
            pnlTabProfile.Controls.Add(txtPasswordConfirm, 2, 3);
            pnlTabProfile.Controls.Add(btnEdit, 1, 4);
            pnlTabProfile.Controls.Add(btnCancel, 2, 4);
            pnlTabProfile.Dock = DockStyle.Fill;
            pnlTabProfile.Location = new Point(0, 0);
            pnlTabProfile.Name = "pnlTabProfile";
            pnlTabProfile.RowCount = 5;
            pnlTabProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabProfile.Size = new Size(1116, 461);
            pnlTabProfile.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.BackColor = Color.Transparent;
            lblName.Dock = DockStyle.Fill;
            lblName.Font = new Font("Segoe UI", 10.5F);
            lblName.ForeColor = Color.FromArgb(73, 80, 87);
            lblName.Name = "lblName";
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
            txtFname.Margin = new Padding(10);
            txtFname.Name = "txtFname";
            txtFname.PlaceholderText = "Voornaam";
            txtFname.TabIndex = 1;
            // 
            // txtLname
            // 
            txtLname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLname.BackColor = Color.White;
            txtLname.BorderStyle = BorderStyle.FixedSingle;
            txtLname.Font = new Font("Segoe UI", 11F);
            txtLname.ForeColor = Color.FromArgb(33, 37, 41);
            txtLname.Margin = new Padding(10);
            txtLname.Name = "txtLname";
            txtLname.PlaceholderText = "Achternaam";
            txtLname.TabIndex = 2;
            // 
            // lblAddress
            // 
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Dock = DockStyle.Fill;
            lblAddress.Font = new Font("Segoe UI", 10.5F);
            lblAddress.ForeColor = Color.FromArgb(73, 80, 87);
            lblAddress.Name = "lblAddress";
            lblAddress.TabIndex = 3;
            lblAddress.Text = "Adresgegevens:";
            lblAddress.TextAlign = ContentAlignment.MiddleCenter;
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
            pnlTabAddress.Name = "pnlTabAddress";
            pnlTabAddress.RowCount = 1;
            pnlTabAddress.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabAddress.TabIndex = 4;
            // 
            // txtCity
            // 
            txtCity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCity.BackColor = Color.White;
            txtCity.BorderStyle = BorderStyle.FixedSingle;
            txtCity.Font = new Font("Segoe UI", 11F);
            txtCity.ForeColor = Color.FromArgb(33, 37, 41);
            txtCity.Margin = new Padding(10);
            txtCity.Name = "txtCity";
            txtCity.PlaceholderText = "Stad";
            txtCity.TabIndex = 0;
            // 
            // txtZipCode
            // 
            txtZipCode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtZipCode.BackColor = Color.White;
            txtZipCode.BorderStyle = BorderStyle.FixedSingle;
            txtZipCode.Font = new Font("Segoe UI", 11F);
            txtZipCode.ForeColor = Color.FromArgb(33, 37, 41);
            txtZipCode.Margin = new Padding(10);
            txtZipCode.Name = "txtZipCode";
            txtZipCode.PlaceholderText = "Postcode";
            txtZipCode.TabIndex = 1;
            // 
            // txtStreetname
            // 
            txtStreetname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtStreetname.BackColor = Color.White;
            txtStreetname.BorderStyle = BorderStyle.FixedSingle;
            txtStreetname.Font = new Font("Segoe UI", 11F);
            txtStreetname.ForeColor = Color.FromArgb(33, 37, 41);
            txtStreetname.Margin = new Padding(10);
            txtStreetname.Name = "txtStreetname";
            txtStreetname.PlaceholderText = "Straatnaam en huisnummer";
            txtStreetname.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 10.5F);
            lblEmail.ForeColor = Color.FromArgb(73, 80, 87);
            lblEmail.Name = "lblEmail";
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.ForeColor = Color.FromArgb(33, 37, 41);
            txtEmail.Margin = new Padding(10);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email-adres";
            txtEmail.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Dock = DockStyle.Fill;
            lblPassword.Font = new Font("Segoe UI", 10.5F);
            lblPassword.ForeColor = Color.FromArgb(73, 80, 87);
            lblPassword.Name = "lblPassword";
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Nieuw wachtwoord";
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.FromArgb(33, 37, 41);
            txtPassword.Margin = new Padding(10);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Nieuw wachtwoord (optioneel)";
            txtPassword.TabIndex = 9;
            // 
            // txtPasswordConfirm
            // 
            txtPasswordConfirm.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPasswordConfirm.BackColor = Color.White;
            txtPasswordConfirm.BorderStyle = BorderStyle.FixedSingle;
            txtPasswordConfirm.Font = new Font("Segoe UI", 11F);
            txtPasswordConfirm.ForeColor = Color.FromArgb(33, 37, 41);
            txtPasswordConfirm.Margin = new Padding(10);
            txtPasswordConfirm.Name = "txtPasswordConfirm";
            txtPasswordConfirm.PasswordChar = '*';
            txtPasswordConfirm.PlaceholderText = "Bevestig nieuw wachtwoord";
            txtPasswordConfirm.TabIndex = 10;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(0, 120, 212);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Dock = DockStyle.Fill;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 138, 222);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.5F);
            btnEdit.ForeColor = Color.White;
            btnEdit.Margin = new Padding(15);
            btnEdit.Name = "btnEdit";
            btnEdit.TabIndex = 11;
            btnEdit.Text = "Bewerken";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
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
            btnCancel.Margin = new Padding(15);
            btnCancel.Name = "btnCancel";
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Annuleren";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // frmUserProfile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1116, 461);
            Controls.Add(pnlTabProfile);
            Name = "frmUserProfile";
            Text = "Mijn profiel";
            pnlTabProfile.ResumeLayout(false);
            pnlTabProfile.PerformLayout();
            pnlTabAddress.ResumeLayout(false);
            pnlTabAddress.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlTabProfile;
        private Label lblName;
        private TextBox txtFname;
        private TextBox txtLname;
        private Label lblAddress;
        private TableLayoutPanel pnlTabAddress;
        private TextBox txtCity;
        private TextBox txtZipCode;
        private TextBox txtStreetname;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private TextBox txtPasswordConfirm;
        private Button btnEdit;
        private Button btnCancel;
    }
}