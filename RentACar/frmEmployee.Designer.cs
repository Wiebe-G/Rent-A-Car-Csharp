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
            pnlEmployeeSidebar.BackColor = Color.FromArgb(240, 243, 248);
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
            pnlEmployeeSidebar.Padding = new Padding(12, 14, 12, 14);
            pnlEmployeeSidebar.RowCount = 11;
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            pnlEmployeeSidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            pnlEmployeeSidebar.Size = new Size(235, 820);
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
            ConfigureNavButton(btnFleet, "btnFleet", "Wagenpark", 0, btnFleet_Click);
            //
            // btnCustomers
            //
            ConfigureNavButton(btnCustomers, "btnCustomers", "Klantenbeheer", 1, btnCustomers_Click);
            //
            // btnDayOverview
            //
            ConfigureNavButton(btnDayOverview, "btnDayOverview", "Dagoverzicht", 2, btnDayOverview_Click);
            //
            // btnReservations
            //
            ConfigureNavButton(btnReservations, "btnReservations", "Reservering aanmaken", 3, btnReservations_Click);
            //
            // btnSchedule
            //
            ConfigureNavButton(btnSchedule, "btnSchedule", "Mijn rooster", 4, btnSchedule_Click);
            //
            // btnOpeningHours
            //
            ConfigureNavButton(btnOpeningHours, "btnOpeningHours", "Openingstijden", 5, btnOpeningHours_Click);
            //
            // btnOpenAdminPanel
            //
            ConfigureNavButton(btnOpenAdminPanel, "btnOpenAdminPanel", "Admin paneel", 6, btnOpenAdminPanel_Click);
            btnOpenAdminPanel.Visible = false;
            //
            // btnBack
            //
            ConfigureNavButton(btnBack, "btnBack", "Terug naar overzicht", 7, btnBack_Click);
            //
            // btnLogout
            //
            ConfigureNavButton(btnLogout, "btnLogout", "Uitloggen", 8, btnLogout_Click);
            btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.UseVisualStyleBackColor = false;
            //
            // pnlEmployeeContent
            //
            pnlEmployeeContent.BackColor = SystemColors.ControlLightLight;
            pnlEmployeeContent.ColumnCount = 1;
            pnlEmployeeContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlEmployeeContent.Controls.Add(pnlTabTopBarEmployee, 0, 0);
            pnlEmployeeContent.Controls.Add(dgvCars, 0, 1);
            pnlEmployeeContent.Dock = DockStyle.Fill;
            pnlEmployeeContent.Location = new Point(235, 0);
            pnlEmployeeContent.Margin = new Padding(0);
            pnlEmployeeContent.Name = "pnlEmployeeContent";
            pnlEmployeeContent.Padding = new Padding(14);
            pnlEmployeeContent.RowCount = 2;
            pnlEmployeeContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            pnlEmployeeContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlEmployeeContent.Size = new Size(1205, 820);
            pnlEmployeeContent.TabIndex = 1;
            //
            // pnlTabTopBarEmployee
            //
            pnlTabTopBarEmployee.ColumnCount = 8;
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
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
            pnlTabTopBarEmployee.Margin = new Padding(0, 0, 0, 8);
            pnlTabTopBarEmployee.Name = "pnlTabTopBarEmployee";
            pnlTabTopBarEmployee.RowCount = 1;
            pnlTabTopBarEmployee.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabTopBarEmployee.TabIndex = 0;
            //
            // lblSearch
            //
            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.Margin = new Padding(2, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Zoeken:";
            //
            // txtSearch
            //
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Margin = new Padding(3, 0, 12, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Zoek op merk, model of kenteken...";
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            //
            // lblStatusFilter
            //
            lblStatusFilter.Anchor = AnchorStyles.Left;
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Margin = new Padding(2, 0, 4, 0);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.TabIndex = 2;
            lblStatusFilter.Text = "Status:";
            //
            // cmbStatusFilter
            //
            cmbStatusFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Items.AddRange(new object[]
            {
                "Alle statussen",
                "beschikbaar",
                "verhuurd",
                "onderhoud",
                "buiten gebruik"
            });
            cmbStatusFilter.Margin = new Padding(3, 0, 12, 0);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.TabIndex = 3;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            //
            // btnAddCar
            //
            btnAddCar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnAddCar.Height = 36;
            btnAddCar.Margin = new Padding(4, 0, 4, 0);
            btnAddCar.Name = "btnAddCar";
            btnAddCar.TabIndex = 4;
            btnAddCar.Text = "Auto toevoegen";
            btnAddCar.UseVisualStyleBackColor = true;
            btnAddCar.Click += btnAddCar_Click;
            //
            // btnEditCar
            //
            btnEditCar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnEditCar.Height = 36;
            btnEditCar.Margin = new Padding(4, 0, 4, 0);
            btnEditCar.Name = "btnEditCar";
            btnEditCar.TabIndex = 5;
            btnEditCar.Text = "Auto bewerken";
            btnEditCar.UseVisualStyleBackColor = true;
            btnEditCar.Click += btnEditCar_Click;
            //
            // btnSetCarOutOfService
            //
            btnSetCarOutOfService.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnSetCarOutOfService.Height = 36;
            btnSetCarOutOfService.Margin = new Padding(4, 0, 4, 0);
            btnSetCarOutOfService.Name = "btnSetCarOutOfService";
            btnSetCarOutOfService.TabIndex = 6;
            btnSetCarOutOfService.Text = "Buiten gebruik";
            btnSetCarOutOfService.UseVisualStyleBackColor = true;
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
            dgvCars.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCars.BackgroundColor = SystemColors.Window;
            dgvCars.BorderStyle = BorderStyle.FixedSingle;
            dgvCars.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCars.ColumnHeadersHeight = 38;
            dgvCars.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCars.Dock = DockStyle.Fill;
            dgvCars.GridColor = Color.FromArgb(226, 232, 240);
            dgvCars.Margin = new Padding(0);
            dgvCars.MultiSelect = false;
            dgvCars.Name = "dgvCars";
            dgvCars.ReadOnly = true;
            dgvCars.RowHeadersVisible = false;
            dgvCars.RowTemplate.Height = 34;
            dgvCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCars.TabIndex = 1;
            //
            // frmEmployee
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1440, 820);
            MinimumSize = new Size(1180, 680);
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