namespace RentACar
{
    partial class frmEmployee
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternateStyle = new DataGridViewCellStyle();
            pnlTabLayoutEmployeeForm = new TableLayoutPanel();
            pnlEmployeeSidebar = new TableLayoutPanel();
            lblEmployeeHeader = new Label();
            btnFleet = new Button();
            btnCustomers = new Button();
            btnDayOverview = new Button();
            btnReservations = new Button();
            btnSchedule = new Button();
            btnOpeningHours = new Button();
            btnOpenAdminPanel = new Button();
            btnBack = new Button();
            btnLogout = new Button();
            pnlEmployeeContent = new TableLayoutPanel();
            pnlTabTopBarEmployee = new TableLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblStatusFilter = new Label();
            cmbStatusFilter = new ComboBox();
            btnAddCar = new Button();
            btnEditCar = new Button();
            btnSetCarOutOfService = new Button();
            btnDeleteCar = new Button();
            dgvCars = new DataGridView();
            pnlTabLayoutEmployeeForm.SuspendLayout();
            pnlEmployeeSidebar.SuspendLayout();
            pnlEmployeeContent.SuspendLayout();
            pnlTabTopBarEmployee.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCars).BeginInit();
            SuspendLayout();
            //
            // pnlTabLayoutEmployeeForm
            // 
            pnlTabLayoutEmployeeForm.BackColor = Color.FromArgb(244, 245, 247);
            pnlTabLayoutEmployeeForm.ColumnCount = 2;
            pnlTabLayoutEmployeeForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 235F));
            pnlTabLayoutEmployeeForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabLayoutEmployeeForm.Controls.Add(pnlEmployeeSidebar, 0, 0);
            pnlTabLayoutEmployeeForm.Controls.Add(pnlEmployeeContent, 1, 0);
            pnlTabLayoutEmployeeForm.Dock = DockStyle.Fill;
            pnlTabLayoutEmployeeForm.Location = new Point(0, 0);
            pnlTabLayoutEmployeeForm.Margin = new Padding(0);
            pnlTabLayoutEmployeeForm.Name = "pnlTabLayoutEmployeeForm";
            pnlTabLayoutEmployeeForm.RowCount = 1;
            pnlTabLayoutEmployeeForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabLayoutEmployeeForm.Size = new Size(1440, 820);
            pnlTabLayoutEmployeeForm.TabIndex = 0;
            //
            // pnlEmployeeSidebar
            // 
            pnlEmployeeSidebar.BackColor = Color.FromArgb(45, 45, 48);
            pnlEmployeeSidebar.ColumnCount = 1;
            pnlEmployeeSidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlEmployeeSidebar.Controls.Add(lblEmployeeHeader, 0, 0);
            pnlEmployeeSidebar.Controls.Add(btnFleet, 0, 1);
            pnlEmployeeSidebar.Controls.Add(btnCustomers, 0, 2);
            pnlEmployeeSidebar.Controls.Add(btnDayOverview, 0, 3);
            pnlEmployeeSidebar.Controls.Add(btnReservations, 0, 4);
            pnlEmployeeSidebar.Controls.Add(btnSchedule, 0, 5);
            pnlEmployeeSidebar.Controls.Add(btnOpeningHours, 0, 6);
            pnlEmployeeSidebar.Controls.Add(btnOpenAdminPanel, 0, 7);
            pnlEmployeeSidebar.Controls.Add(btnBack, 0, 9);
            pnlEmployeeSidebar.Controls.Add(btnLogout, 0, 10);
            pnlEmployeeSidebar.Dock = DockStyle.Fill;
            pnlEmployeeSidebar.Location = new Point(0, 0);
            pnlEmployeeSidebar.Margin = new Padding(0);
            pnlEmployeeSidebar.Name = "pnlEmployeeSidebar";
            pnlEmployeeSidebar.Padding = new Padding(0, 24, 0, 0);
            pnlEmployeeSidebar.RowCount = 6;
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pnlEmployeeSidebar.Size = new Size(220, 700);
            pnlEmployeeSidebar.TabIndex = 0;
            //
            // lblEmployeeHeader
            //
            lblEmployeeHeader.Dock = DockStyle.Fill;
            lblEmployeeHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmployeeHeader.ForeColor = Color.FromArgb(30, 41, 59);
            lblEmployeeHeader.Margin = new Padding(4, 0, 4, 8);
            lblEmployeeHeader.Name = "lblEmployeeHeader";
            lblEmployeeHeader.Text = "Medewerkerspaneel";
            lblEmployeeHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnFleet
            // 
            btnFleet.BackColor = Color.FromArgb(45, 45, 48);
            btnFleet.Cursor = Cursors.Hand;
            btnFleet.Dock = DockStyle.Fill;
            btnFleet.FlatAppearance.BorderSize = 0;
            btnFleet.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnFleet.FlatStyle = FlatStyle.Flat;
            btnFleet.Font = new Font("Segoe UI", 10.5F);
            btnFleet.ForeColor = Color.White;
            btnFleet.Location = new Point(0, 24);
            btnFleet.Margin = new Padding(0);
            btnFleet.Name = "btnFleet";
            btnFleet.Padding = new Padding(24, 0, 0, 0);
            btnFleet.Size = new Size(220, 56);
            btnFleet.TabIndex = 0;
            btnFleet.Text = "Wagenpark";
            btnFleet.TextAlign = ContentAlignment.MiddleLeft;
            btnFleet.UseVisualStyleBackColor = false;
            btnFleet.Click += btnFleet_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.FromArgb(45, 45, 48);
            btnCustomers.Cursor = Cursors.Hand;
            btnCustomers.Dock = DockStyle.Fill;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI", 10.5F);
            btnCustomers.ForeColor = Color.White;
            btnCustomers.Location = new Point(0, 80);
            btnCustomers.Margin = new Padding(0);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Padding = new Padding(24, 0, 0, 0);
            btnCustomers.Size = new Size(220, 56);
            btnCustomers.TabIndex = 1;
            btnCustomers.Text = "Klanten";
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnDayOverview
            // 
            btnDayOverview.BackColor = Color.FromArgb(45, 45, 48);
            btnDayOverview.Cursor = Cursors.Hand;
            btnDayOverview.Dock = DockStyle.Fill;
            btnDayOverview.FlatAppearance.BorderSize = 0;
            btnDayOverview.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnDayOverview.FlatStyle = FlatStyle.Flat;
            btnDayOverview.Font = new Font("Segoe UI", 10.5F);
            btnDayOverview.ForeColor = Color.White;
            btnDayOverview.Location = new Point(0, 136);
            btnDayOverview.Margin = new Padding(0);
            btnDayOverview.Name = "btnDayOverview";
            btnDayOverview.Padding = new Padding(24, 0, 0, 0);
            btnDayOverview.Size = new Size(220, 56);
            btnDayOverview.TabIndex = 2;
            btnDayOverview.Text = "Dagoverzicht";
            btnDayOverview.TextAlign = ContentAlignment.MiddleLeft;
            btnDayOverview.UseVisualStyleBackColor = false;
            btnDayOverview.Click += btnDayOverview_Click;
            // 
            // btnOpeningHours
            // 
            btnOpeningHours.BackColor = Color.FromArgb(45, 45, 48);
            btnOpeningHours.Cursor = Cursors.Hand;
            btnOpeningHours.Dock = DockStyle.Fill;
            btnOpeningHours.FlatAppearance.BorderSize = 0;
            btnOpeningHours.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnOpeningHours.FlatStyle = FlatStyle.Flat;
            btnOpeningHours.Font = new Font("Segoe UI", 10.5F);
            btnOpeningHours.ForeColor = Color.White;
            btnOpeningHours.Location = new Point(0, 192);
            btnOpeningHours.Margin = new Padding(0);
            btnOpeningHours.Name = "btnOpeningHours";
            btnOpeningHours.Padding = new Padding(24, 0, 0, 0);
            btnOpeningHours.Size = new Size(220, 56);
            btnOpeningHours.TabIndex = 3;
            btnOpeningHours.Text = "Openingstijden";
            btnOpeningHours.TextAlign = ContentAlignment.MiddleLeft;
            btnOpeningHours.UseVisualStyleBackColor = false;
            btnOpeningHours.Click += btnOpeningHours_Click;
            // 
            // btnOpenAdminPanel
            // 
            btnOpenAdminPanel.BackColor = Color.FromArgb(45, 45, 48);
            btnOpenAdminPanel.Cursor = Cursors.Hand;
            btnOpenAdminPanel.Dock = DockStyle.Fill;
            btnOpenAdminPanel.FlatAppearance.BorderSize = 0;
            btnOpenAdminPanel.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnOpenAdminPanel.FlatStyle = FlatStyle.Flat;
            btnOpenAdminPanel.Font = new Font("Segoe UI", 10.5F);
            btnOpenAdminPanel.ForeColor = Color.White;
            btnOpenAdminPanel.Location = new Point(0, 248);
            btnOpenAdminPanel.Margin = new Padding(0);
            btnOpenAdminPanel.Name = "btnOpenAdminPanel";
            btnOpenAdminPanel.Padding = new Padding(24, 0, 0, 0);
            btnOpenAdminPanel.Size = new Size(220, 56);
            btnOpenAdminPanel.TabIndex = 4;
            btnOpenAdminPanel.Text = "Admin";
            btnOpenAdminPanel.TextAlign = ContentAlignment.MiddleLeft;
            btnOpenAdminPanel.UseVisualStyleBackColor = false;
            btnOpenAdminPanel.Visible = false;
            //
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(45, 45, 48);
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Fill;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.5F);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(0, 304);
            btnBack.Margin = new Padding(0);
            btnBack.Name = "btnBack";
            btnBack.Padding = new Padding(24, 0, 0, 0);
            btnBack.Size = new Size(220, 56);
            btnBack.TabIndex = 5;
            btnBack.Text = "Terug";
            btnBack.TextAlign = ContentAlignment.MiddleLeft;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlEmployeeContent
            // 
            pnlEmployeeContent.BackColor = Color.Transparent;
            pnlEmployeeContent.ColumnCount = 1;
            pnlEmployeeContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlEmployeeContent.Controls.Add(pnlTabTopBarEmployee, 0, 0);
            pnlEmployeeContent.Controls.Add(dgvCars, 0, 1);
            pnlEmployeeContent.Dock = DockStyle.Fill;
            pnlEmployeeContent.Location = new Point(220, 0);
            pnlEmployeeContent.Margin = new Padding(0);
            pnlEmployeeContent.Name = "pnlEmployeeContent";
            pnlEmployeeContent.Padding = new Padding(24);
            pnlEmployeeContent.RowCount = 2;
            pnlEmployeeContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            pnlEmployeeContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlEmployeeContent.Size = new Size(1180, 700);
            pnlEmployeeContent.TabIndex = 1;
            //
            // pnlTabTopBarEmployee
            // 
            pnlTabTopBarEmployee.BackColor = Color.White;
            pnlTabTopBarEmployee.ColumnCount = 8;
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            pnlTabTopBarEmployee.Controls.Add(lblSearch, 0, 0);
            pnlTabTopBarEmployee.Controls.Add(txtSearch, 1, 0);
            pnlTabTopBarEmployee.Controls.Add(lblStatusFilter, 2, 0);
            pnlTabTopBarEmployee.Controls.Add(cmbStatusFilter, 3, 0);
            pnlTabTopBarEmployee.Controls.Add(btnAddCar, 4, 0);
            pnlTabTopBarEmployee.Controls.Add(btnEditCar, 5, 0);
            pnlTabTopBarEmployee.Controls.Add(btnSetCarOutOfService, 6, 0);
            pnlTabTopBarEmployee.Controls.Add(btnDeleteCar, 7, 0);
            pnlTabTopBarEmployee.Dock = DockStyle.Fill;
            pnlTabTopBarEmployee.Location = new Point(24, 24);
            pnlTabTopBarEmployee.Margin = new Padding(0, 0, 0, 12);
            pnlTabTopBarEmployee.Name = "pnlTabTopBarEmployee";
            pnlTabTopBarEmployee.Padding = new Padding(12, 10, 12, 10);
            pnlTabTopBarEmployee.RowCount = 1;
            pnlTabTopBarEmployee.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabTopBarEmployee.Size = new Size(1132, 64);
            pnlTabTopBarEmployee.TabIndex = 0;
            //
            // lblSearch
            //
            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Segoe UI", 10.5F);
            lblSearch.ForeColor = Color.FromArgb(73, 80, 87);
            lblSearch.Location = new Point(15, 22);
            lblSearch.Name = "lblSearch";
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Zoeken:";
            //
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.ForeColor = Color.FromArgb(33, 37, 41);
            txtSearch.Location = new Point(90, 16);
            txtSearch.Margin = new Padding(3, 3, 8, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(189, 31);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            //
            // lblStatusFilter
            //
            lblStatusFilter.Anchor = AnchorStyles.Left;
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.BackColor = Color.Transparent;
            lblStatusFilter.Font = new Font("Segoe UI", 10.5F);
            lblStatusFilter.ForeColor = Color.FromArgb(73, 80, 87);
            lblStatusFilter.Location = new Point(290, 22);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.TabIndex = 2;
            lblStatusFilter.Text = "Status:";
            //
            // cmbStatusFilter
            // 
            cmbStatusFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbStatusFilter.BackColor = Color.White;
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.FlatStyle = FlatStyle.Flat;
            cmbStatusFilter.Font = new Font("Segoe UI", 10.5F);
            cmbStatusFilter.ForeColor = Color.FromArgb(33, 37, 41);
            cmbStatusFilter.Items.AddRange(new object[] { "Alle statussen", "beschikbaar", "verhuurd", "onderhoud", "buiten gebruik" });
            cmbStatusFilter.Location = new Point(355, 16);
            cmbStatusFilter.Margin = new Padding(3, 3, 12, 3);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(150, 31);
            cmbStatusFilter.TabIndex = 3;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            //
            // btnAddCar
            // 
            btnAddCar.BackColor = Color.FromArgb(0, 120, 212);
            btnAddCar.Cursor = Cursors.Hand;
            btnAddCar.Dock = DockStyle.Fill;
            btnAddCar.FlatAppearance.BorderSize = 0;
            btnAddCar.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 138, 222);
            btnAddCar.FlatStyle = FlatStyle.Flat;
            btnAddCar.Font = new Font("Segoe UI", 10.5F);
            btnAddCar.ForeColor = Color.White;
            btnAddCar.Location = new Point(520, 13);
            btnAddCar.Margin = new Padding(3, 3, 8, 3);
            btnAddCar.Name = "btnAddCar";
            btnAddCar.Size = new Size(139, 38);
            btnAddCar.TabIndex = 4;
            btnAddCar.Text = "Auto toevoegen";
            btnAddCar.UseVisualStyleBackColor = false;
            btnAddCar.Click += btnAddCar_Click;
            //
            // btnEditCar
            // 
            btnEditCar.BackColor = Color.FromArgb(0, 120, 212);
            btnEditCar.Cursor = Cursors.Hand;
            btnEditCar.Dock = DockStyle.Fill;
            btnEditCar.FlatAppearance.BorderSize = 0;
            btnEditCar.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 138, 222);
            btnEditCar.FlatStyle = FlatStyle.Flat;
            btnEditCar.Font = new Font("Segoe UI", 10.5F);
            btnEditCar.ForeColor = Color.White;
            btnEditCar.Location = new Point(670, 13);
            btnEditCar.Margin = new Padding(3, 3, 8, 3);
            btnEditCar.Name = "btnEditCar";
            btnEditCar.Size = new Size(139, 38);
            btnEditCar.TabIndex = 5;
            btnEditCar.Text = "Auto bewerken";
            btnEditCar.UseVisualStyleBackColor = false;
            btnEditCar.Click += btnEditCar_Click;
            //
            // btnSetCarOutOfService
            // 
            btnSetCarOutOfService.BackColor = Color.FromArgb(200, 40, 50);
            btnSetCarOutOfService.Cursor = Cursors.Hand;
            btnSetCarOutOfService.Dock = DockStyle.Fill;
            btnSetCarOutOfService.FlatAppearance.BorderSize = 0;
            btnSetCarOutOfService.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 70, 80);
            btnSetCarOutOfService.FlatStyle = FlatStyle.Flat;
            btnSetCarOutOfService.Font = new Font("Segoe UI", 10.5F);
            btnSetCarOutOfService.ForeColor = Color.White;
            btnSetCarOutOfService.Location = new Point(820, 13);
            btnSetCarOutOfService.Margin = new Padding(3, 3, 8, 3);
            btnSetCarOutOfService.Name = "btnSetCarOutOfService";
            btnSetCarOutOfService.Size = new Size(139, 38);
            btnSetCarOutOfService.TabIndex = 6;
            btnSetCarOutOfService.Text = "Buiten gebruik";
            btnSetCarOutOfService.UseVisualStyleBackColor = false;
            btnSetCarOutOfService.Click += btnSetCarOutOfService_Click;
            //
            // btnDeleteCar
            //
            btnDeleteCar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnDeleteCar.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteCar.FlatAppearance.BorderSize = 0;
            btnDeleteCar.FlatStyle = FlatStyle.Flat;
            btnDeleteCar.ForeColor = Color.White;
            btnDeleteCar.Height = 36;
            btnDeleteCar.Margin = new Padding(4, 0, 0, 0);
            btnDeleteCar.Name = "btnDeleteCar";
            btnDeleteCar.TabIndex = 7;
            btnDeleteCar.Text = "Auto verwijderen";
            btnDeleteCar.UseVisualStyleBackColor = false;
            btnDeleteCar.Click += btnDeleteCar_Click;
            //
            // dgvCars
            //
            dgvCars.AllowUserToAddRows = false;
            dgvCars.AllowUserToDeleteRows = false;
            dgvCars.AllowUserToResizeRows = false;
            alternateStyle.BackColor = Color.FromArgb(250, 251, 252);
            dgvCars.AlternatingRowsDefaultCellStyle = alternateStyle;
            dgvCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCars.BackgroundColor = Color.White;
            dgvCars.BorderStyle = BorderStyle.None;
            dgvCars.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCars.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.BackColor = Color.White;
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(73, 80, 87);
            headerStyle.Padding = new Padding(8, 0, 8, 0);
            headerStyle.SelectionBackColor = Color.White;
            headerStyle.SelectionForeColor = Color.FromArgb(73, 80, 87);
            dgvCars.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvCars.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCars.ColumnHeadersHeight = 44;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 10.5F);
            cellStyle.ForeColor = Color.FromArgb(33, 37, 41);
            cellStyle.Padding = new Padding(8, 0, 8, 0);
            cellStyle.SelectionBackColor = Color.FromArgb(222, 237, 252);
            cellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dgvCars.DefaultCellStyle = cellStyle;
            dgvCars.Dock = DockStyle.Fill;
            dgvCars.EnableHeadersVisualStyles = false;
            dgvCars.GridColor = Color.FromArgb(230, 232, 236);
            dgvCars.Location = new Point(24, 100);
            dgvCars.Margin = new Padding(0);
            dgvCars.MultiSelect = false;
            dgvCars.Name = "dgvCars";
            dgvCars.ReadOnly = true;
            dgvCars.RowHeadersVisible = false;
            dgvCars.RowHeadersWidth = 51;
            dgvCars.RowTemplate.Height = 40;
            dgvCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCars.Size = new Size(1132, 576);
            dgvCars.TabIndex = 1;
            //
            // frmEmployee
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1400, 700);
            Controls.Add(pnlTabLayoutEmployeeForm);
            Name = "frmEmployee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Medewerkerspaneel";
            WindowState = FormWindowState.Maximized;
            pnlTabLayoutEmployeeForm.ResumeLayout(false);
            pnlEmployeeSidebar.ResumeLayout(false);
            pnlEmployeeContent.ResumeLayout(false);
            pnlTabTopBarEmployee.ResumeLayout(false);
            pnlTabTopBarEmployee.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCars).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureNavButton(
            Button button,
            string name,
            string text,
            int tabIndex,
            EventHandler onClick)
        {
            button.Dock = DockStyle.Fill;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            button.BackColor = Color.White;
            button.ForeColor = Color.FromArgb(30, 41, 59);
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            button.Margin = new Padding(0, 3, 0, 3);
            button.Name = name;
            button.TabIndex = tabIndex;
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(10, 0, 0, 0);
            button.UseVisualStyleBackColor = false;
            button.Click += onClick;
        }

        #endregion

        private TableLayoutPanel pnlTabLayoutEmployeeForm;
        private TableLayoutPanel pnlEmployeeSidebar;
        private TableLayoutPanel pnlEmployeeContent;
        private TableLayoutPanel pnlTabTopBarEmployee;

        private Label lblEmployeeHeader;
        private Button btnFleet;
        private Button btnCustomers;
        private Button btnDayOverview;
        private Button btnReservations;
        private Button btnSchedule;
        private Button btnOpeningHours;
        private Button btnOpenAdminPanel;
        private Button btnBack;
        private Button btnLogout;

        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblStatusFilter;
        private ComboBox cmbStatusFilter;
        private Button btnAddCar;
        private Button btnEditCar;
        private Button btnSetCarOutOfService;
        private Button btnDeleteCar;
        private DataGridView dgvCars;
    }
}