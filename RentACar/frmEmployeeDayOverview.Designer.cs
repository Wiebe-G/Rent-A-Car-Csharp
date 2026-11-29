namespace RentACar
{
    partial class frmEmployeeDayOverview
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
            pnlTop = new TableLayoutPanel();
            pnlBottom = new TableLayoutPanel();
            lblTitle = new Label();
            lblFilter = new Label();
            cmbActionFilter = new ComboBox();
            lblDate = new Label();
            dtpOverviewDate = new DateTimePicker();
            btnToday = new Button();
            btnRefreshOverview = new Button();
            lblOverviewStatus = new Label();
            btnMarkPickedUp = new Button();
            btnMarkReturned = new Button();
            dgvDayOverview = new DataGridView();

            pnlMain.SuspendLayout();
            pnlTop.SuspendLayout();
            pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDayOverview).BeginInit();
            SuspendLayout();

            // pnlMain
            pnlMain.ColumnCount = 1;
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlMain.RowCount = 3;
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(0);
            pnlMain.Controls.Add(pnlTop, 0, 0);
            pnlMain.Controls.Add(dgvDayOverview, 0, 1);
            pnlMain.Controls.Add(pnlBottom, 0, 2);

            // pnlTop
            pnlTop.ColumnCount = 7;
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            pnlTop.RowCount = 1;
            pnlTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTop.Dock = DockStyle.Fill;
            pnlTop.Margin = new Padding(0, 0, 0, 8);
            pnlTop.Controls.Add(lblTitle, 0, 0);
            pnlTop.Controls.Add(lblFilter, 1, 0);
            pnlTop.Controls.Add(cmbActionFilter, 2, 0);
            pnlTop.Controls.Add(lblDate, 3, 0);
            pnlTop.Controls.Add(dtpOverviewDate, 4, 0);
            pnlTop.Controls.Add(btnToday, 5, 0);
            pnlTop.Controls.Add(btnRefreshOverview, 6, 0);

            lblTitle.Text = "Dagoverzicht";
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            lblFilter.Text = "Filter:";
            lblFilter.Anchor = AnchorStyles.Left;
            lblFilter.AutoSize = true;

            cmbActionFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbActionFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActionFilter.Margin = new Padding(3, 0, 12, 0);
            cmbActionFilter.Items.AddRange(new object[]
            {
                "Alles",
                "Alleen ophalen",
                "Alleen terugbrengen"
            });
            cmbActionFilter.SelectedIndexChanged += cmbActionFilter_SelectedIndexChanged;

            lblDate.Text = "Datum:";
            lblDate.Anchor = AnchorStyles.Left;
            lblDate.AutoSize = true;

            dtpOverviewDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpOverviewDate.Margin = new Padding(3, 0, 10, 0);
            dtpOverviewDate.Format = DateTimePickerFormat.Custom;
            dtpOverviewDate.CustomFormat = "dd-MM-yyyy";
            dtpOverviewDate.ValueChanged += dtpOverviewDate_ValueChanged;

            btnToday.Text = "Vandaag";
            btnToday.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnToday.Height = 36;
            btnToday.Margin = new Padding(4, 0, 4, 0);
            btnToday.Click += btnToday_Click;

            btnRefreshOverview.Text = "Vernieuwen";
            btnRefreshOverview.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRefreshOverview.Height = 36;
            btnRefreshOverview.Margin = new Padding(4, 0, 0, 0);
            btnRefreshOverview.Click += btnRefreshOverview_Click;

            // dgvDayOverview
            dgvDayOverview.AllowUserToAddRows = false;
            dgvDayOverview.AllowUserToDeleteRows = false;
            dgvDayOverview.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvDayOverview.BackgroundColor = SystemColors.Window;
            dgvDayOverview.BorderStyle = BorderStyle.FixedSingle;
            dgvDayOverview.GridColor = Color.FromArgb(226, 232, 240);
            dgvDayOverview.ReadOnly = true;
            dgvDayOverview.MultiSelect = false;
            dgvDayOverview.RowHeadersVisible = false;
            dgvDayOverview.ColumnHeadersHeight = 38;
            dgvDayOverview.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDayOverview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDayOverview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDayOverview.Dock = DockStyle.Fill;
            dgvDayOverview.Margin = new Padding(0, 0, 0, 8);
            dgvDayOverview.RowTemplate.Height = 34;

            // pnlBottom
            pnlBottom.ColumnCount = 3;
            pnlBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
            pnlBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
            pnlBottom.RowCount = 1;
            pnlBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlBottom.Dock = DockStyle.Fill;
            pnlBottom.Margin = new Padding(0);
            pnlBottom.Controls.Add(lblOverviewStatus, 0, 0);
            pnlBottom.Controls.Add(btnMarkPickedUp, 1, 0);
            pnlBottom.Controls.Add(btnMarkReturned, 2, 0);

            lblOverviewStatus.Dock = DockStyle.Fill;
            lblOverviewStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblOverviewStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            btnMarkPickedUp.Text = "Markeer als opgehaald";
            btnMarkPickedUp.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnMarkPickedUp.Height = 36;
            btnMarkPickedUp.Margin = new Padding(6, 0, 6, 0);
            btnMarkPickedUp.BackColor = Color.FromArgb(37, 99, 235);
            btnMarkPickedUp.ForeColor = Color.White;
            btnMarkPickedUp.FlatStyle = FlatStyle.Flat;
            btnMarkPickedUp.FlatAppearance.BorderSize = 0;
            btnMarkPickedUp.UseVisualStyleBackColor = false;
            btnMarkPickedUp.Click += btnMarkPickedUp_Click;

            btnMarkReturned.Text = "Markeer als teruggebracht";
            btnMarkReturned.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnMarkReturned.Height = 36;
            btnMarkReturned.Margin = new Padding(6, 0, 0, 0);
            btnMarkReturned.BackColor = Color.FromArgb(22, 163, 74);
            btnMarkReturned.ForeColor = Color.White;
            btnMarkReturned.FlatStyle = FlatStyle.Flat;
            btnMarkReturned.FlatAppearance.BorderSize = 0;
            btnMarkReturned.UseVisualStyleBackColor = false;
            btnMarkReturned.Click += btnMarkReturned_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1200, 760);
            Controls.Add(pnlMain);
            Load += frmEmployeeDayOverview_Load;

            pnlMain.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDayOverview).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel pnlMain;
        private TableLayoutPanel pnlTop;
        private TableLayoutPanel pnlBottom;
        private Label lblTitle;
        private Label lblFilter;
        private ComboBox cmbActionFilter;
        private Label lblDate;
        private DateTimePicker dtpOverviewDate;
        private Button btnToday;
        private Label lblOverviewStatus;
        private Button btnRefreshOverview;
        private Button btnMarkPickedUp;
        private Button btnMarkReturned;
        private DataGridView dgvDayOverview;
    }
}