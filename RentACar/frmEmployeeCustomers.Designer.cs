namespace RentACar
{
    partial class frmEmployeeCustomers
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlMain = new TableLayoutPanel();
            pnlSearch = new TableLayoutPanel();
            lblSearch = new Label();
            txtCustomerSearch = new TextBox();
            lblStatusFilter = new Label();
            cmbCustomerStatusFilter = new ComboBox();
            btnRefreshCustomers = new Button();
            btnViewCustomerReservations = new Button();
            btnEditCustomer = new Button();
            btnToggleCustomerStatus = new Button();
            btnDeleteCustomer = new Button();
            dgvCustomers = new DataGridView();
            grpAddCustomer = new GroupBox();
            pnlAddCustomer = new TableLayoutPanel();
            pnlFormActions = new TableLayoutPanel();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblStreetname = new Label();
            txtStreetname = new TextBox();
            lblZipcode = new Label();
            txtZipcode = new TextBox();
            lblCity = new Label();
            txtCity = new TextBox();
            btnCancelEdit = new Button();
            btnAddCustomer = new Button();

            pnlMain.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            grpAddCustomer.SuspendLayout();
            pnlAddCustomer.SuspendLayout();
            pnlFormActions.SuspendLayout();
            SuspendLayout();

            // pnlMain
            pnlMain.ColumnCount = 1;
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlMain.RowCount = 3;
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(0);
            pnlMain.Controls.Add(pnlSearch, 0, 0);
            pnlMain.Controls.Add(dgvCustomers, 0, 1);
            pnlMain.Controls.Add(grpAddCustomer, 0, 2);

            // pnlSearch
            pnlSearch.ColumnCount = 9;
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64F));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            pnlSearch.RowCount = 1;
            pnlSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlSearch.Dock = DockStyle.Fill;
            pnlSearch.Margin = new Padding(0, 0, 0, 8);
            pnlSearch.Controls.Add(lblSearch, 0, 0);
            pnlSearch.Controls.Add(txtCustomerSearch, 1, 0);
            pnlSearch.Controls.Add(lblStatusFilter, 2, 0);
            pnlSearch.Controls.Add(cmbCustomerStatusFilter, 3, 0);
            pnlSearch.Controls.Add(btnRefreshCustomers, 4, 0);
            pnlSearch.Controls.Add(btnViewCustomerReservations, 5, 0);
            pnlSearch.Controls.Add(btnEditCustomer, 6, 0);
            pnlSearch.Controls.Add(btnToggleCustomerStatus, 7, 0);
            pnlSearch.Controls.Add(btnDeleteCustomer, 8, 0);

            lblSearch.Text = "Zoeken:";
            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10.5F);
            lblSearch.ForeColor = Color.FromArgb(73, 80, 87);
            lblSearch.BackColor = Color.Transparent;

            txtCustomerSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerSearch.Margin = new Padding(3, 0, 10, 0);
            txtCustomerSearch.PlaceholderText = "Zoek op naam of e-mailadres...";
            StyleTextBox(txtCustomerSearch);
            txtCustomerSearch.TextChanged += txtCustomerSearch_TextChanged;

            lblStatusFilter.Text = "Status:";
            lblStatusFilter.Anchor = AnchorStyles.Left;
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Segoe UI", 10.5F);
            lblStatusFilter.ForeColor = Color.FromArgb(73, 80, 87);
            lblStatusFilter.BackColor = Color.Transparent;

            cmbCustomerStatusFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbCustomerStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomerStatusFilter.FlatStyle = FlatStyle.Flat;
            cmbCustomerStatusFilter.BackColor = Color.White;
            cmbCustomerStatusFilter.ForeColor = Color.FromArgb(33, 37, 41);
            cmbCustomerStatusFilter.Font = new Font("Segoe UI", 10.5F);
            cmbCustomerStatusFilter.Margin = new Padding(3, 0, 10, 0);
            cmbCustomerStatusFilter.Items.AddRange(new object[]
            {
                "Alle statussen",
                "Actief",
                "Inactief"
            });
            cmbCustomerStatusFilter.SelectedIndexChanged += cmbCustomerStatusFilter_SelectedIndexChanged;

            ConfigureToolbarButton(btnRefreshCustomers, "Vernieuwen", btnRefreshCustomers_Click, Color.FromArgb(108, 117, 125));
            ConfigureToolbarButton(btnViewCustomerReservations, "Reserveringen", btnViewCustomerReservations_Click, Color.FromArgb(0, 120, 212));
            ConfigureToolbarButton(btnEditCustomer, "Klant bewerken", btnEditCustomer_Click, Color.FromArgb(0, 120, 212));
            ConfigureToolbarButton(btnToggleCustomerStatus, "Status wijzigen", btnToggleCustomerStatus_Click, Color.FromArgb(214, 118, 0));
            ConfigureToolbarButton(btnDeleteCustomer, "Verwijderen", btnDeleteCustomer_Click, Color.FromArgb(200, 40, 50));
            btnDeleteCustomer.Margin = new Padding(4, 0, 0, 0);

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.Margin = new Padding(0, 0, 0, 10);
            dgvCustomers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            StyleGrid(dgvCustomers);

            // grpAddCustomer
            grpAddCustomer.Text = "Nieuwe klant";
            grpAddCustomer.Dock = DockStyle.Fill;
            grpAddCustomer.Margin = new Padding(0);
            grpAddCustomer.Padding = new Padding(14, 10, 14, 10);
            grpAddCustomer.BackColor = Color.White;
            grpAddCustomer.ForeColor = Color.FromArgb(73, 80, 87);
            grpAddCustomer.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpAddCustomer.Controls.Add(pnlAddCustomer);

            // pnlAddCustomer
            pnlAddCustomer.ColumnCount = 4;
            pnlAddCustomer.RowCount = 4;
            pnlAddCustomer.Dock = DockStyle.Fill;
            pnlAddCustomer.Padding = new Padding(4);
            pnlAddCustomer.BackColor = Color.Transparent;
            pnlAddCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            pnlAddCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlAddCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            pnlAddCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlAddCustomer.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            pnlAddCustomer.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            pnlAddCustomer.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            pnlAddCustomer.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            AddField(lblFirstName, "Voornaam", txtFirstName, 0, 0);
            AddField(lblLastName, "Achternaam", txtLastName, 2, 0);
            AddField(lblEmail, "E-mail", txtEmail, 0, 1);
            AddField(lblPassword, "Wachtwoord", txtPassword, 2, 1);
            AddField(lblStreetname, "Straat", txtStreetname, 0, 2);
            AddField(lblZipcode, "Postcode", txtZipcode, 2, 2);
            AddField(lblCity, "Plaats", txtCity, 0, 3);

            txtPassword.UseSystemPasswordChar = true;

            // pnlFormActions (Annuleren + Toevoegen/Opslaan)
            pnlFormActions.ColumnCount = 2;
            pnlFormActions.RowCount = 1;
            pnlFormActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            pnlFormActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            pnlFormActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlFormActions.Dock = DockStyle.Fill;
            pnlFormActions.BackColor = Color.Transparent;
            pnlFormActions.Margin = new Padding(3, 4, 10, 4);

            btnCancelEdit.Text = "Annuleren";
            btnCancelEdit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnCancelEdit.Height = 38;
            btnCancelEdit.Margin = new Padding(0, 0, 8, 0);
            btnCancelEdit.Visible = false;
            StyleButton(btnCancelEdit, Color.FromArgb(108, 117, 125));
            btnCancelEdit.Click += btnCancelEdit_Click;

            btnAddCustomer.Text = "Klant toevoegen";
            btnAddCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnAddCustomer.Height = 38;
            btnAddCustomer.Margin = new Padding(0);
            StyleButton(btnAddCustomer, Color.FromArgb(0, 120, 212));
            btnAddCustomer.Click += btnAddCustomer_Click;

            pnlFormActions.Controls.Add(btnCancelEdit, 0, 0);
            pnlFormActions.Controls.Add(btnAddCustomer, 1, 0);

            pnlAddCustomer.Controls.Add(pnlFormActions, 2, 3);
            pnlAddCustomer.SetColumnSpan(pnlFormActions, 2);

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            Size = new Size(1200, 760);
            Controls.Add(pnlMain);
            Load += frmEmployeeCustomers_Load;

            pnlMain.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            grpAddCustomer.ResumeLayout(false);
            pnlAddCustomer.ResumeLayout(false);
            pnlAddCustomer.PerformLayout();
            pnlFormActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureToolbarButton(
            Button button,
            string text,
            EventHandler onClick,
            Color color)
        {
            button.Text = text;
            button.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button.Height = 38;
            button.Margin = new Padding(4, 0, 4, 0);
            StyleButton(button, color);
            button.Click += onClick;
        }

        private void AddField(
            Label label,
            string labelText,
            TextBox textBox,
            int column,
            int row)
        {
            label.Text = labelText;
            label.Dock = DockStyle.Fill;
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Margin = new Padding(4, 0, 6, 0);
            label.Font = new Font("Segoe UI", 10.5F);
            label.ForeColor = Color.FromArgb(73, 80, 87);
            label.BackColor = Color.Transparent;

            textBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBox.Margin = new Padding(3, 0, 14, 0);
            StyleTextBox(textBox);

            pnlAddCustomer.Controls.Add(label, column, row);
            pnlAddCustomer.Controls.Add(textBox, column + 1, row);
        }

        private static void StyleTextBox(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
            textBox.ForeColor = Color.FromArgb(33, 37, 41);
            textBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        }

        private static void StyleButton(Button button, Color color)
        {
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.2F);
            button.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(230, 232, 236);
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 44;
            grid.RowTemplate.Height = 40;
            grid.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(73, 80, 87);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(73, 80, 87);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 237, 252);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 252);
        }

        private TableLayoutPanel pnlMain;
        private TableLayoutPanel pnlSearch;
        private Label lblSearch;
        private TextBox txtCustomerSearch;
        private Label lblStatusFilter;
        private ComboBox cmbCustomerStatusFilter;
        private Button btnRefreshCustomers;
        private Button btnViewCustomerReservations;
        private Button btnEditCustomer;
        private Button btnToggleCustomerStatus;
        private Button btnDeleteCustomer;
        private DataGridView dgvCustomers;
        private GroupBox grpAddCustomer;
        private TableLayoutPanel pnlAddCustomer;
        private TableLayoutPanel pnlFormActions;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblStreetname;
        private TextBox txtStreetname;
        private Label lblZipcode;
        private TextBox txtZipcode;
        private Label lblCity;
        private TextBox txtCity;
        private Button btnCancelEdit;
        private Button btnAddCustomer;
    }
}