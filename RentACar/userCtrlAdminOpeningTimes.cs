using MySql.Data.MySqlClient;

namespace RentACar
{
    public partial class userCtrlAdminOpeningTimes : UserControl
    {
        private readonly Passwords _passwords = new();
        private readonly bool _canEdit;
        private readonly (string Day, DateTimePicker Open, DateTimePicker Close, CheckBox Closed)[] _dayControls;

        public userCtrlAdminOpeningTimes() : this(true)
        {
        }

        internal userCtrlAdminOpeningTimes(bool canEdit)
        {
            InitializeComponent();
            _canEdit = canEdit;
            _dayControls =
            [
                ("maandag", dateTimeMon, dateTimeMonClosed, chkMonClosed),
                ("dinsdag", dateTimeTue, dateTimeTueClosed, chkTueClosed),
                ("woensdag", dateTimeWed, dateTimeWedClosed, chkWedClosed),
                ("donderdag", dateTimeThu, dateTimeThuClosed, chkThuClosed),
                ("vrijdag", dateTimeFri, dateTimeFriClosed, chkFriClosed),
                ("zaterdag", dateTimeSat, dateTimeSatClosed, chkSatClosed),
                ("zondag", dateTimeSun, dateTimeSunClosed, chkSunClosed)
            ];

            foreach (var day in _dayControls)
            {
                foreach (DateTimePicker timePicker in new[] { day.Open, day.Close })
                {
                    timePicker.Format = DateTimePickerFormat.Custom;
                    timePicker.CustomFormat = "HH:mm";
                    timePicker.ShowUpDown = true;
                    timePicker.Dock = DockStyle.None;
                    timePicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    timePicker.Margin = new Padding(10, 0, 10, 0);
                }

                day.Open.Value = DateTime.Today.AddHours(9);
                day.Close.Value = DateTime.Today.AddHours(17);
                day.Closed.Enabled = canEdit;
            }

            lblTitle.Text = canEdit
                ? "Openingstijden beheren"
                : "Openingstijden";
            btnSaveChanges.Visible = canEdit;
            btnSaveChanges.Enabled = false;
            LoadOpeningTimes();
        }

        private static void ApplyClosedDisplay(
            DateTimePicker openPicker,
            DateTimePicker closePicker,
            bool isClosed,
            bool canEdit)
        {
            openPicker.Enabled = canEdit && !isClosed;
            closePicker.Enabled = canEdit && !isClosed;
            string format = isClosed ? "'Gesloten'" : "HH:mm";
            openPicker.CustomFormat = format;
            closePicker.CustomFormat = format;
        }

