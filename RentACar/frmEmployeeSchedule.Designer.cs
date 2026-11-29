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
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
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
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185F));
            pnlTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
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
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            chkOnlyUpcoming.Text = "Alleen vanaf vandaag";
            chkOnlyUpcoming.Checked = true;
            chkOnlyUpcoming.AutoSize = true;
            chkOnlyUpcoming.Anchor = AnchorStyles.Left;
            chkOnlyUpcoming.CheckedChanged += chkOnlyUpcoming_CheckedChanged;

            btnRefresh.Text = "Vernieuwen";
            btnRefresh.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRefresh.Height = 36;
            btnRefresh.Margin = new Padding(4, 0, 0, 0);
            btnRefresh.Click += btnRefresh_Click;

            // dgvSchedule
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.AllowUserToDeleteRows = false;
            dgvSchedule.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvSchedule.BackgroundColor = SystemColors.Window;
            dgvSchedule.BorderStyle = BorderStyle.FixedSingle;
            dgvSchedule.GridColor = Color.FromArgb(226, 232, 240);
            dgvSchedule.ReadOnly = true;
            dgvSchedule.MultiSelect = false;
            dgvSchedule.RowHeadersVisible = false;
            dgvSchedule.ColumnHeadersHeight = 38;
            dgvSchedule.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.Dock = DockStyle.Fill;
            dgvSchedule.RowTemplate.Height = 34;

            // lblStatus
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1200, 760);
            Controls.Add(pnlMain);
            Load += frmEmployeeSchedule_Load;

            pnlMain.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).EndInit();
            ResumeLayout(false);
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

