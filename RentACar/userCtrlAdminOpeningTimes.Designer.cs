namespace RentACar
{
    partial class userCtrlAdminOpeningTimes
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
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
            pnlTabOpeningTimesLayout.RowCount = 4;
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabOpeningTimesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            pnlTabOpeningTimesLayout.Controls.Add(lblTitle, 0, 0);
            pnlTabOpeningTimesLayout.Controls.Add(pnlTabOpeningTimesHeaders, 0, 1);
            pnlTabOpeningTimesLayout.Controls.Add(pnlTabSchedule, 0, 2);
            pnlTabOpeningTimesLayout.Controls.Add(pnlTabOpeningTimesFooter, 0, 3);
            pnlTabOpeningTimesLayout.Dock = DockStyle.Fill;
            pnlTabOpeningTimesLayout.Padding = new Padding(18, 12, 18, 12);
            pnlTabOpeningTimesLayout.Name = "pnlTabOpeningTimesLayout";
            pnlTabOpeningTimesLayout.Size = new Size(1182, 493);
            pnlTabOpeningTimesLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Text = "Openingstijden beheren";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTabOpeningTimesHeaders
            // 
            pnlTabOpeningTimesHeaders.ColumnCount = 2;
            pnlTabOpeningTimesHeaders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlTabOpeningTimesHeaders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            pnlTabOpeningTimesHeaders.Controls.Add(lblDayHeader, 0, 0);
            pnlTabOpeningTimesHeaders.Controls.Add(pnlTabTimeHeaders, 1, 0);
            pnlTabOpeningTimesHeaders.Dock = DockStyle.Fill;
            pnlTabOpeningTimesHeaders.RowCount = 1;
            pnlTabOpeningTimesHeaders.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // 
            // lblDayHeader
            // 
            lblDayHeader.Dock = DockStyle.Fill;
            lblDayHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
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
            pnlTabTimeHeaders.RowCount = 1;
            pnlTabTimeHeaders.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // 
            // header labels
            // 
            lblOpenHeader.Dock = DockStyle.Fill;
            lblOpenHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOpenHeader.Text = "Open vanaf";
            lblOpenHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblCloseHeader.Dock = DockStyle.Fill;
            lblCloseHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCloseHeader.Text = "Open tot";
            lblCloseHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblClosedHeader.Dock = DockStyle.Fill;
            lblClosedHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblClosedHeader.Text = "Gesloten";
            lblClosedHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTabSchedule
            // 
            pnlTabSchedule.ColumnCount = 2;
            pnlTabSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlTabSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            pnlTabSchedule.Controls.Add(pnlTabDayLabels, 0, 0);
            pnlTabSchedule.Controls.Add(pnlTabOpeningTimes, 1, 0);
            pnlTabSchedule.Dock = DockStyle.Fill;
            pnlTabSchedule.RowCount = 1;
            pnlTabSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // 
            // pnlTabOpeningTimesFooter
            // 
            pnlTabOpeningTimesFooter.ColumnCount = 2;
            pnlTabOpeningTimesFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTabOpeningTimesFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlTabOpeningTimesFooter.Controls.Add(lblStatus, 0, 0);
            pnlTabOpeningTimesFooter.Controls.Add(btnSaveChanges, 1, 0);
            pnlTabOpeningTimesFooter.Dock = DockStyle.Fill;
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
            pnlTabOpeningTimes.Controls.Add(dateTimeTue, 0, 1);
            pnlTabOpeningTimes.Controls.Add(dateTimeWed, 0, 2);
            pnlTabOpeningTimes.Controls.Add(dateTimeThu, 0, 3);
            pnlTabOpeningTimes.Controls.Add(dateTimeMon, 0, 0);
            pnlTabOpeningTimes.Controls.Add(dateTimeFri, 0, 4);
            pnlTabOpeningTimes.Controls.Add(dateTimeSat, 0, 5);
            pnlTabOpeningTimes.Controls.Add(dateTimeSun, 0, 6);
            pnlTabOpeningTimes.Controls.Add(chkMonClosed, 2, 0);
            pnlTabOpeningTimes.Controls.Add(chkTueClosed, 2, 1);
            pnlTabOpeningTimes.Controls.Add(chkWedClosed, 2, 2);
            pnlTabOpeningTimes.Controls.Add(chkThuClosed, 2, 3);
            pnlTabOpeningTimes.Controls.Add(chkFriClosed, 2, 4);
            pnlTabOpeningTimes.Controls.Add(chkSatClosed, 2, 5);
            pnlTabOpeningTimes.Controls.Add(chkSunClosed, 2, 6);
            pnlTabOpeningTimes.Controls.Add(dateTimeMonClosed, 1, 0);
            pnlTabOpeningTimes.Controls.Add(dateTimeTueClosed, 1, 1);
            pnlTabOpeningTimes.Controls.Add(dateTimeWedClosed, 1, 2);
            pnlTabOpeningTimes.Controls.Add(dateTimeThuClosed, 1, 3);
            pnlTabOpeningTimes.Controls.Add(dateTimeFriClosed, 1, 4);
            pnlTabOpeningTimes.Controls.Add(dateTimeSunClosed, 1, 6);
            pnlTabOpeningTimes.Controls.Add(dateTimeSatClosed, 1, 5);
            pnlTabOpeningTimes.Dock = DockStyle.Fill;
            pnlTabOpeningTimes.Location = new Point(239, 3);
            pnlTabOpeningTimes.Name = "pnlTabOpeningTimes";
            pnlTabOpeningTimes.RowCount = 7;
            pnlTabOpeningTimes.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabOpeningTimes.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabOpeningTimes.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabOpeningTimes.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabOpeningTimes.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabOpeningTimes.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabOpeningTimes.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabOpeningTimes.Padding = new Padding(4, 0, 4, 0);
            pnlTabOpeningTimes.Size = new Size(703, 363);
            pnlTabOpeningTimes.TabIndex = 0;
            // 
            // dateTimeTue
            // 
            dateTimeTue.Format = DateTimePickerFormat.Time;
            dateTimeTue.Location = new Point(3, 54);
            dateTimeTue.Name = "dateTimeTue";
            dateTimeTue.ShowUpDown = true;
            dateTimeTue.Size = new Size(250, 27);
            dateTimeTue.TabIndex = 1;
            // 
            // dateTimeWed
            // 
            dateTimeWed.Format = DateTimePickerFormat.Time;
            dateTimeWed.Location = new Point(3, 105);
            dateTimeWed.Name = "dateTimeWed";
            dateTimeWed.ShowUpDown = true;
            dateTimeWed.Size = new Size(250, 27);
            dateTimeWed.TabIndex = 2;
            // 
            // dateTimeThu
            // 
            dateTimeThu.Format = DateTimePickerFormat.Time;
            dateTimeThu.Location = new Point(3, 156);
            dateTimeThu.Name = "dateTimeThu";
            dateTimeThu.ShowUpDown = true;
            dateTimeThu.Size = new Size(250, 27);
            dateTimeThu.TabIndex = 3;
            // 
            // dateTimeMon
            // 
            dateTimeMon.Format = DateTimePickerFormat.Time;
            dateTimeMon.Location = new Point(3, 3);
            dateTimeMon.Name = "dateTimeMon";
            dateTimeMon.ShowUpDown = true;
            dateTimeMon.Size = new Size(250, 27);
            dateTimeMon.TabIndex = 4;
            dateTimeMon.Value = new DateTime(2026, 11, 20, 9, 0, 0, 0);
            // 
            // dateTimeFri
            // 
            dateTimeFri.Format = DateTimePickerFormat.Time;
            dateTimeFri.Location = new Point(3, 207);
            dateTimeFri.Name = "dateTimeFri";
            dateTimeFri.ShowUpDown = true;
            dateTimeFri.Size = new Size(250, 27);
            dateTimeFri.TabIndex = 5;
            // 
            // dateTimeSat
            // 
            dateTimeSat.Format = DateTimePickerFormat.Time;
            dateTimeSat.Location = new Point(3, 258);
            dateTimeSat.Name = "dateTimeSat";
            dateTimeSat.ShowUpDown = true;
            dateTimeSat.Size = new Size(250, 27);
            dateTimeSat.TabIndex = 6;
            // 
            // dateTimeSun
            // 
            dateTimeSun.Format = DateTimePickerFormat.Time;
            dateTimeSun.Location = new Point(3, 309);
            dateTimeSun.Name = "dateTimeSun";
            dateTimeSun.ShowUpDown = true;
            dateTimeSun.Size = new Size(250, 27);
            dateTimeSun.TabIndex = 7;
            // 
            // chkMonClosed
            // 
            chkMonClosed.AutoSize = true;
            chkMonClosed.Dock = DockStyle.Fill;
            chkMonClosed.Location = new Point(565, 3);
            chkMonClosed.Name = "chkMonClosed";
            chkMonClosed.Size = new Size(135, 45);
            chkMonClosed.TabIndex = 8;
            chkMonClosed.Text = "Gesloten";
            chkMonClosed.TextAlign = ContentAlignment.MiddleCenter;
            chkMonClosed.UseVisualStyleBackColor = true;
            chkMonClosed.Click += ChangeEnabledForOpened;
            // 
            // chkTueClosed
            // 
            chkTueClosed.AutoSize = true;
            chkTueClosed.Dock = DockStyle.Fill;
            chkTueClosed.Location = new Point(565, 54);
            chkTueClosed.Name = "chkTueClosed";
            chkTueClosed.Size = new Size(135, 45);
            chkTueClosed.TabIndex = 9;
            chkTueClosed.Text = "Gesloten";
            chkTueClosed.TextAlign = ContentAlignment.MiddleCenter;
            chkTueClosed.UseVisualStyleBackColor = true;
            chkTueClosed.Click += ChangeEnabledForOpened;
            // 
            // chkWedClosed
            // 
            chkWedClosed.AutoSize = true;
            chkWedClosed.Dock = DockStyle.Fill;
            chkWedClosed.Location = new Point(565, 105);
            chkWedClosed.Name = "chkWedClosed";
            chkWedClosed.Size = new Size(135, 45);
            chkWedClosed.TabIndex = 10;
            chkWedClosed.Text = "Gesloten";
            chkWedClosed.TextAlign = ContentAlignment.MiddleCenter;
            chkWedClosed.UseVisualStyleBackColor = true;
            chkWedClosed.Click += ChangeEnabledForOpened;
            // 
            // chkThuClosed
            // 
            chkThuClosed.AutoSize = true;
            chkThuClosed.Dock = DockStyle.Fill;
            chkThuClosed.Location = new Point(565, 156);
            chkThuClosed.Name = "chkThuClosed";
            chkThuClosed.Size = new Size(135, 45);
            chkThuClosed.TabIndex = 11;
            chkThuClosed.Text = "Gesloten";
            chkThuClosed.TextAlign = ContentAlignment.MiddleCenter;
            chkThuClosed.UseVisualStyleBackColor = true;
            chkThuClosed.Click += ChangeEnabledForOpened;
            // 
            // chkFriClosed
            // 
            chkFriClosed.AutoSize = true;
            chkFriClosed.Dock = DockStyle.Fill;
            chkFriClosed.Location = new Point(565, 207);
            chkFriClosed.Name = "chkFriClosed";
            chkFriClosed.Size = new Size(135, 45);
            chkFriClosed.TabIndex = 12;
            chkFriClosed.Text = "Gesloten";
            chkFriClosed.TextAlign = ContentAlignment.MiddleCenter;
            chkFriClosed.UseVisualStyleBackColor = true;
            chkFriClosed.Click += ChangeEnabledForOpened;
            // 
            // chkSatClosed
            // 
            chkSatClosed.AutoSize = true;
            chkSatClosed.Dock = DockStyle.Fill;
            chkSatClosed.Location = new Point(565, 258);
            chkSatClosed.Name = "chkSatClosed";
            chkSatClosed.Size = new Size(135, 45);
            chkSatClosed.TabIndex = 13;
            chkSatClosed.Text = "Gesloten";
            chkSatClosed.TextAlign = ContentAlignment.MiddleCenter;
            chkSatClosed.UseVisualStyleBackColor = true;
            chkSatClosed.Click += ChangeEnabledForOpened;
            // 
            // chkSunClosed
            // 
            chkSunClosed.AutoSize = true;
            chkSunClosed.Dock = DockStyle.Fill;
            chkSunClosed.Location = new Point(565, 309);
            chkSunClosed.Name = "chkSunClosed";
            chkSunClosed.Size = new Size(135, 51);
            chkSunClosed.TabIndex = 14;
            chkSunClosed.Text = "Gesloten";
            chkSunClosed.TextAlign = ContentAlignment.MiddleCenter;
            chkSunClosed.UseVisualStyleBackColor = true;
            chkSunClosed.Click += ChangeEnabledForOpened;
            // 
            // dateTimeMonClosed
            // 
            dateTimeMonClosed.Format = DateTimePickerFormat.Time;
            dateTimeMonClosed.Location = new Point(284, 3);
            dateTimeMonClosed.Name = "dateTimeMonClosed";
            dateTimeMonClosed.ShowUpDown = true;
            dateTimeMonClosed.Size = new Size(250, 27);
            dateTimeMonClosed.TabIndex = 15;
            // 
            // dateTimeTueClosed
            // 
            dateTimeTueClosed.Format = DateTimePickerFormat.Time;
            dateTimeTueClosed.Location = new Point(284, 54);
            dateTimeTueClosed.Name = "dateTimeTueClosed";
            dateTimeTueClosed.ShowUpDown = true;
            dateTimeTueClosed.Size = new Size(250, 27);
            dateTimeTueClosed.TabIndex = 16;
            // 
            // dateTimeWedClosed
            // 
            dateTimeWedClosed.Format = DateTimePickerFormat.Time;
            dateTimeWedClosed.Location = new Point(284, 105);
            dateTimeWedClosed.Name = "dateTimeWedClosed";
            dateTimeWedClosed.ShowUpDown = true;
            dateTimeWedClosed.Size = new Size(250, 27);
            dateTimeWedClosed.TabIndex = 17;
            // 
            // dateTimeThuClosed
            // 
            dateTimeThuClosed.Format = DateTimePickerFormat.Time;
            dateTimeThuClosed.Location = new Point(284, 156);
            dateTimeThuClosed.Name = "dateTimeThuClosed";
            dateTimeThuClosed.ShowUpDown = true;
            dateTimeThuClosed.Size = new Size(250, 27);
            dateTimeThuClosed.TabIndex = 18;
            // 
            // dateTimeSatClosed
            // 
            dateTimeSatClosed.Format = DateTimePickerFormat.Time;
            dateTimeSatClosed.Location = new Point(284, 258);
            dateTimeSatClosed.Name = "dateTimeSatClosed";
            dateTimeSatClosed.ShowUpDown = true;
            dateTimeSatClosed.Size = new Size(250, 27);
            dateTimeSatClosed.TabIndex = 19;
            // 
            // dateTimeFriClosed
            // 
            dateTimeFriClosed.Format = DateTimePickerFormat.Time;
            dateTimeFriClosed.Location = new Point(284, 207);
            dateTimeFriClosed.Name = "dateTimeFriClosed";
            dateTimeFriClosed.ShowUpDown = true;
            dateTimeFriClosed.Size = new Size(250, 27);
            dateTimeFriClosed.TabIndex = 20;
            // 
            // dateTimeSunClosed
            // 
            dateTimeSunClosed.Format = DateTimePickerFormat.Time;
            dateTimeSunClosed.Location = new Point(284, 309);
            dateTimeSunClosed.Name = "dateTimeSunClosed";
            dateTimeSunClosed.ShowUpDown = true;
            dateTimeSunClosed.Size = new Size(250, 27);
            dateTimeSunClosed.TabIndex = 21;
            // 
            // pnlTabDayLabels
            // 
            pnlTabDayLabels.ColumnCount = 3;
            pnlTabDayLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            pnlTabDayLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            pnlTabDayLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            pnlTabDayLabels.Controls.Add(label1, 1, 0);
            pnlTabDayLabels.Controls.Add(label2, 1, 1);
            pnlTabDayLabels.Controls.Add(label3, 1, 2);
            pnlTabDayLabels.Controls.Add(label4, 1, 3);
            pnlTabDayLabels.Controls.Add(label5, 1, 4);
            pnlTabDayLabels.Controls.Add(label6, 1, 5);
            pnlTabDayLabels.Controls.Add(label7, 1, 6);
            pnlTabDayLabels.Dock = DockStyle.Fill;
            pnlTabDayLabels.Location = new Point(3, 3);
            pnlTabDayLabels.Name = "pnlTabDayLabels";
            pnlTabDayLabels.RowCount = 7;
            pnlTabDayLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabDayLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabDayLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabDayLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabDayLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabDayLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabDayLabels.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            pnlTabDayLabels.Size = new Size(230, 363);
            pnlTabDayLabels.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 0);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 0;
            label1.Text = "Maandag";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 51);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 1;
            label2.Text = "Dinsdag";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(37, 102);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 2;
            label3.Text = "Woensdag";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(37, 153);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 3;
            label4.Text = "Donderdag";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 204);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 4;
            label5.Text = "Vrijdag";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(37, 255);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 5;
            label6.Text = "Zaterdag";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(37, 306);
            label7.Name = "label7";
            label7.Size = new Size(61, 20);
            label7.TabIndex = 6;
            label7.Text = "Zondag";
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Location = new Point(239, 372);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(94, 29);
            btnSaveChanges.TabIndex = 2;
            btnSaveChanges.Text = "Opslaan";
            btnSaveChanges.Dock = DockStyle.Fill;
            btnSaveChanges.UseVisualStyleBackColor = true;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // userCtrlAdminOpeningTimes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            Controls.Add(pnlTabOpeningTimesLayout);
            Name = "userCtrlAdminOpeningTimes";
            Size = new Size(1182, 493);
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