        private void LoadOpeningTimes()
        {
            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                using MySqlCommand command = new(
                    "SELECT day, open, close FROM opening_times",
                    connection);
                using MySqlDataReader reader = command.ExecuteReader();
                HashSet<string> loadedDays = new(StringComparer.OrdinalIgnoreCase);

                while (reader.Read())
                {
                    string dayName = reader.GetString("day");
                    var dayControls = _dayControls.FirstOrDefault(
                        item => string.Equals(
                            item.Day,
                            dayName,
                            StringComparison.OrdinalIgnoreCase));

                    if (dayControls.Open == null)
                    {
                        continue;
                    }

                    if (!loadedDays.Add(dayName))
                    {
                        throw new InvalidOperationException(
                            $"Er bestaan meerdere openingstijdenrecords voor {dayName}.");
                    }

                    TimeOnly? open = reader.IsDBNull(reader.GetOrdinal("open"))
                        ? null
                        : TimeOnly.FromTimeSpan(reader.GetTimeSpan("open"));
                    TimeOnly? close = reader.IsDBNull(reader.GetOrdinal("close"))
                        ? null
                        : TimeOnly.FromTimeSpan(reader.GetTimeSpan("close"));
                    bool isClosed = !open.HasValue || !close.HasValue;

                    dayControls.Closed.Checked = isClosed;

                    if (!isClosed)
                    {
                        dayControls.Open.Value = DateTime.Today.Add(open!.Value.ToTimeSpan());
                        dayControls.Close.Value = DateTime.Today.Add(close!.Value.ToTimeSpan());
                    }

                    ApplyClosedDisplay(dayControls.Open, dayControls.Close, isClosed, _canEdit);
                }

                string[] missingDays = _dayControls
                    .Select(item => item.Day)
                    .Where(day => !loadedDays.Contains(day))
                    .ToArray();

                if (missingDays.Length > 0)
                {
                    throw new InvalidOperationException(
                        $"Openingstijden ontbreken voor: {string.Join(", ", missingDays)}.");
                }

                btnSaveChanges.Enabled = _canEdit;
                lblStatus.Text = _canEdit
                    ? "Stel per dag de tijden in en sla de wijzigingen op."
                    : "Dit is het overzicht van de openingstijden (alleen lezen).";
            }
            catch (Exception exception)
            {
                btnSaveChanges.Enabled = false;
                lblStatus.Text = "Openingstijden konden niet worden geladen.";
                MessageBox.Show(
                    $"De openingstijden konden niet worden geladen.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ChangeEnabledForOpened(object sender, EventArgs e)
        {
            if (sender is not CheckBox closedCheckBox)
            {
                return;
            }

            foreach (var day in _dayControls)
            {
                if (day.Closed != closedCheckBox)
                {
                    continue;
                }

                ApplyClosedDisplay(day.Open, day.Close, closedCheckBox.Checked, _canEdit);
                break;
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            Dictionary<string, (TimeOnly? Open, TimeOnly? Close)> openingTimes = new();

            foreach (var day in _dayControls)
            {
                if (day.Closed.Checked)
                {
                    openingTimes.Add(day.Day, (null, null));
                    continue;
                }

                TimeOnly open = TimeOnly.FromDateTime(day.Open.Value);
                TimeOnly close = TimeOnly.FromDateTime(day.Close.Value);

                if (close <= open)
                {
                    lblStatus.Text = $"Controleer de tijden voor {day.Day}: sluiting moet na opening zijn.";
                    MessageBox.Show(
                        $"De sluitingstijd op {day.Day} moet later zijn dan de openingstijd.",
                        "Ongeldige tijden",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    day.Open.Focus();
                    return;
                }

                openingTimes.Add(day.Day, (open, close));
            }

            DialogResult confirmation = MessageBox.Show(
                "Weet je zeker dat je de gewijzigde openingstijden wilt opslaan?",
                "Openingstijden opslaan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            SaveOpeningTimes(openingTimes);
        }

        private void SaveOpeningTimes(
            Dictionary<string, (TimeOnly? Open, TimeOnly? Close)> openingTimes)
        {
            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                foreach (string day in openingTimes.Keys)
                {
                    using MySqlCommand checkCommand = new(
                        "SELECT COUNT(*) FROM opening_times WHERE day = @Day",
                        connection);
                    checkCommand.Parameters.AddWithValue("@Day", day);

                    if (Convert.ToInt32(checkCommand.ExecuteScalar()) != 1)
                    {
                        throw new InvalidOperationException(
                            $"Er moet precies één openingstijdenrecord bestaan voor {day}.");
                    }
                }

                const string query = """
                    UPDATE opening_times
                    SET open = @Open, close = @Close
                    WHERE day = @Day;
                    """;

                using MySqlCommand command = new(query, connection);

                foreach (var (day, times) in openingTimes)
                {
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue(
                        "@Open",
                        times.Open.HasValue
                            ? times.Open.Value.ToTimeSpan()
                            : DBNull.Value);
                    command.Parameters.AddWithValue(
                        "@Close",
                        times.Close.HasValue
                            ? times.Close.Value.ToTimeSpan()
                            : DBNull.Value);
                    command.Parameters.AddWithValue("@Day", day);
                    command.ExecuteNonQuery();
                }

                LoadOpeningTimes();
                lblStatus.Text = "De openingstijden zijn opgeslagen.";
                MessageBox.Show(
                    "De openingstijden zijn opgeslagen.",
                    "Opgeslagen",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                lblStatus.Text = "Opslaan van de openingstijden is mislukt.";
                MessageBox.Show(
                    $"De openingstijden konden niet worden opgeslagen.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
