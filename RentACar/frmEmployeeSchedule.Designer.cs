namespace RentACar
{
    partial class frmEmployeeSchedule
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
            chkOnlyUpcoming = new CheckBox();
            btnRefresh = new Button();
            dgvSchedule = new DataGridView();
            lblStatus = new Label();

            pnlMain.SuspendLayout();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).BeginInit();
            SuspendLayout();

            // pnlMain
            pnlMain.ColumnCount = 1;
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlMain.RowCount = 3;
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(0);
            pnlMain.Controls.Add(pnlTop, 0, 0);
            pnlMain.Controls.Add(dgvSchedule, 0, 1);
            pnlMain.Controls.Add(lblStatus, 0, 2);

            // pnlTop
            pnlTop.ColumnCount = 3;
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 205F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            pnlTop.RowCount = 1;
            pnlTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTop.Dock = DockStyle.Fill;
            pnlTop.Margin = new Padding(0, 0, 0, 8);
            pnlTop.Controls.Add(lblTitle, 0, 0);
            pnlTop.Controls.Add(chkOnlyUpcoming, 1, 0);
            pnlTop.Controls.Add(btnRefresh, 2, 0);

            lblTitle.Text = "Mijn rooster";
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTitle.BackColor = Color.Transparent;

            chkOnlyUpcoming.Text = "Alleen vanaf vandaag";
            chkOnlyUpcoming.Checked = true;
            chkOnlyUpcoming.AutoSize = true;
            chkOnlyUpcoming.Anchor = AnchorStyles.Left;
            chkOnlyUpcoming.Font = new Font("Segoe UI", 10.5F);
            chkOnlyUpcoming.ForeColor = Color.FromArgb(73, 80, 87);
            chkOnlyUpcoming.BackColor = Color.Transparent;
            chkOnlyUpcoming.Cursor = Cursors.Hand;
            chkOnlyUpcoming.CheckedChanged += chkOnlyUpcoming_CheckedChanged;

            btnRefresh.Text = "Vernieuwen";
            btnRefresh.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRefresh.Height = 38;
            btnRefresh.Margin = new Padding(4, 0, 0, 0);
            StyleButton(btnRefresh, Color.FromArgb(0, 120, 212));
            btnRefresh.Click += btnRefresh_Click;

            // dgvSchedule
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.AllowUserToDeleteRows = false;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.MultiSelect = false;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.Dock = DockStyle.Fill;
            StyleGrid(dgvSchedule);

            // lblStatus
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblStatus.ForeColor = Color.FromArgb(108, 117, 125);
            lblStatus.BackColor = Color.Transparent;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            Size = new Size(1200, 760);
            Controls.Add(pnlMain);
            Load += frmEmployeeSchedule_Load;

            pnlMain.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).EndInit();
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
        private Label lblTitle;
        private CheckBox chkOnlyUpcoming;
        private Button btnRefresh;
        private DataGridView dgvSchedule;
        private Label lblStatus;
    }
}