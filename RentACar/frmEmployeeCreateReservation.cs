using System.Data;
using MySql.Data.MySqlClient;

namespace RentACar
{
    public partial class frmEmployeeCreateReservation : UserControl
    {
        private readonly Passwords _passwords = new();
        private readonly User _employee;
        private bool _isInitializing = true;

        private sealed class CustomerItem
        {
            public int UserId { get; init; }
            public string DisplayName { get; init; } = string.Empty;
            public override string ToString() => DisplayName;
        }

        internal frmEmployeeCreateReservation(User employee)
        {
            InitializeComponent();
            _employee = employee;

            DateTime defaultStartDay = DateTime.Today.AddDays(1);
            dtpStartDate.Value = defaultStartDay;
            dtpStartTime.Value = DateTime.Today.AddHours(9);
            dtpEndDate.Value = defaultStartDay.AddDays(1);
            dtpEndTime.Value = DateTime.Today.AddHours(17);

            _isInitializing = false;
        }

        internal void RefreshData()
        {
            LoadActiveCustomers();
            LoadAvailableCars();
        }

        private void frmEmployeeCreateReservation_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void btnCheckAvailability_Click(object sender, EventArgs e)
        {
            LoadAvailableCars();
        }

        private void Period_ValueChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            LoadAvailableCars();
        }

