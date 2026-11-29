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
            lblTitle = new Label();
            lblDate = new Label();
            dtpOverviewDate = new DateTimePicker();
            btnToday = new Button();
            btnRefreshOverview = new Button();
            lblOverviewStatus = new Label();
            dgvDayOverview = new DataGridView();

            pnlMain.SuspendLayout();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDayOverview)
                .BeginInit();
            SuspendLayout();

            pnlMain.ColumnCount = 1;
            pnlMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));
            pnlMain.RowCount = 2;
            pnlMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65F));
            pnlMain.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(10);
            pnlMain.Controls.Add(pnlTop, 0, 0);
            pnlMain.Controls.Add(dgvDayOverview, 0, 1);

            pnlTop.ColumnCount = 6;
            pnlTop.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));
            pnlTop.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 55F));
            pnlTop.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 170F));
            pnlTop.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 100F));
            pnlTop.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 250F));
            pnlTop.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 130F));
            pnlTop.Dock = DockStyle.Fill;
            pnlTop.Controls.Add(lblTitle, 0, 0);
            pnlTop.Controls.Add(lblDate, 1, 0);
            pnlTop.Controls.Add(dtpOverviewDate, 2, 0);
            pnlTop.Controls.Add(btnToday, 3, 0);
            pnlTop.Controls.Add(lblOverviewStatus, 4, 0);
            pnlTop.Controls.Add(btnRefreshOverview, 5, 0);

            lblTitle.Text = "Dagoverzicht";
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Font = new Font(
                "Segoe UI",
                14F,
                FontStyle.Bold);

            lblDate.Text = "Datum:";
            lblDate.Dock = DockStyle.Fill;
            lblDate.TextAlign = ContentAlignment.MiddleCenter;

            dtpOverviewDate.Dock = DockStyle.Fill;
            dtpOverviewDate.Format = DateTimePickerFormat.Custom;
            dtpOverviewDate.CustomFormat = "dd-MM-yyyy";
            dtpOverviewDate.ValueChanged += dtpOverviewDate_ValueChanged;

            btnToday.Text = "Vandaag";
            btnToday.Dock = DockStyle.Fill;
            btnToday.Click += btnToday_Click;

            lblOverviewStatus.Dock = DockStyle.Fill;
            lblOverviewStatus.TextAlign = ContentAlignment.MiddleCenter;

            btnRefreshOverview.Text = "Vernieuwen";
            btnRefreshOverview.Dock = DockStyle.Fill;
            btnRefreshOverview.Click += btnRefreshOverview_Click;

            dgvDayOverview.AllowUserToAddRows = false;
            dgvDayOverview.AllowUserToDeleteRows = false;
            dgvDayOverview.ReadOnly = true;
            dgvDayOverview.MultiSelect = false;
            dgvDayOverview.RowHeadersVisible = false;
            dgvDayOverview.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDayOverview.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvDayOverview.Dock = DockStyle.Fill;
            dgvDayOverview.RowTemplate.Height = 32;

            Controls.Add(pnlMain);
            Load += frmEmployeeDayOverview_Load;

            pnlMain.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDayOverview)
                .EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel pnlMain;
        private TableLayoutPanel pnlTop;
        private Label lblTitle;
        private Label lblDate;
        private DateTimePicker dtpOverviewDate;
        private Button btnToday;
        private Label lblOverviewStatus;
        private Button btnRefreshOverview;
        private DataGridView dgvDayOverview;
    }
}