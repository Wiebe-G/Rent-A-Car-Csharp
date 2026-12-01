namespace RentACar
{
    partial class frmAdmin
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
            pnlTabLayoutAdmin = new TableLayoutPanel();
            pnlTabTopBarAdmin = new TableLayoutPanel();
            btnLogout = new Button();
            btnBack = new Button();
            spltAdminLayout = new SplitContainer();
            pnlTabSideBarAdmin = new TableLayoutPanel();
            btnMenuCars = new Button();
            btnMenuInvoices = new Button();
            btnMenuCustomers = new Button();
            btnMenuEmployees = new Button();
            btnMenuStock = new Button();
            btnMenuPlanning = new Button();
            btnMenuDashboard = new Button();
            btnMenuOpeningTimes = new Button();
            btnMenuLogs = new Button();
            pnlTabLayoutAdmin.SuspendLayout();
            pnlTabTopBarAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spltAdminLayout).BeginInit();
            spltAdminLayout.Panel1.SuspendLayout();
            spltAdminLayout.Panel2.SuspendLayout();
            spltAdminLayout.SuspendLayout();
            pnlTabSideBarAdmin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTabLayoutAdmin
            // 
            pnlTabLayoutAdmin.BackColor = Color.FromArgb(244, 245, 247);
            pnlTabLayoutAdmin.ColumnCount = 1;
            pnlTabLayoutAdmin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabLayoutAdmin.Controls.Add(pnlTabTopBarAdmin, 0, 0);
            pnlTabLayoutAdmin.Controls.Add(spltAdminLayout, 0, 1);
            pnlTabLayoutAdmin.Dock = DockStyle.Fill;
            pnlTabLayoutAdmin.Location = new Point(0, 0);
            pnlTabLayoutAdmin.Margin = new Padding(0);
            pnlTabLayoutAdmin.Name = "pnlTabLayoutAdmin";
            pnlTabLayoutAdmin.RowCount = 2;
            pnlTabLayoutAdmin.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            pnlTabLayoutAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabLayoutAdmin.Size = new Size(1162, 478);
            pnlTabLayoutAdmin.TabIndex = 0;
            // 
            // pnlTabTopBarAdmin
            // 
            pnlTabTopBarAdmin.BackColor = Color.White;
            pnlTabTopBarAdmin.ColumnCount = 3;
            pnlTabTopBarAdmin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
            pnlTabTopBarAdmin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabTopBarAdmin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            pnlTabTopBarAdmin.Controls.Add(btnLogout, 2, 0);
            pnlTabTopBarAdmin.Controls.Add(btnBack, 0, 0);
            pnlTabTopBarAdmin.Dock = DockStyle.Fill;
            pnlTabTopBarAdmin.Location = new Point(0, 0);
            pnlTabTopBarAdmin.Margin = new Padding(0);
            pnlTabTopBarAdmin.Name = "pnlTabTopBarAdmin";
            pnlTabTopBarAdmin.Padding = new Padding(12, 10, 12, 10);
            pnlTabTopBarAdmin.RowCount = 1;
            pnlTabTopBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabTopBarAdmin.Size = new Size(1162, 64);
            pnlTabTopBarAdmin.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(200, 40, 50);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 70, 80);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.5F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(990, 13);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(154, 38);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Log uit";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(108, 117, 125);
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Fill;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 139, 147);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.5F);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(15, 13);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(274, 38);
            btnBack.TabIndex = 1;
            btnBack.Text = "Terug naar medewerkers paneel";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // spltAdminLayout
            // 
            spltAdminLayout.BackColor = Color.FromArgb(45, 45, 48);
            spltAdminLayout.Dock = DockStyle.Fill;
            spltAdminLayout.Location = new Point(0, 64);
            spltAdminLayout.Margin = new Padding(0);
            spltAdminLayout.Name = "spltAdminLayout";
            // 
            // spltAdminLayout.Panel1
            // 
            spltAdminLayout.Panel1.BackColor = Color.FromArgb(45, 45, 48);
            spltAdminLayout.Panel1.Controls.Add(pnlTabSideBarAdmin);
            spltAdminLayout.Panel1MinSize = 15;
            // 
            // spltAdminLayout.Panel2
            // 
            spltAdminLayout.Panel2.BackColor = Color.FromArgb(244, 245, 247);
            spltAdminLayout.Panel2MinSize = 35;
            spltAdminLayout.Size = new Size(1162, 414);
            spltAdminLayout.SplitterDistance = 260;
            spltAdminLayout.TabIndex = 1;
            // 
            // pnlTabSideBarAdmin
            // 
            pnlTabSideBarAdmin.BackColor = Color.FromArgb(45, 45, 48);
            pnlTabSideBarAdmin.ColumnCount = 1;
            pnlTabSideBarAdmin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabSideBarAdmin.Controls.Add(btnMenuCars, 0, 0);
            pnlTabSideBarAdmin.Controls.Add(btnMenuInvoices, 0, 1);
            pnlTabSideBarAdmin.Controls.Add(btnMenuCustomers, 0, 2);
            pnlTabSideBarAdmin.Controls.Add(btnMenuEmployees, 0, 3);
            pnlTabSideBarAdmin.Controls.Add(btnMenuStock, 0, 4);
            pnlTabSideBarAdmin.Controls.Add(btnMenuPlanning, 0, 5);
            pnlTabSideBarAdmin.Controls.Add(btnMenuDashboard, 0, 6);
            pnlTabSideBarAdmin.Controls.Add(btnMenuOpeningTimes, 0, 7);
            pnlTabSideBarAdmin.Controls.Add(btnMenuLogs, 0, 8);
            pnlTabSideBarAdmin.Dock = DockStyle.Fill;
            pnlTabSideBarAdmin.Location = new Point(0, 0);
            pnlTabSideBarAdmin.Margin = new Padding(0);
            pnlTabSideBarAdmin.Name = "pnlTabSideBarAdmin";
            pnlTabSideBarAdmin.Padding = new Padding(0, 8, 0, 8);
            pnlTabSideBarAdmin.RowCount = 9;
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            pnlTabSideBarAdmin.Size = new Size(260, 414);
            pnlTabSideBarAdmin.TabIndex = 0;
            // 
            // btnMenuCars
            // 
            btnMenuCars.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuCars.Cursor = Cursors.Hand;
            btnMenuCars.Dock = DockStyle.Fill;
            btnMenuCars.FlatAppearance.BorderSize = 0;
            btnMenuCars.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuCars.FlatStyle = FlatStyle.Flat;
            btnMenuCars.Font = new Font("Segoe UI", 10.5F);
            btnMenuCars.ForeColor = Color.White;
            btnMenuCars.Location = new Point(0, 8);
            btnMenuCars.Margin = new Padding(0);
            btnMenuCars.Name = "btnMenuCars";
            btnMenuCars.Padding = new Padding(24, 0, 0, 0);
            btnMenuCars.Size = new Size(260, 44);
            btnMenuCars.TabIndex = 0;
            btnMenuCars.Text = "Auto's ";
            btnMenuCars.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuCars.UseVisualStyleBackColor = false;
            btnMenuCars.Click += ShowCorrectMenu;
            // 
            // btnMenuInvoices
            // 
            btnMenuInvoices.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuInvoices.Cursor = Cursors.Hand;
            btnMenuInvoices.Dock = DockStyle.Fill;
            btnMenuInvoices.FlatAppearance.BorderSize = 0;
            btnMenuInvoices.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuInvoices.FlatStyle = FlatStyle.Flat;
            btnMenuInvoices.Font = new Font("Segoe UI", 10.5F);
            btnMenuInvoices.ForeColor = Color.White;
            btnMenuInvoices.Location = new Point(0, 52);
            btnMenuInvoices.Margin = new Padding(0);
            btnMenuInvoices.Name = "btnMenuInvoices";
            btnMenuInvoices.Padding = new Padding(24, 0, 0, 0);
            btnMenuInvoices.Size = new Size(260, 44);
            btnMenuInvoices.TabIndex = 1;
            btnMenuInvoices.Text = "Facturen";
            btnMenuInvoices.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuInvoices.UseVisualStyleBackColor = false;
            btnMenuInvoices.Click += ShowCorrectMenu;
            // 
            // btnMenuCustomers
            // 
            btnMenuCustomers.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuCustomers.Cursor = Cursors.Hand;
            btnMenuCustomers.Dock = DockStyle.Fill;
            btnMenuCustomers.FlatAppearance.BorderSize = 0;
            btnMenuCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuCustomers.FlatStyle = FlatStyle.Flat;
            btnMenuCustomers.Font = new Font("Segoe UI", 10.5F);
            btnMenuCustomers.ForeColor = Color.White;
            btnMenuCustomers.Location = new Point(0, 96);
            btnMenuCustomers.Margin = new Padding(0);
            btnMenuCustomers.Name = "btnMenuCustomers";
            btnMenuCustomers.Padding = new Padding(24, 0, 0, 0);
            btnMenuCustomers.Size = new Size(260, 44);
            btnMenuCustomers.TabIndex = 2;
            btnMenuCustomers.Text = "Klanten";
            btnMenuCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuCustomers.UseVisualStyleBackColor = false;
            btnMenuCustomers.Click += ShowCorrectMenu;
            // 
            // btnMenuEmployees
            // 
            btnMenuEmployees.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuEmployees.Cursor = Cursors.Hand;
            btnMenuEmployees.Dock = DockStyle.Fill;
            btnMenuEmployees.FlatAppearance.BorderSize = 0;
            btnMenuEmployees.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuEmployees.FlatStyle = FlatStyle.Flat;
            btnMenuEmployees.Font = new Font("Segoe UI", 10.5F);
            btnMenuEmployees.ForeColor = Color.White;
            btnMenuEmployees.Location = new Point(0, 140);
            btnMenuEmployees.Margin = new Padding(0);
            btnMenuEmployees.Name = "btnMenuEmployees";
            btnMenuEmployees.Padding = new Padding(24, 0, 0, 0);
            btnMenuEmployees.Size = new Size(260, 44);
            btnMenuEmployees.TabIndex = 3;
            btnMenuEmployees.Text = "Medewerkers";
            btnMenuEmployees.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuEmployees.UseVisualStyleBackColor = false;
            btnMenuEmployees.Click += ShowCorrectMenu;
            // 
            // btnMenuStock
            // 
            btnMenuStock.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuStock.Cursor = Cursors.Hand;
            btnMenuStock.Dock = DockStyle.Fill;
            btnMenuStock.FlatAppearance.BorderSize = 0;
            btnMenuStock.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuStock.FlatStyle = FlatStyle.Flat;
            btnMenuStock.Font = new Font("Segoe UI", 10.5F);
            btnMenuStock.ForeColor = Color.White;
            btnMenuStock.Location = new Point(0, 184);
            btnMenuStock.Margin = new Padding(0);
            btnMenuStock.Name = "btnMenuStock";
            btnMenuStock.Padding = new Padding(24, 0, 0, 0);
            btnMenuStock.Size = new Size(260, 44);
            btnMenuStock.TabIndex = 4;
            btnMenuStock.Text = "Voorraad en reserveringen";
            btnMenuStock.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuStock.UseVisualStyleBackColor = false;
            btnMenuStock.Click += ShowCorrectMenu;
            // 
            // btnMenuPlanning
            // 
            btnMenuPlanning.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuPlanning.Cursor = Cursors.Hand;
            btnMenuPlanning.Dock = DockStyle.Fill;
            btnMenuPlanning.FlatAppearance.BorderSize = 0;
            btnMenuPlanning.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuPlanning.FlatStyle = FlatStyle.Flat;
            btnMenuPlanning.Font = new Font("Segoe UI", 10.5F);
            btnMenuPlanning.ForeColor = Color.White;
            btnMenuPlanning.Location = new Point(0, 228);
            btnMenuPlanning.Margin = new Padding(0);
            btnMenuPlanning.Name = "btnMenuPlanning";
            btnMenuPlanning.Padding = new Padding(24, 0, 0, 0);
            btnMenuPlanning.Size = new Size(260, 44);
            btnMenuPlanning.TabIndex = 5;
            btnMenuPlanning.Text = "Roosters";
            btnMenuPlanning.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuPlanning.UseVisualStyleBackColor = false;
            btnMenuPlanning.Click += ShowCorrectMenu;
            // 
            // btnMenuDashboard
            // 
            btnMenuDashboard.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuDashboard.Cursor = Cursors.Hand;
            btnMenuDashboard.Dock = DockStyle.Fill;
            btnMenuDashboard.FlatAppearance.BorderSize = 0;
            btnMenuDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuDashboard.FlatStyle = FlatStyle.Flat;
            btnMenuDashboard.Font = new Font("Segoe UI", 10.5F);
            btnMenuDashboard.ForeColor = Color.White;
            btnMenuDashboard.Location = new Point(0, 272);
            btnMenuDashboard.Margin = new Padding(0);
            btnMenuDashboard.Name = "btnMenuDashboard";
            btnMenuDashboard.Padding = new Padding(24, 0, 0, 0);
            btnMenuDashboard.Size = new Size(260, 44);
            btnMenuDashboard.TabIndex = 6;
            btnMenuDashboard.Text = "Prestatie dashboard";
            btnMenuDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuDashboard.UseVisualStyleBackColor = false;
            btnMenuDashboard.Click += ShowCorrectMenu;
            // 
            // btnMenuOpeningTimes
            // 
            btnMenuOpeningTimes.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuOpeningTimes.Cursor = Cursors.Hand;
            btnMenuOpeningTimes.Dock = DockStyle.Fill;
            btnMenuOpeningTimes.FlatAppearance.BorderSize = 0;
            btnMenuOpeningTimes.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuOpeningTimes.FlatStyle = FlatStyle.Flat;
            btnMenuOpeningTimes.Font = new Font("Segoe UI", 10.5F);
            btnMenuOpeningTimes.ForeColor = Color.White;
            btnMenuOpeningTimes.Location = new Point(0, 316);
            btnMenuOpeningTimes.Margin = new Padding(0);
            btnMenuOpeningTimes.Name = "btnMenuOpeningTimes";
            btnMenuOpeningTimes.Padding = new Padding(24, 0, 0, 0);
            btnMenuOpeningTimes.Size = new Size(260, 44);
            btnMenuOpeningTimes.TabIndex = 7;
            btnMenuOpeningTimes.Text = "Openingstijden";
            btnMenuOpeningTimes.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuOpeningTimes.UseVisualStyleBackColor = false;
            btnMenuOpeningTimes.Click += ShowCorrectMenu;
            // 
            // btnMenuLogs
            // 
            btnMenuLogs.BackColor = Color.FromArgb(45, 45, 48);
            btnMenuLogs.Cursor = Cursors.Hand;
            btnMenuLogs.Dock = DockStyle.Fill;
            btnMenuLogs.FlatAppearance.BorderSize = 0;
            btnMenuLogs.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnMenuLogs.FlatStyle = FlatStyle.Flat;
            btnMenuLogs.Font = new Font("Segoe UI", 10.5F);
            btnMenuLogs.ForeColor = Color.White;
            btnMenuLogs.Location = new Point(0, 360);
            btnMenuLogs.Margin = new Padding(0);
            btnMenuLogs.Name = "btnMenuLogs";
            btnMenuLogs.Padding = new Padding(24, 0, 0, 0);
            btnMenuLogs.Size = new Size(260, 46);
            btnMenuLogs.TabIndex = 8;
            btnMenuLogs.Text = "Logs";
            btnMenuLogs.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuLogs.UseVisualStyleBackColor = false;
            btnMenuLogs.Click += ShowCorrectMenu;
            // 
            // frmAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1162, 478);
            Controls.Add(pnlTabLayoutAdmin);
            Name = "frmAdmin";
            Text = "Admin paneel";
            pnlTabLayoutAdmin.ResumeLayout(false);
            pnlTabTopBarAdmin.ResumeLayout(false);
            spltAdminLayout.Panel1.ResumeLayout(false);
            spltAdminLayout.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spltAdminLayout).EndInit();
            spltAdminLayout.ResumeLayout(false);
            pnlTabSideBarAdmin.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlTabLayoutAdmin;
        private TableLayoutPanel pnlTabTopBarAdmin;
        private Button btnLogout;
        private Button btnBack;
        private SplitContainer spltAdminLayout;
        private TableLayoutPanel pnlTabSideBarAdmin;
        private Button btnMenuCars;
        private Button btnMenuInvoices;
        private Button btnMenuCustomers;
        private Button btnMenuEmployees;
        private Button btnMenuStock;
        private Button btnMenuPlanning;
        private Button btnMenuDashboard;
        private Button btnMenuOpeningTimes;
        private Button btnMenuLogs;
    }
}