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
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(0);
            pnlMain.Controls.Add(pnlTop, 0, 0);
            pnlMain.Controls.Add(dgvDayOverview, 0, 1);
            pnlMain.Controls.Add(pnlBottom, 0, 2);

            // pnlTop
            pnlTop.ColumnCount = 7;
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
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
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTitle.BackColor = Color.Transparent;

            lblFilter.Text = "Filter:";
            lblFilter.Anchor = AnchorStyles.Left;
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10.5F);
            lblFilter.ForeColor = Color.FromArgb(73, 80, 87);
            lblFilter.BackColor = Color.Transparent;

            cmbActionFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbActionFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActionFilter.FlatStyle = FlatStyle.Flat;
            cmbActionFilter.BackColor = Color.White;
            cmbActionFilter.ForeColor = Color.FromArgb(33, 37, 41);
            cmbActionFilter.Font = new Font("Segoe UI", 10.5F);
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
            lblDate.Font = new Font("Segoe UI", 10.5F);
            lblDate.ForeColor = Color.FromArgb(73, 80, 87);
            lblDate.BackColor = Color.Transparent;

            dtpOverviewDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpOverviewDate.Margin = new Padding(3, 0, 10, 0);
            dtpOverviewDate.Font = new Font("Segoe UI", 10.5F);
            dtpOverviewDate.Format = DateTimePickerFormat.Custom;
            dtpOverviewDate.CustomFormat = "dd-MM-yyyy";
            dtpOverviewDate.ValueChanged += dtpOverviewDate_ValueChanged;

            btnToday.Text = "Vandaag";
            btnToday.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnToday.Height = 38;
            btnToday.Margin = new Padding(4, 0, 4, 0);
            StyleButton(btnToday, Color.FromArgb(108, 117, 125));
            btnToday.Click += btnToday_Click;

            btnRefreshOverview.Text = "Vernieuwen";
            btnRefreshOverview.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRefreshOverview.Height = 38;
            btnRefreshOverview.Margin = new Padding(4, 0, 0, 0);
            StyleButton(btnRefreshOverview, Color.FromArgb(0, 120, 212));
            btnRefreshOverview.Click += btnRefreshOverview_Click;

            // dgvDayOverview
            dgvDayOverview.AllowUserToAddRows = false;
            dgvDayOverview.AllowUserToDeleteRows = false;
            dgvDayOverview.ReadOnly = true;
            dgvDayOverview.MultiSelect = false;
            dgvDayOverview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDayOverview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDayOverview.Dock = DockStyle.Fill;
            dgvDayOverview.Margin = new Padding(0, 0, 0, 8);
            StyleGrid(dgvDayOverview);

            // pnlBottom
            pnlBottom.ColumnCount = 3;
            pnlBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 215F));
            pnlBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 235F));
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
            lblOverviewStatus.ForeColor = Color.FromArgb(108, 117, 125);
            lblOverviewStatus.BackColor = Color.Transparent;

            btnMarkPickedUp.Text = "Markeer als opgehaald";
            btnMarkPickedUp.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnMarkPickedUp.Height = 38;
            btnMarkPickedUp.Margin = new Padding(6, 0, 6, 0);
            StyleButton(btnMarkPickedUp, Color.FromArgb(0, 120, 212));
            btnMarkPickedUp.Click += btnMarkPickedUp_Click;

            btnMarkReturned.Text = "Markeer als teruggebracht";
            btnMarkReturned.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnMarkReturned.Height = 38;
            btnMarkReturned.Margin = new Padding(6, 0, 0, 0);
            StyleButton(btnMarkReturned, Color.FromArgb(25, 135, 84));
            btnMarkReturned.Click += btnMarkReturned_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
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

        private static void StyleButton(Button button, Color color)
        {
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.2F);
            button.Font = new Font("Segoe UI", 10.5F);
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
            grid.Font = new Font("Segoe UI", 10.5F);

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