namespace RentACar
{
    partial class userCtrlAdminOpeningTimes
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlTabOpeningTimesLayout = new TableLayoutPanel();
            pnlTabOpeningTimesHeaders = new TableLayoutPanel();
            pnlTabSchedule = new TableLayoutPanel();
            pnlTabTimeHeaders = new TableLayoutPanel();
            pnlTabOpeningTimesFooter = new TableLayoutPanel();
            pnlTabOpeningTimes = new TableLayoutPanel();
            lblTitle = new Label();
            lblDayHeader = new Label();
            lblOpenHeader = new Label();
            lblCloseHeader = new Label();
            lblClosedHeader = new Label();
            lblStatus = new Label();
            dateTimeTue = new DateTimePicker();
            dateTimeWed = new DateTimePicker();
            dateTimeThu = new DateTimePicker();
            dateTimeMon = new DateTimePicker();
            dateTimeFri = new DateTimePicker();
            dateTimeSat = new DateTimePicker();
            dateTimeSun = new DateTimePicker();
            chkMonClosed = new CheckBox();
            chkTueClosed = new CheckBox();
            chkWedClosed = new CheckBox();
            chkThuClosed = new CheckBox();
            chkFriClosed = new CheckBox();
            chkSatClosed = new CheckBox();
            chkSunClosed = new CheckBox();
            dateTimeMonClosed = new DateTimePicker();
            dateTimeTueClosed = new DateTimePicker();
            dateTimeWedClosed = new DateTimePicker();
            dateTimeThuClosed = new DateTimePicker();
            dateTimeSatClosed = new DateTimePicker();
            dateTimeFriClosed = new DateTimePicker();
            dateTimeSunClosed = new DateTimePicker();
            pnlTabDayLabels = new TableLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnSaveChanges = new Button();
            pnlTabOpeningTimesLayout.SuspendLayout();
            pnlTabOpeningTimesHeaders.SuspendLayout();
            pnlTabSchedule.SuspendLayout();
            pnlTabTimeHeaders.SuspendLayout();
            pnlTabOpeningTimesFooter.SuspendLayout();
            pnlTabOpeningTimes.SuspendLayout();
            pnlTabDayLabels.SuspendLayout();
            SuspendLayout();
            //
            // pnlTabOpeningTimesLayout
            //
            pnlTabOpeningTimesLayout.ColumnCount = 1;
            pnlTabOpeningTimesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabOpeningTimesLayout.RowCount = 5;
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 350F));
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            pnlTabOpeningTimesLayout.Controls.Add(lblTitle, 0, 0);
            pnlTabOpeningTimesLayout.Controls.Add(pnlTabOpeningTimesHeaders, 0, 1);
            pnlTabOpeningTimesLayout.Controls.Add(pnlTabSchedule, 0, 2);
            pnlTabOpeningTimesLayout.Controls.Add(pnlTabOpeningTimesFooter, 0, 4);
            pnlTabOpeningTimesLayout.Dock = DockStyle.Fill;
            pnlTabOpeningTimesLayout.Padding = new Padding(12, 8, 12, 8);
            pnlTabOpeningTimesLayout.Name = "pnlTabOpeningTimesLayout";
            pnlTabOpeningTimesLayout.Size = new Size(1182, 560);
            pnlTabOpeningTimesLayout.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Text = "Openingstijden beheren";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlTabOpeningTimesHeaders
            //
            pnlTabOpeningTimesHeaders.BackColor = Color.FromArgb(241, 245, 249);
            pnlTabOpeningTimesHeaders.ColumnCount = 2;
            pnlTabOpeningTimesHeaders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlTabOpeningTimesHeaders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            pnlTabOpeningTimesHeaders.Controls.Add(lblDayHeader, 0, 0);
            pnlTabOpeningTimesHeaders.Controls.Add(pnlTabTimeHeaders, 1, 0);
            pnlTabOpeningTimesHeaders.Dock = DockStyle.Fill;
            pnlTabOpeningTimesHeaders.Margin = new Padding(0);
            pnlTabOpeningTimesHeaders.RowCount = 1;
            pnlTabOpeningTimesHeaders.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // lblDayHeader
            //
            lblDayHeader.Dock = DockStyle.Fill;
            lblDayHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDayHeader.Padding = new Padding(12, 0, 0, 0);
            lblDayHeader.Text = "Dag";
            lblDayHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlTabTimeHeaders
            //
            pnlTabTimeHeaders.ColumnCount = 3;
            pnlTabTimeHeaders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabTimeHeaders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabTimeHeaders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlTabTimeHeaders.Controls.Add(lblOpenHeader, 0, 0);
            pnlTabTimeHeaders.Controls.Add(lblCloseHeader, 1, 0);
            pnlTabTimeHeaders.Controls.Add(lblClosedHeader, 2, 0);
            pnlTabTimeHeaders.Dock = DockStyle.Fill;
            pnlTabTimeHeaders.Margin = new Padding(0);
            pnlTabTimeHeaders.Padding = new Padding(4, 0, 4, 0);
            pnlTabTimeHeaders.RowCount = 1;
            pnlTabTimeHeaders.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // header labels
            //
            lblOpenHeader.Dock = DockStyle.Fill;
            lblOpenHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOpenHeader.Text = "Open vanaf";
            lblOpenHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblOpenHeader.Padding = new Padding(10, 0, 0, 0);

            lblCloseHeader.Dock = DockStyle.Fill;
            lblCloseHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCloseHeader.Text = "Open tot";
            lblCloseHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblCloseHeader.Padding = new Padding(10, 0, 0, 0);

            lblClosedHeader.Dock = DockStyle.Fill;
            lblClosedHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblClosedHeader.Text = "Gesloten";
            lblClosedHeader.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlTabSchedule
            //
            pnlTabSchedule.BackColor = SystemColors.Window;
            pnlTabSchedule.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            pnlTabSchedule.ColumnCount = 2;
            pnlTabSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlTabSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            pnlTabSchedule.Controls.Add(pnlTabDayLabels, 0, 0);
            pnlTabSchedule.Controls.Add(pnlTabOpeningTimes, 1, 0);
            pnlTabSchedule.Dock = DockStyle.Fill;
            pnlTabSchedule.Margin = new Padding(0);
            pnlTabSchedule.RowCount = 1;
            pnlTabSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // pnlTabOpeningTimesFooter
            //
            pnlTabOpeningTimesFooter.ColumnCount = 2;
            pnlTabOpeningTimesFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabOpeningTimesFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            pnlTabOpeningTimesFooter.Controls.Add(lblStatus, 0, 0);
            pnlTabOpeningTimesFooter.Controls.Add(btnSaveChanges, 1, 0);
            pnlTabOpeningTimesFooter.Dock = DockStyle.Fill;
            pnlTabOpeningTimesFooter.Margin = new Padding(0);
            pnlTabOpeningTimesFooter.RowCount = 1;
            pnlTabOpeningTimesFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // lblStatus
            //
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlTabOpeningTimes
            //
            pnlTabOpeningTimes.ColumnCount = 3;
            pnlTabOpeningTimes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabOpeningTimes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabOpeningTimes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlTabOpeningTimes.Controls.Add(dateTimeMon, 0, 0);
            pnlTabOpeningTimes.Controls.Add(dateTimeTue, 0, 1);
            pnlTabOpeningTimes.Controls.Add(dateTimeWed, 0, 2);
            pnlTabOpeningTimes.Controls.Add(dateTimeThu, 0, 3);
            pnlTabOpeningTimes.Controls.Add(dateTimeFri, 0, 4);
            pnlTabOpeningTimes.Controls.Add(dateTimeSat, 0, 5);
            pnlTabOpeningTimes.Controls.Add(dateTimeSun, 0, 6);
            pnlTabOpeningTimes.Controls.Add(dateTimeMonClosed, 1, 0);
            pnlTabOpeningTimes.Controls.Add(dateTimeTueClosed, 1, 1);
            pnlTabOpeningTimes.Controls.Add(dateTimeWedClosed, 1, 2);
            pnlTabOpeningTimes.Controls.Add(dateTimeThuClosed, 1, 3);
            pnlTabOpeningTimes.Controls.Add(dateTimeFriClosed, 1, 4);
            pnlTabOpeningTimes.Controls.Add(dateTimeSatClosed, 1, 5);
            pnlTabOpeningTimes.Controls.Add(dateTimeSunClosed, 1, 6);
            pnlTabOpeningTimes.Controls.Add(chkMonClosed, 2, 0);
            pnlTabOpeningTimes.Controls.Add(chkTueClosed, 2, 1);
            pnlTabOpeningTimes.Controls.Add(chkWedClosed, 2, 2);
            pnlTabOpeningTimes.Controls.Add(chkThuClosed, 2, 3);
            pnlTabOpeningTimes.Controls.Add(chkFriClosed, 2, 4);
            pnlTabOpeningTimes.Controls.Add(chkSatClosed, 2, 5);
            pnlTabOpeningTimes.Controls.Add(chkSunClosed, 2, 6);
            pnlTabOpeningTimes.Dock = DockStyle.Fill;
            pnlTabOpeningTimes.Margin = new Padding(0);
            pnlTabOpeningTimes.Name = "pnlTabOpeningTimes";
            pnlTabOpeningTimes.Padding = new Padding(4, 0, 4, 0);
            pnlTabOpeningTimes.RowCount = 7;
            for (int i = 0; i < 7; i++)
            {
                pnlTabOpeningTimes.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            }
            pnlTabOpeningTimes.TabIndex = 0;
            //
            // Checkboxes
            //
            ConfigureClosedCheckBox(chkMonClosed, "chkMonClosed", 8);
            ConfigureClosedCheckBox(chkTueClosed, "chkTueClosed", 9);
            ConfigureClosedCheckBox(chkWedClosed, "chkWedClosed", 10);
            ConfigureClosedCheckBox(chkThuClosed, "chkThuClosed", 11);
            ConfigureClosedCheckBox(chkFriClosed, "chkFriClosed", 12);
            ConfigureClosedCheckBox(chkSatClosed, "chkSatClosed", 13);
            ConfigureClosedCheckBox(chkSunClosed, "chkSunClosed", 14);
            //
            // pnlTabDayLabels
            //
            pnlTabDayLabels.ColumnCount = 1;
            pnlTabDayLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabDayLabels.Controls.Add(label1, 0, 0);
            pnlTabDayLabels.Controls.Add(label2, 0, 1);
            pnlTabDayLabels.Controls.Add(label3, 0, 2);
            pnlTabDayLabels.Controls.Add(label4, 0, 3);
            pnlTabDayLabels.Controls.Add(label5, 0, 4);
            pnlTabDayLabels.Controls.Add(label6, 0, 5);
            pnlTabDayLabels.Controls.Add(label7, 0, 6);
            pnlTabDayLabels.Dock = DockStyle.Fill;
            pnlTabDayLabels.Margin = new Padding(0);
            pnlTabDayLabels.Name = "pnlTabDayLabels";
            pnlTabDayLabels.RowCount = 7;
            for (int i = 0; i < 7; i++)
            {
                pnlTabDayLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            }
            pnlTabDayLabels.TabIndex = 1;
            //
            // Day labels
            //
            ConfigureDayLabel(label1, "label1", "Maandag", 0);
            ConfigureDayLabel(label2, "label2", "Dinsdag", 1);
            ConfigureDayLabel(label3, "label3", "Woensdag", 2);
            ConfigureDayLabel(label4, "label4", "Donderdag", 3);
            ConfigureDayLabel(label5, "label5", "Vrijdag", 4);
            ConfigureDayLabel(label6, "label6", "Zaterdag", 5);
            ConfigureDayLabel(label7, "label7", "Zondag", 6);
            //
            // btnSaveChanges
            //
            btnSaveChanges.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnSaveChanges.Height = 36;
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.TabIndex = 2;
            btnSaveChanges.Text = "Opslaan";
            btnSaveChanges.BackColor = Color.FromArgb(37, 99, 235);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.FlatAppearance.BorderSize = 0;
            btnSaveChanges.UseVisualStyleBackColor = false;
            btnSaveChanges.Click += btnSaveChanges_Click;
            //
            // userCtrlAdminOpeningTimes
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            Controls.Add(pnlTabOpeningTimesLayout);
            Name = "userCtrlAdminOpeningTimes";
            Size = new Size(1182, 560);
            pnlTabOpeningTimesLayout.ResumeLayout(false);
            pnlTabOpeningTimesHeaders.ResumeLayout(false);
            pnlTabSchedule.ResumeLayout(false);
            pnlTabTimeHeaders.ResumeLayout(false);
            pnlTabOpeningTimesFooter.ResumeLayout(false);
            pnlTabOpeningTimes.ResumeLayout(false);
            pnlTabOpeningTimes.PerformLayout();
            pnlTabDayLabels.ResumeLayout(false);
            pnlTabDayLabels.PerformLayout();
            ResumeLayout(false);
        }

        private void ConfigureClosedCheckBox(CheckBox checkBox, string name, int tabIndex)
        {
            checkBox.AutoSize = true;
            checkBox.Anchor = AnchorStyles.None;
            checkBox.Name = name;
            checkBox.TabIndex = tabIndex;
            checkBox.Text = "Gesloten";
            checkBox.UseVisualStyleBackColor = true;
            checkBox.Click += ChangeEnabledForOpened;
        }

        private static void ConfigureDayLabel(Label label, string name, string text, int tabIndex)
        {
            label.AutoSize = false;
            label.Dock = DockStyle.Fill;
            label.Padding = new Padding(12, 0, 0, 0);
            label.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            label.Name = name;
            label.TabIndex = tabIndex;
            label.Text = text;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        #endregion

        private TableLayoutPanel pnlTabOpeningTimesLayout;
        private TableLayoutPanel pnlTabOpeningTimesHeaders;
        private TableLayoutPanel pnlTabSchedule;
        private TableLayoutPanel pnlTabTimeHeaders;
        private TableLayoutPanel pnlTabOpeningTimesFooter;
        private TableLayoutPanel pnlTabOpeningTimes;
        private Label lblTitle;
        private Label lblDayHeader;
        private Label lblOpenHeader;
        private Label lblCloseHeader;
        private Label lblClosedHeader;
        private Label lblStatus;
        private DateTimePicker dateTimeTue;
        private DateTimePicker dateTimeWed;
        private DateTimePicker dateTimeThu;
        private DateTimePicker dateTimeMon;
        private DateTimePicker dateTimeFri;
        private DateTimePicker dateTimeSat;
        private DateTimePicker dateTimeSun;
        private CheckBox chkMonClosed;
        private CheckBox chkTueClosed;
        private CheckBox chkWedClosed;
        private CheckBox chkThuClosed;
        private CheckBox chkFriClosed;
        private CheckBox chkSatClosed;
        private CheckBox chkSunClosed;
        private TableLayoutPanel pnlTabDayLabels;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private DateTimePicker dateTimeMonClosed;
        private DateTimePicker dateTimeTueClosed;
        private DateTimePicker dateTimeWedClosed;
        private DateTimePicker dateTimeThuClosed;
        private DateTimePicker dateTimeSatClosed;
        private DateTimePicker dateTimeFriClosed;
        private DateTimePicker dateTimeSunClosed;
        private Button btnSaveChanges;
    }
}
