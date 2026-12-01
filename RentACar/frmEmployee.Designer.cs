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
            pnlEmployeeContent = new Panel();
            pnlFleetView = new TableLayoutPanel();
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
            pnlFleetView.SuspendLayout();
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
            pnlEmployeeSidebar.Padding = new Padding(0, 14, 0, 14);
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
            lblEmployeeHeader.ForeColor = Color.White;
            lblEmployeeHeader.Margin = new Padding(0);
            lblEmployeeHeader.Padding = new Padding(20, 0, 12, 0);
            lblEmployeeHeader.Name = "lblEmployeeHeader";
            lblEmployeeHeader.Text = "Medewerkerspaneel";
            lblEmployeeHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // Sidebar navigation buttons
            //
            ConfigureNavButton(btnFleet, "btnFleet", "Wagenpark", 0, btnFleet_Click);
            ConfigureNavButton(btnCustomers, "btnCustomers", "Klantenbeheer", 1, btnCustomers_Click);
            ConfigureNavButton(btnDayOverview, "btnDayOverview", "Dagoverzicht", 2, btnDayOverview_Click);
            ConfigureNavButton(btnReservations, "btnReservations", "Reservering aanmaken", 3, btnReservations_Click);
            ConfigureNavButton(btnSchedule, "btnSchedule", "Mijn rooster", 4, btnSchedule_Click);
            ConfigureNavButton(btnOpeningHours, "btnOpeningHours", "Openingstijden", 5, btnOpeningHours_Click);
            ConfigureNavButton(btnOpenAdminPanel, "btnOpenAdminPanel", "Admin paneel", 6, btnOpenAdminPanel_Click);
            btnOpenAdminPanel.Visible = false;
            ConfigureNavButton(btnBack, "btnBack", "Terug naar overzicht", 7, btnBack_Click);
            ConfigureNavButton(btnLogout, "btnLogout", "Uitloggen", 8, btnLogout_Click);
            btnLogout.BackColor = Color.FromArgb(200, 40, 50);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 70, 80);
            btnLogout.ForeColor = Color.White;
            //
            // pnlEmployeeContent (gewone Panel zodat meerdere views nooit botsen)
            //
            pnlEmployeeContent.BackColor = Color.FromArgb(244, 245, 247);
            pnlEmployeeContent.Controls.Add(pnlFleetView);
            pnlEmployeeContent.Dock = DockStyle.Fill;
            pnlEmployeeContent.Location = new Point(235, 0);
            pnlEmployeeContent.Margin = new Padding(0);
            pnlEmployeeContent.Name = "pnlEmployeeContent";
            pnlEmployeeContent.Padding = new Padding(20);
            pnlEmployeeContent.Size = new Size(1205, 820);
            pnlEmployeeContent.TabIndex = 1;
            //
            // pnlFleetView
            //
            pnlFleetView.BackColor = Color.Transparent;
            pnlFleetView.ColumnCount = 1;
            pnlFleetView.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFleetView.Controls.Add(pnlTabTopBarEmployee, 0, 0);
            pnlFleetView.Controls.Add(dgvCars, 0, 1);
            pnlFleetView.Dock = DockStyle.Fill;
            pnlFleetView.Margin = new Padding(0);
            pnlFleetView.Name = "pnlFleetView";
            pnlFleetView.RowCount = 2;
            pnlFleetView.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            pnlFleetView.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlFleetView.TabIndex = 0;
            //
            // pnlTabTopBarEmployee
            //
            pnlTabTopBarEmployee.BackColor = Color.White;
            pnlTabTopBarEmployee.ColumnCount = 8;
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142F));
            pnlTabTopBarEmployee.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlTabTopBarEmployee.Controls.Add(lblSearch, 0, 0);
            pnlTabTopBarEmployee.Controls.Add(txtSearch, 1, 0);
            pnlTabTopBarEmployee.Controls.Add(lblStatusFilter, 2, 0);
            pnlTabTopBarEmployee.Controls.Add(cmbStatusFilter, 3, 0);
            pnlTabTopBarEmployee.Controls.Add(btnAddCar, 4, 0);
            pnlTabTopBarEmployee.Controls.Add(btnEditCar, 5, 0);
            pnlTabTopBarEmployee.Controls.Add(btnSetCarOutOfService, 6, 0);
            pnlTabTopBarEmployee.Controls.Add(btnDeleteCar, 7, 0);
            pnlTabTopBarEmployee.Dock = DockStyle.Fill;
            pnlTabTopBarEmployee.Margin = new Padding(0, 0, 0, 12);
            pnlTabTopBarEmployee.Name = "pnlTabTopBarEmployee";
            pnlTabTopBarEmployee.Padding = new Padding(12, 8, 12, 8);
            pnlTabTopBarEmployee.RowCount = 1;
            pnlTabTopBarEmployee.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabTopBarEmployee.TabIndex = 0;
            //
            // lblSearch
            //
            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.ForeColor = Color.FromArgb(73, 80, 87);
            lblSearch.Margin = new Padding(2, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Zoeken:";
            //
            // txtSearch
            //
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.ForeColor = Color.FromArgb(33, 37, 41);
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
            lblStatusFilter.BackColor = Color.Transparent;
            lblStatusFilter.Font = new Font("Segoe UI", 10F);
            lblStatusFilter.ForeColor = Color.FromArgb(73, 80, 87);
            lblStatusFilter.Margin = new Padding(2, 0, 4, 0);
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
            cmbStatusFilter.Font = new Font("Segoe UI", 10F);
            cmbStatusFilter.ForeColor = Color.FromArgb(33, 37, 41);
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
            ConfigureActionButton(
                btnAddCar, "btnAddCar", "Auto toevoegen", 4,
                Color.FromArgb(0, 120, 212), Color.FromArgb(43, 138, 222),
                btnAddCar_Click);
            //
            // btnEditCar
            //
            ConfigureActionButton(
                btnEditCar, "btnEditCar", "Auto bewerken", 5,
                Color.FromArgb(0, 120, 212), Color.FromArgb(43, 138, 222),
                btnEditCar_Click);
            //
            // btnSetCarOutOfService
            //
            ConfigureActionButton(
                btnSetCarOutOfService, "btnSetCarOutOfService", "Buiten gebruik", 6,
                Color.FromArgb(217, 119, 6), Color.FromArgb(245, 158, 11),
                btnSetCarOutOfService_Click);
            //
            // btnDeleteCar
            //
            ConfigureActionButton(
                btnDeleteCar, "btnDeleteCar", "Auto verwijderen", 7,
                Color.FromArgb(200, 40, 50), Color.FromArgb(220, 70, 80),
                btnDeleteCar_Click);
            btnDeleteCar.Margin = new Padding(4, 0, 0, 0);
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
            dgvCars.ColumnHeadersHeight = 42;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 10F);
            cellStyle.ForeColor = Color.FromArgb(33, 37, 41);
            cellStyle.Padding = new Padding(8, 0, 8, 0);
            cellStyle.SelectionBackColor = Color.FromArgb(222, 237, 252);
            cellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dgvCars.DefaultCellStyle = cellStyle;
            dgvCars.Dock = DockStyle.Fill;
            dgvCars.EnableHeadersVisualStyles = false;
            dgvCars.GridColor = Color.FromArgb(230, 232, 236);
            dgvCars.Margin = new Padding(0);
            dgvCars.MultiSelect = false;
            dgvCars.Name = "dgvCars";
            dgvCars.ReadOnly = true;
            dgvCars.RowHeadersVisible = false;
            dgvCars.RowTemplate.Height = 38;
            dgvCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCars.TabIndex = 1;
            //
            // frmEmployee
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1440, 820);
            MinimumSize = new Size(1180, 680);
            Controls.Add(pnlTabLayoutEmployeeForm);
            DoubleBuffered = true;
            Name = "frmEmployee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Medewerkerspaneel";
            WindowState = FormWindowState.Maximized;
            pnlTabLayoutEmployeeForm.ResumeLayout(false);
            pnlEmployeeSidebar.ResumeLayout(false);
            pnlEmployeeContent.ResumeLayout(false);
            pnlFleetView.ResumeLayout(false);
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
            button.Cursor = Cursors.Hand;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);
            button.BackColor = Color.FromArgb(45, 45, 48);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            button.Margin = new Padding(0);
            button.Name = name;
            button.TabIndex = tabIndex;
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(20, 0, 0, 0);
            button.UseVisualStyleBackColor = false;
            button.Click += onClick;
        }

        private static void ConfigureActionButton(
            Button button,
            string name,
            string text,
            int tabIndex,
            Color backColor,
            Color hoverColor,
            EventHandler onClick)
        {
            button.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button.Height = 36;
            button.BackColor = backColor;
            button.Cursor = Cursors.Hand;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hoverColor;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            button.ForeColor = Color.White;
            button.Margin = new Padding(4, 0, 4, 0);
            button.Name = name;
            button.TabIndex = tabIndex;
            button.Text = text;
            button.UseVisualStyleBackColor = false;
            button.Click += onClick;
        }

        #endregion

        private TableLayoutPanel pnlTabLayoutEmployeeForm;
        private TableLayoutPanel pnlEmployeeSidebar;
        private Panel pnlEmployeeContent;
        private TableLayoutPanel pnlFleetView;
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