namespace RentACar
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlTabLogin = new TableLayoutPanel();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            pnlTabLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTabLogin
            // 
            pnlTabLogin.BackColor = Color.FromArgb(244, 245, 247);
            pnlTabLogin.ColumnCount = 3;
            pnlTabLogin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            pnlTabLogin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            pnlTabLogin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            pnlTabLogin.Controls.Add(lblEmail, 1, 0);
            pnlTabLogin.Controls.Add(txtEmail, 1, 1);
            pnlTabLogin.Controls.Add(lblPassword, 1, 2);
            pnlTabLogin.Controls.Add(txtPassword, 1, 3);
            pnlTabLogin.Controls.Add(btnLogin, 1, 4);
            pnlTabLogin.Controls.Add(btnRegister, 2, 4);
            pnlTabLogin.Dock = DockStyle.Fill;
            pnlTabLogin.Location = new Point(0, 0);
            pnlTabLogin.Name = "pnlTabLogin";
            pnlTabLogin.RowCount = 5;
            pnlTabLogin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabLogin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabLogin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabLogin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabLogin.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            pnlTabLogin.Size = new Size(1190, 525);
            pnlTabLogin.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 10.5F);
            lblEmail.ForeColor = Color.FromArgb(73, 80, 87);
            lblEmail.Location = new Point(399, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(390, 105);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            lblEmail.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.ForeColor = Color.FromArgb(33, 37, 41);
            txtEmail.Location = new Point(406, 142);
            txtEmail.Margin = new Padding(10);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(376, 34);
            txtEmail.TabIndex = 2;
            txtEmail.KeyDown += LoginWithEnter;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Dock = DockStyle.Fill;
            lblPassword.Font = new Font("Segoe UI", 10.5F);
            lblPassword.ForeColor = Color.FromArgb(73, 80, 87);
            lblPassword.Location = new Point(399, 210);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(390, 105);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Wachtwoord:";
            lblPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.ForeColor = Color.FromArgb(33, 37, 41);
            txtPassword.Location = new Point(406, 352);
            txtPassword.Margin = new Padding(10);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(376, 34);
            txtPassword.TabIndex = 3;
            txtPassword.KeyDown += LoginWithEnter;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 120, 212);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Dock = DockStyle.Fill;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 138, 222);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(411, 435);
            btnLogin.Margin = new Padding(15);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(366, 75);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(108, 117, 125);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Dock = DockStyle.Fill;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 139, 147);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10.5F);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(807, 435);
            btnRegister.Margin = new Padding(15);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(368, 75);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Geen account? Registreer";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1190, 525);
            Controls.Add(pnlTabLogin);
            Name = "frmLogin";
            Text = "Log in";
            pnlTabLogin.ResumeLayout(false);
            pnlTabLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlTabLogin;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
    }
}