        private void dgvAvailableCars_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSummary();
        }

        private DateTime GetStartDateTime() =>
            dtpStartDate.Value.Date.Add(dtpStartTime.Value.TimeOfDay);

        private DateTime GetEndDateTime() =>
            dtpEndDate.Value.Date.Add(dtpEndTime.Value.TimeOfDay);

        private void LoadActiveCustomers()
        {
            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                const string query = """
                    SELECT user_id, fname, lname, email
                    FROM `user`
                    WHERE role_id = 1
                      AND status = 1
                    ORDER BY lname, fname;
                    """;

                using MySqlCommand command = new(query, connection);
                using MySqlDataReader reader = command.ExecuteReader();

                int? previousSelectedId = (cmbCustomer.SelectedItem as CustomerItem)?.UserId;
                cmbCustomer.Items.Clear();

                while (reader.Read())
                {
                    cmbCustomer.Items.Add(new CustomerItem
                    {
                        UserId = reader.GetInt32("user_id"),
                        DisplayName = $"{reader.GetString("fname")} {reader.GetString("lname")} ({reader.GetString("email")})"
                    });
                }

                if (previousSelectedId.HasValue)
                {
                    for (int i = 0; i < cmbCustomer.Items.Count; i++)
                    {
                        if (cmbCustomer.Items[i] is CustomerItem item && item.UserId == previousSelectedId.Value)
                        {
                            cmbCustomer.SelectedIndex = i;
                            return;
                        }
                    }
                }

                if (cmbCustomer.Items.Count > 0)
                {
                    cmbCustomer.SelectedIndex = 0;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"De klanten konden niet worden geladen.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadAvailableCars()
        {
            DateTime start = GetStartDateTime();
            DateTime end = GetEndDateTime();

            if (end <= start)
            {
                dgvAvailableCars.DataSource = null;
                lblSummary.Text = "Kies een inlevermoment dat na het ophaalmoment ligt.";
                return;
            }

            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                const string query = """
                    SELECT
                        c.id AS car_id,
                        c.merk,
                        c.model,
                        c.kenteken,
                        c.type,
                        c.dagprijs,
                        c.status
                    FROM car c
                    WHERE c.deleted_at IS NULL
                      AND LOWER(c.status) NOT IN ('buiten gebruik', 'onderhoud')
                      AND NOT EXISTS (
                          SELECT 1
                          FROM reservering_car rc
                          INNER JOIN reservering r
                              ON r.id = rc.reservering_id
                          WHERE rc.car_id = c.id
                            AND r.status <> 'geannuleerd'
                            AND r.startdate < @endDate
                            AND r.enddate > @startDate
                      )
                    ORDER BY c.merk, c.model;
                    """;

                using MySqlCommand command = new(query, connection);
                command.Parameters.AddWithValue("@startDate", start);
                command.Parameters.AddWithValue("@endDate", end);

                using MySqlDataAdapter adapter = new(command);
                DataTable cars = new();
                adapter.Fill(cars);

                dgvAvailableCars.DataSource = cars;

                if (dgvAvailableCars.Columns["car_id"] != null)
                    dgvAvailableCars.Columns["car_id"].Visible = false;

                dgvAvailableCars.Columns["merk"].HeaderText = "Merk";
                dgvAvailableCars.Columns["model"].HeaderText = "Model";
                dgvAvailableCars.Columns["kenteken"].HeaderText = "Kenteken";
                dgvAvailableCars.Columns["type"].HeaderText = "Type";
                dgvAvailableCars.Columns["dagprijs"].HeaderText = "Dagprijs";
                dgvAvailableCars.Columns["status"].HeaderText = "Status";
                dgvAvailableCars.Columns["dagprijs"].DefaultCellStyle.Format = "€ 0.00";

                UpdateSummary();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"De beschikbare auto's konden niet worden geladen.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateSummary()
        {
            DateTime start = GetStartDateTime();
            DateTime end = GetEndDateTime();

            if (end <= start)
            {
                lblSummary.Text = "Kies een geldige huurperiode.";
                return;
            }

            if (dgvAvailableCars.SelectedRows.Count == 0)
            {
                lblSummary.Text = dgvAvailableCars.Rows.Count == 0
                    ? "Geen beschikbare auto's gevonden voor deze periode."
                    : "Selecteer een beschikbare auto om de totaalprijs te zien.";
                return;
            }

            DataGridViewRow row = dgvAvailableCars.SelectedRows[0];
            int dayPrice = Convert.ToInt32(row.Cells["dagprijs"].Value);
            int days = Math.Max(1, (int)Math.Ceiling((end - start).TotalDays));
            int total = days * dayPrice;

            lblSummary.Text =
                $"Geselecteerd: {row.Cells["merk"].Value} {row.Cells["model"].Value} ({row.Cells["kenteken"].Value}) — "
                + $"{days} dag(en) × € {dayPrice:0.00} = € {total:0.00}";
        }

        private static string GetDutchDayName(DayOfWeek dayOfWeek) => dayOfWeek switch
        {
            DayOfWeek.Monday => "maandag",
            DayOfWeek.Tuesday => "dinsdag",
            DayOfWeek.Wednesday => "woensdag",
            DayOfWeek.Thursday => "donderdag",
            DayOfWeek.Friday => "vrijdag",
            DayOfWeek.Saturday => "zaterdag",
            DayOfWeek.Sunday => "zondag",
            _ => "maandag"
        };

        private static bool IsWithinOpeningTimes(
            MySqlConnection connection,
            DateTime moment,
            string momentLabel,
            out string errorMessage)
        {
            string dayName = GetDutchDayName(moment.DayOfWeek);

            using MySqlCommand cmd = new(
                "SELECT open, close FROM opening_times WHERE LOWER(day) = @day LIMIT 1;",
                connection);
            cmd.Parameters.AddWithValue("@day", dayName);

            using MySqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                errorMessage = $"Geen openingstijden gevonden voor {dayName}.";
                return false;
            }

            if (reader.IsDBNull(reader.GetOrdinal("open"))
                || reader.IsDBNull(reader.GetOrdinal("close")))
            {
                errorMessage = $"Het bedrijf is gesloten op {dayName} ({momentLabel}).";
                return false;
            }

            TimeSpan open = reader.GetTimeSpan("open");
            TimeSpan close = reader.GetTimeSpan("close");
            TimeSpan time = moment.TimeOfDay;

            if (time < open || time > close)
            {
                errorMessage =
                    $"{momentLabel} valt buiten de openingstijden op {dayName} ({open:hh\\:mm} - {close:hh\\:mm}).";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        private int ResolveEmployeeId(MySqlConnection connection)
        {
            if (_employee.id > 0)
            {
                return _employee.id;
            }

            using MySqlCommand cmd = new(
                "SELECT user_id FROM `user` WHERE email = @email LIMIT 1;",
                connection);
            cmd.Parameters.AddWithValue("@email", _employee.email);
            object? result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                _employee.id = Convert.ToInt32(result);
            }
            return _employee.id;
        }

        private void btnCreateReservation_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedItem is not CustomerItem selectedCustomer)
            {
                MessageBox.Show(
                    "Selecteer eerst een actieve klant.",
                    "Geen klant geselecteerd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dgvAvailableCars.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecteer eerst een beschikbare auto.",
                    "Geen auto geselecteerd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DateTime start = GetStartDateTime();
            DateTime end = GetEndDateTime();

            if (start < DateTime.Now)
            {
                MessageBox.Show(
                    "Het ophaalmoment mag niet in het verleden liggen.",
                    "Ongeldige periode",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (end <= start)
            {
                MessageBox.Show(
                    "Het inlevermoment moet later zijn dan het ophaalmoment.",
                    "Ongeldige periode",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (start > DateTime.Now.AddYears(1) || end > DateTime.Now.AddYears(1))
            {
                MessageBox.Show(
                    "Reserveren is maximaal 1 jaar vooruit toegestaan.",
                    "Ongeldige periode",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow carRow = dgvAvailableCars.SelectedRows[0];
            int carId = Convert.ToInt32(carRow.Cells["car_id"].Value);
            string carName = $"{carRow.Cells["merk"].Value} {carRow.Cells["model"].Value} ({carRow.Cells["kenteken"].Value})";

            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                if (!IsWithinOpeningTimes(connection, start, "Het ophaalmoment", out string startError))
                {
                    MessageBox.Show(startError, "Buiten openingstijden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!IsWithinOpeningTimes(connection, end, "Het inlevermoment", out string endError))
                {
                    MessageBox.Show(endError, "Buiten openingstijden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    $"Weet je zeker dat je deze reservering wilt vastleggen?\n\n"
                    + $"Klant: {selectedCustomer.DisplayName}\n"
                    + $"Auto: {carName}\n"
                    + $"Ophalen: {start:dd-MM-yyyy HH:mm}\n"
                    + $"Terugbrengen: {end:dd-MM-yyyy HH:mm}",
                    "Reservering bevestigen",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                int employeeId = ResolveEmployeeId(connection);
                using MySqlTransaction transaction = connection.BeginTransaction();

                // Hercontroleer beschikbaarheid binnen transactie
                using (MySqlCommand overlapCmd = new(
                    """
                    SELECT COUNT(*)
                    FROM reservering_car rc
                    INNER JOIN reservering r ON r.id = rc.reservering_id
                    WHERE rc.car_id = @carId
                      AND r.status <> 'geannuleerd'
                      AND r.startdate < @endDate
                      AND r.enddate > @startDate;
                    """,
                    connection,
                    transaction))
                {
                    overlapCmd.Parameters.AddWithValue("@carId", carId);
                    overlapCmd.Parameters.AddWithValue("@startDate", start);
                    overlapCmd.Parameters.AddWithValue("@endDate", end);

                    if (Convert.ToInt32(overlapCmd.ExecuteScalar()) > 0)
                    {
                        transaction.Rollback();
                        MessageBox.Show(
                            "Deze auto is zojuist door iemand anders gereserveerd in deze periode.",
                            "Auto niet meer beschikbaar",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        LoadAvailableCars();
                        return;
                    }
                }

                long reservationId;
                using (MySqlCommand insertResCmd = new(
                    """
                    INSERT INTO reservering (employee_id, customer_id, startdate, enddate, status)
                    VALUES (@employeeId, @customerId, @startDate, @endDate, 'gepland');
                    """,
                    connection,
                    transaction))
                {
                    insertResCmd.Parameters.AddWithValue("@employeeId", employeeId > 0 ? employeeId : DBNull.Value);
                    insertResCmd.Parameters.AddWithValue("@customerId", selectedCustomer.UserId);
                    insertResCmd.Parameters.AddWithValue("@startDate", start);
                    insertResCmd.Parameters.AddWithValue("@endDate", end);
                    insertResCmd.ExecuteNonQuery();
                    reservationId = insertResCmd.LastInsertedId;
                }

                using (MySqlCommand insertCarCmd = new(
                    """
                    INSERT INTO reservering_car (reservering_id, car_id)
                    VALUES (@reservationId, @carId);
                    """,
                    connection,
                    transaction))
                {
                    insertCarCmd.Parameters.AddWithValue("@reservationId", reservationId);
                    insertCarCmd.Parameters.AddWithValue("@carId", carId);
                    insertCarCmd.ExecuteNonQuery();
                }

                transaction.Commit();

                MessageBox.Show(
                    "De reservering is succesvol vastgelegd en staat nu ook in het dagoverzicht.",
                    "Reservering aangemaakt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadAvailableCars();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"De reservering kon niet worden aangemaakt.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

