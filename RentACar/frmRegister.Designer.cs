namespace RentACar
{
    partial class frmRegister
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
            pnlTabRegister = new TableLayoutPanel();
            lblName = new Label();
            txtFname = new TextBox();
            btnRegister = new Button();
            btnLoginForm = new Button();
            txtLname = new TextBox();
            pnlTabAddress = new TableLayoutPanel();
            txtCity = new TextBox();
            txtZipCode = new TextBox();
            lblAddress = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            txtStreetname = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            txtPasswordConfirm = new TextBox();
            pnlTabRegister.SuspendLayout();
            pnlTabAddress.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTabRegister
            // 
            pnlTabRegister.BackColor = Color.FromArgb(244, 245, 247);
            pnlTabRegister.ColumnCount = 3;
            pnlTabRegister.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlTabRegister.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabRegister.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabRegister.Controls.Add(lblName, 0, 0);
            pnlTabRegister.Controls.Add(txtFname, 1, 0);
            pnlTabRegister.Controls.Add(btnRegister, 1, 4);
            pnlTabRegister.Controls.Add(btnLoginForm, 2, 4);
            pnlTabRegister.Controls.Add(txtLname, 2, 0);
            pnlTabRegister.Controls.Add(pnlTabAddress, 1, 1);
            pnlTabRegister.Controls.Add(lblAddress, 0, 1);
            pnlTabRegister.Controls.Add(lblEmail, 0, 2);
            pnlTabRegister.Controls.Add(lblPassword, 0, 3);
            pnlTabRegister.Controls.Add(txtStreetname, 2, 1);
            pnlTabRegister.Controls.Add(txtEmail, 1, 2);
            pnlTabRegister.Controls.Add(txtPassword, 1, 3);
            pnlTabRegister.Controls.Add(txtPasswordConfirm, 2, 3);
            pnlTabRegister.Dock = DockStyle.Fill;
            pnlTabRegister.Location = new Point(0, 0);
            pnlTabRegister.Name = "pnlTabRegister";
            pnlTabRegister.RowCount = 5;
            pnlTabRegister.RowStyles.Add(new RowStyle(SizeType.Percent, 19.9999962F));
            pnlTabRegister.RowStyles.Add(new RowStyle(SizeType.Percent, 20.0000038F));
            pnlTabRegister.RowStyles.Add(new RowStyle(SizeType.Percent, 20.0000038F));
            pnlTabRegister.RowStyles.Add(new RowStyle(SizeType.Percent, 20.0000038F));
            pnlTabRegister.RowStyles.Add(new RowStyle(SizeType.Percent, 19.9999962F));
            pnlTabRegister.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            pnlTabRegister.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            pnlTabRegister.Size = new Size(1116, 461);
            pnlTabRegister.TabIndex = 0;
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
            lblName.Size = new Size(217, 92);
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
            txtFname.Location = new Point(233, 31);
            txtFname.Margin = new Padding(10);
            txtFname.Name = "txtFname";
            txtFname.PlaceholderText = "Voornaam";
            txtFname.Size = new Size(426, 31);
            txtFname.TabIndex = 1;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(0, 120, 212);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Dock = DockStyle.Fill;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 138, 222);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10.5F);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(238, 383);
            btnRegister.Margin = new Padding(15);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(416, 63);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Registreer";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnLoginForm
            // 
            btnLoginForm.BackColor = Color.FromArgb(108, 117, 125);
            btnLoginForm.Cursor = Cursors.Hand;
            btnLoginForm.Dock = DockStyle.Fill;
            btnLoginForm.FlatAppearance.BorderSize = 0;
            btnLoginForm.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 139, 147);
            btnLoginForm.FlatStyle = FlatStyle.Flat;
            btnLoginForm.Font = new Font("Segoe UI", 10.5F);
            btnLoginForm.ForeColor = Color.White;
            btnLoginForm.Location = new Point(684, 383);
            btnLoginForm.Margin = new Padding(15);
            btnLoginForm.Name = "btnLoginForm";
            btnLoginForm.Size = new Size(417, 63);
            btnLoginForm.TabIndex = 3;
            btnLoginForm.Text = "Al een account? Log in";
            btnLoginForm.UseVisualStyleBackColor = false;
            // 
            // txtLname
            // 
            txtLname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLname.BackColor = Color.White;
            txtLname.BorderStyle = BorderStyle.FixedSingle;
            txtLname.Font = new Font("Segoe UI", 11F);
            txtLname.ForeColor = Color.FromArgb(33, 37, 41);
            txtLname.Location = new Point(679, 31);
            txtLname.Margin = new Padding(10);
            txtLname.Name = "txtLname";
            txtLname.PlaceholderText = "Achternaam";
            txtLname.Size = new Size(427, 31);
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
            pnlTabAddress.Location = new Point(226, 95);
            pnlTabAddress.Name = "pnlTabAddress";
            pnlTabAddress.RowCount = 1;
            pnlTabAddress.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlTabAddress.Size = new Size(440, 86);
            pnlTabAddress.TabIndex = 5;
            // 
            // txtCity
            // 
            txtCity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCity.BackColor = Color.White;
            txtCity.BorderStyle = BorderStyle.FixedSingle;
            txtCity.Font = new Font("Segoe UI", 11F);
            txtCity.ForeColor = Color.FromArgb(33, 37, 41);
            txtCity.Location = new Point(10, 27);
            txtCity.Margin = new Padding(10);
            txtCity.Name = "txtCity";
            txtCity.PlaceholderText = "Stad";
            txtCity.Size = new Size(200, 31);
            txtCity.TabIndex = 0;
            // 
            // txtZipCode
            // 
            txtZipCode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtZipCode.BackColor = Color.White;
            txtZipCode.BorderStyle = BorderStyle.FixedSingle;
            txtZipCode.Font = new Font("Segoe UI", 11F);
            txtZipCode.ForeColor = Color.FromArgb(33, 37, 41);
            txtZipCode.Location = new Point(230, 27);
            txtZipCode.Margin = new Padding(10);
            txtZipCode.Name = "txtZipCode";
            txtZipCode.PlaceholderText = "Postcode";
            txtZipCode.Size = new Size(200, 31);
            txtZipCode.TabIndex = 1;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Dock = DockStyle.Fill;
            lblAddress.Font = new Font("Segoe UI", 10.5F);
            lblAddress.ForeColor = Color.FromArgb(73, 80, 87);
            lblAddress.Location = new Point(3, 92);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(217, 92);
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
            lblEmail.Location = new Point(3, 184);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(217, 92);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Dock = DockStyle.Fill;
            lblPassword.Font = new Font("Segoe UI", 10.5F);
            lblPassword.ForeColor = Color.FromArgb(73, 80, 87);
            lblPassword.Location = new Point(3, 276);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(217, 92);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Wachtwoord";
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtStreetname
            // 
            txtStreetname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtStreetname.BackColor = Color.White;
            txtStreetname.BorderStyle = BorderStyle.FixedSingle;
            txtStreetname.Font = new Font("Segoe UI", 11F);
            txtStreetname.ForeColor = Color.FromArgb(33, 37, 41);
            txtStreetname.Location = new Point(679, 123);
            txtStreetname.Margin = new Padding(10);
            txtStreetname.Name = "txtStreetname";
            txtStreetname.PlaceholderText = "Straatnaam en huisnummer";
            txtStreetname.Size = new Size(427, 31);
            txtStreetname.TabIndex = 9;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.ForeColor = Color.FromArgb(33, 37, 41);
            txtEmail.Location = new Point(233, 215);
            txtEmail.Margin = new Padding(10);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email-adres";
            txtEmail.Size = new Size(426, 31);
            txtEmail.TabIndex = 10;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.FromArgb(33, 37, 41);
            txtPassword.Location = new Point(233, 307);
            txtPassword.Margin = new Padding(10);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Wachtwoord";
            txtPassword.Size = new Size(426, 31);
            txtPassword.TabIndex = 11;
            // 
            // txtPasswordConfirm
            // 
            txtPasswordConfirm.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPasswordConfirm.BackColor = Color.White;
            txtPasswordConfirm.BorderStyle = BorderStyle.FixedSingle;
            txtPasswordConfirm.Font = new Font("Segoe UI", 11F);
            txtPasswordConfirm.ForeColor = Color.FromArgb(33, 37, 41);
            txtPasswordConfirm.Location = new Point(679, 307);
            txtPasswordConfirm.Margin = new Padding(10);
            txtPasswordConfirm.Name = "txtPasswordConfirm";
            txtPasswordConfirm.PasswordChar = '*';
            txtPasswordConfirm.PlaceholderText = "Bevestig wachtwoord";
            txtPasswordConfirm.Size = new Size(427, 31);
            txtPasswordConfirm.TabIndex = 12;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1116, 461);
            Controls.Add(pnlTabRegister);
            Name = "frmRegister";
            Text = "Maak een account aan";
            pnlTabRegister.ResumeLayout(false);
            pnlTabRegister.PerformLayout();
            pnlTabAddress.ResumeLayout(false);
            pnlTabAddress.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlTabRegister;
        private Label lblName;
        private TextBox txtFname;
        private TextBox txtLname;
        private TableLayoutPanel pnlTabAddress;
        private Button btnRegister;
        private Button btnLoginForm;
        private Label lblAddress;
        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtCity;
        private TextBox txtZipCode;
        private TextBox txtStreetname;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtPasswordConfirm;
    }
}