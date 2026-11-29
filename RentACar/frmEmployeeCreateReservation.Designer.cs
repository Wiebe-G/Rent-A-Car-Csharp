namespace RentACar
{
    partial class frmEmployeeCreateReservation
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
            lblTitle = new Label();
            grpReservationDetails = new GroupBox();
            pnlForm = new TableLayoutPanel();
            lblCustomer = new Label();
            cmbCustomer = new ComboBox();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblStartTime = new Label();
            dtpStartTime = new DateTimePicker();
            lblEndDate = new Label();
            dtpEndDate = new DateTimePicker();
            lblEndTime = new Label();
            dtpEndTime = new DateTimePicker();
            btnCheckAvailability = new Button();
            dgvAvailableCars = new DataGridView();
            pnlFooter = new TableLayoutPanel();
            lblSummary = new Label();
            btnCreateReservation = new Button();

            pnlMain.SuspendLayout();
            grpReservationDetails.SuspendLayout();
            pnlForm.SuspendLayout();
            pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableCars).BeginInit();
            SuspendLayout();

            // pnlMain
            pnlMain.ColumnCount = 1;
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlMain.RowCount = 4;
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(0);
            pnlMain.Controls.Add(lblTitle, 0, 0);
            pnlMain.Controls.Add(grpReservationDetails, 0, 1);
            pnlMain.Controls.Add(dgvAvailableCars, 0, 2);
            pnlMain.Controls.Add(pnlFooter, 0, 3);

            // lblTitle
            lblTitle.Text = "Nieuwe balie-reservering aanmaken";
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            // grpReservationDetails
            grpReservationDetails.Text = "Klant en huurperiode";
            grpReservationDetails.Dock = DockStyle.Fill;
            grpReservationDetails.Padding = new Padding(10, 6, 10, 8);
            grpReservationDetails.Margin = new Padding(0, 0, 0, 10);
            grpReservationDetails.Controls.Add(pnlForm);

            // pnlForm
            pnlForm.ColumnCount = 6;
            pnlForm.RowCount = 3;
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95F));
            pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95F));
            pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            pnlForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            pnlForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            pnlForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            lblCustomer.Text = "Klant:";
            lblCustomer.Dock = DockStyle.Fill;
            lblCustomer.TextAlign = ContentAlignment.MiddleLeft;

            cmbCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.Margin = new Padding(3, 0, 14, 0);

            btnCheckAvailability.Text = "Beschikbaarheid vernieuwen";
            btnCheckAvailability.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnCheckAvailability.Height = 34;
            btnCheckAvailability.Margin = new Padding(6, 0, 0, 0);
            btnCheckAvailability.Click += btnCheckAvailability_Click;

            lblStartDate.Text = "Ophaaldatum:";
            lblStartDate.Dock = DockStyle.Fill;
            lblStartDate.TextAlign = ContentAlignment.MiddleLeft;

            dtpStartDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.CustomFormat = "dd-MM-yyyy";
            dtpStartDate.Margin = new Padding(3, 0, 14, 0);
            dtpStartDate.ValueChanged += Period_ValueChanged;

            lblStartTime.Text = "Ophaaltijd:";
            lblStartTime.Dock = DockStyle.Fill;
            lblStartTime.TextAlign = ContentAlignment.MiddleLeft;

            dtpStartTime.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "HH:mm";
            dtpStartTime.ShowUpDown = true;
            dtpStartTime.Margin = new Padding(3, 0, 14, 0);
            dtpStartTime.ValueChanged += Period_ValueChanged;

            lblEndDate.Text = "Inleverdatum:";
            lblEndDate.Dock = DockStyle.Fill;
            lblEndDate.TextAlign = ContentAlignment.MiddleLeft;

            dtpEndDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpEndDate.Format = DateTimePickerFormat.Custom;
            dtpEndDate.CustomFormat = "dd-MM-yyyy";
            dtpEndDate.Margin = new Padding(3, 0, 14, 0);
            dtpEndDate.ValueChanged += Period_ValueChanged;

            lblEndTime.Text = "Inlevertijd:";
            lblEndTime.Dock = DockStyle.Fill;
            lblEndTime.TextAlign = ContentAlignment.MiddleLeft;

            dtpEndTime.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.CustomFormat = "HH:mm";
            dtpEndTime.ShowUpDown = true;
            dtpEndTime.Margin = new Padding(3, 0, 14, 0);
            dtpEndTime.ValueChanged += Period_ValueChanged;

            pnlForm.Controls.Add(lblCustomer, 0, 0);
            pnlForm.Controls.Add(cmbCustomer, 1, 0);
            pnlForm.SetColumnSpan(cmbCustomer, 3);
            pnlForm.Controls.Add(btnCheckAvailability, 4, 0);
            pnlForm.SetColumnSpan(btnCheckAvailability, 2);

            pnlForm.Controls.Add(lblStartDate, 0, 1);
            pnlForm.Controls.Add(dtpStartDate, 1, 1);
            pnlForm.Controls.Add(lblStartTime, 2, 1);
            pnlForm.Controls.Add(dtpStartTime, 3, 1);

            pnlForm.Controls.Add(lblEndDate, 0, 2);
            pnlForm.Controls.Add(dtpEndDate, 1, 2);
            pnlForm.Controls.Add(lblEndTime, 2, 2);
            pnlForm.Controls.Add(dtpEndTime, 3, 2);

            // dgvAvailableCars
            dgvAvailableCars.AllowUserToAddRows = false;
            dgvAvailableCars.AllowUserToDeleteRows = false;
            dgvAvailableCars.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvAvailableCars.BackgroundColor = SystemColors.Window;
            dgvAvailableCars.BorderStyle = BorderStyle.FixedSingle;
            dgvAvailableCars.GridColor = Color.FromArgb(226, 232, 240);
            dgvAvailableCars.ReadOnly = true;
            dgvAvailableCars.MultiSelect = false;
            dgvAvailableCars.RowHeadersVisible = false;
            dgvAvailableCars.ColumnHeadersHeight = 38;
            dgvAvailableCars.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAvailableCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvailableCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvailableCars.Dock = DockStyle.Fill;
            dgvAvailableCars.Margin = new Padding(0, 0, 0, 8);
            dgvAvailableCars.RowTemplate.Height = 34;
            dgvAvailableCars.SelectionChanged += dgvAvailableCars_SelectionChanged;

            // pnlFooter
            pnlFooter.ColumnCount = 2;
            pnlFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            pnlFooter.RowCount = 1;
            pnlFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Controls.Add(lblSummary, 0, 0);
            pnlFooter.Controls.Add(btnCreateReservation, 1, 0);

            lblSummary.Dock = DockStyle.Fill;
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            btnCreateReservation.Text = "Reservering vastleggen";
            btnCreateReservation.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnCreateReservation.Height = 38;
            btnCreateReservation.BackColor = Color.FromArgb(22, 163, 74);
            btnCreateReservation.ForeColor = Color.White;
            btnCreateReservation.FlatStyle = FlatStyle.Flat;
            btnCreateReservation.FlatAppearance.BorderSize = 0;
            btnCreateReservation.UseVisualStyleBackColor = false;
            btnCreateReservation.Click += btnCreateReservation_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(1200, 760);
            Controls.Add(pnlMain);
            Load += frmEmployeeCreateReservation_Load;

            pnlMain.ResumeLayout(false);
            grpReservationDetails.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAvailableCars).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel pnlMain;
        private Label lblTitle;
        private GroupBox grpReservationDetails;
        private TableLayoutPanel pnlForm;
        private Label lblCustomer;
        private ComboBox cmbCustomer;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblStartTime;
        private DateTimePicker dtpStartTime;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblEndTime;
        private DateTimePicker dtpEndTime;
        private Button btnCheckAvailability;
        private DataGridView dgvAvailableCars;
        private TableLayoutPanel pnlFooter;
        private Label lblSummary;
        private Button btnCreateReservation;
    }
}

