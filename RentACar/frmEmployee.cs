using MySql.Data.MySqlClient;
using System.Data;

namespace RentACar
{
    public partial class frmEmployee : Form
    {
        private readonly User _user;
        private readonly Passwords _passwords = new();
        private frmEmployeeCustomers? _customersControl;
        private frmEmployeeDayOverview? _dayOverviewControl;
        private frmEmployeeCreateReservation? _reservationsControl;
        private frmEmployeeSchedule? _scheduleControl;
        private userCtrlAdminOpeningTimes? _openingTimesControl;

        internal frmEmployee(User user)
        {
            InitializeComponent();
            _user = user;
            if (_user.role != "employee" && _user.role != "owner")
            {
                MessageBox.Show(
                    "Je hebt geen toegang tot het medewerkersgedeelte.",
                    "Geen toegang",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Load += (_, _) => Close();
                return;
            }

            lblEmployeeHeader.Text = string.IsNullOrWhiteSpace($"{_user.fname} {_user.lname}")
                ? "Medewerkerspaneel"
                : $"{_user.fname} {_user.lname}";

            bool isOwner = _user.role == "owner";
            btnOpenAdminPanel.Visible = isOwner;
            btnOpenAdminPanel.Enabled = isOwner;
            pnlEmployeeSidebar.RowStyles[7].Height = isOwner ? 50F : 0F;

            cmbStatusFilter.SelectedIndex = 0;
            SetActiveNavButton(btnFleet);

            Load += (_, _) => LoadCars();
        }

        private void SetActiveNavButton(Button activeButton)
        {
            Button[] navButtons =
            [
                btnFleet,
                btnCustomers,
                btnDayOverview,
                btnReservations,
                btnSchedule,
                btnOpeningHours,
                btnOpenAdminPanel
            ];

            foreach (Button button in navButtons)
            {
                bool isActive = button == activeButton;
                button.BackColor = isActive
                    ? Color.FromArgb(0, 120, 212)
                    : Color.FromArgb(45, 45, 48);
                button.FlatAppearance.MouseOverBackColor = isActive
                    ? Color.FromArgb(43, 138, 222)
                    : Color.FromArgb(63, 63, 70);
                button.ForeColor = Color.White;
                button.Font = new Font(
                    "Segoe UI",
                    10F,
                    isActive ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void HideAllViews()
        {
            pnlTabTopBarEmployee.Visible = false;
            dgvCars.Visible = false;

            if (_customersControl != null)
            {
                _customersControl.Visible = false;
            }

            if (_dayOverviewControl != null)
            {
                _dayOverviewControl.Visible = false;
            }

            if (_reservationsControl != null)
            {
                _reservationsControl.Visible = false;
            }

            if (_scheduleControl != null)
            {
                _scheduleControl.Visible = false;
            }

            if (_openingTimesControl != null)
            {
                _openingTimesControl.Visible = false;
            }
        }

        private void LoadCars()
        {
            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                string query = """
                    SELECT
                        id AS car_id,
                        merk,
                        model,
                        kenteken,
                        type,
                        dagprijs,
                        status
                    FROM car
                    WHERE deleted_at IS NULL
                      AND (
                            @search = ''
                            OR merk LIKE @searchLike
                            OR model LIKE @searchLike
                            OR kenteken LIKE @searchLike
                          )
                      AND (
                            @status = ''
                            OR LOWER(status) = LOWER(@status)
                          )
                    ORDER BY merk, model;
                    """;

                using MySqlCommand command = new(query, connection);

                string search = txtSearch.Text.Trim();
                string status = cmbStatusFilter.SelectedIndex <= 0
                    ? string.Empty
                    : cmbStatusFilter.Text;

                command.Parameters.AddWithValue("@search", search);
                command.Parameters.AddWithValue("@searchLike", $"%{search}%");
                command.Parameters.AddWithValue("@status", status);

                using MySqlDataAdapter adapter = new(command);
                DataTable cars = new();

                adapter.Fill(cars);

                foreach (DataRow row in cars.Rows)
                {
                    row["status"] = Convert.ToString(row["status"])?.ToLowerInvariant() switch
                    {
                        "available" => "beschikbaar",
                        "rented" => "verhuurd",
                        "maintenance" => "onderhoud",
                        "out_of_service" => "buiten gebruik",
                        _ => row["status"]
                    };
                }

                dgvCars.DataSource = cars;

                if (dgvCars.Columns["car_id"] != null)
                {
                    dgvCars.Columns["car_id"].Visible = false;
                }

                dgvCars.Columns["merk"].HeaderText = "Merk";
                dgvCars.Columns["model"].HeaderText = "Model";
                dgvCars.Columns["kenteken"].HeaderText = "Kenteken";
                dgvCars.Columns["type"].HeaderText = "Type";
                dgvCars.Columns["dagprijs"].HeaderText = "Dagprijs";
                dgvCars.Columns["status"].HeaderText = "Status";

                dgvCars.Columns["dagprijs"].DefaultCellStyle.Format = "€ 0.00";
                dgvCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"De auto's konden niet worden geladen.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int GetFutureReservationCount(MySqlConnection connection, int carId)
        {
            const string query = """
                SELECT COUNT(*)
                FROM reservering r
                INNER JOIN reservering_car rc
                    ON rc.reservering_id = r.id
                WHERE rc.car_id = @carId
                  AND r.enddate >= NOW()
                  AND r.status <> 'geannuleerd';
                """;

            using MySqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("@carId", carId);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void btnAddCar_Click(object sender, EventArgs e)
        {
            using Form addCarForm = new()
            {
                Text = "Auto toevoegen",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(1100, 620),
                MinimumSize = new Size(920, 520)
            };

            userCtrlAdminCars carsControl = new(_user)
            {
                Dock = DockStyle.Fill
            };

            addCarForm.Controls.Add(carsControl);
            carsControl.OpenAddCarTab();

            addCarForm.ShowDialog(this);

            LoadCars();
        }

        private void btnEditCar_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecteer eerst een auto.",
                    "Geen auto geselecteerd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DataGridViewRow selectedRow = dgvCars.SelectedRows[0];

            Car selectedCar = new()
            {
                id = Convert.ToInt32(
                    selectedRow.Cells["car_id"].Value).ToString(),
                merk = Convert.ToString(
                    selectedRow.Cells["merk"].Value) ?? string.Empty,
                model = Convert.ToString(
                    selectedRow.Cells["model"].Value) ?? string.Empty,
                kenteken = Convert.ToString(
                    selectedRow.Cells["kenteken"].Value) ?? string.Empty,
                type = Convert.ToString(
                    selectedRow.Cells["type"].Value) ?? string.Empty,
                dagprijs = Convert.ToInt32(
                    selectedRow.Cells["dagprijs"].Value),
                status = Convert.ToString(
                    selectedRow.Cells["status"].Value) ?? string.Empty
            };

            using frmEditCar editForm = new(selectedCar, _user);
            editForm.ShowDialog(this);

            LoadCars();
        }

        private void btnSetCarOutOfService_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecteer eerst een auto.",
                    "Geen auto geselecteerd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DataGridViewRow selectedRow = dgvCars.SelectedRows[0];
            int carId = Convert.ToInt32(selectedRow.Cells["car_id"].Value);
            string carName =
                $"{selectedRow.Cells["merk"].Value} {selectedRow.Cells["model"].Value}";
            string currentStatus =
                Convert.ToString(selectedRow.Cells["status"].Value)?.ToLowerInvariant() ?? string.Empty;

            if (currentStatus == "buiten gebruik")
            {
                MessageBox.Show(
                    $"{carName} staat al buiten gebruik.",
                    "Status al ingesteld",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                int futureReservations = GetFutureReservationCount(connection, carId);
                string message = futureReservations > 0
                    ? $"Let op: voor {carName} staan nog {futureReservations} lopende of toekomstige reservering(en).\n\n"
                      + $"Weet je zeker dat je {carName} buiten gebruik wilt zetten?"
                    : $"Wil je {carName} buiten gebruik zetten?";

                DialogResult result = MessageBox.Show(
                    message,
                    "Bevestiging",
                    MessageBoxButtons.YesNo,
                    futureReservations > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                const string query = """
                    UPDATE car
                    SET status = @status
                    WHERE id = @carId;
                    """;

                using MySqlCommand command = new(query, connection);
                command.Parameters.AddWithValue("@status", "buiten gebruik");
                command.Parameters.AddWithValue("@carId", carId);

                command.ExecuteNonQuery();

                LoadCars();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"De status van de auto kon niet worden aangepast.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCar_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecteer eerst een auto.",
                    "Geen auto geselecteerd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow selectedRow = dgvCars.SelectedRows[0];
            int carId = Convert.ToInt32(selectedRow.Cells["car_id"].Value);
            string carName =
                $"{selectedRow.Cells["merk"].Value} {selectedRow.Cells["model"].Value} ({selectedRow.Cells["kenteken"].Value})";

            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                int futureReservations = GetFutureReservationCount(connection, carId);
                if (futureReservations > 0)
                {
                    MessageBox.Show(
                        $"{carName} kan niet worden verwijderd omdat er nog {futureReservations} toekomstige of lopende reservering(en) op deze auto staan.\n\n"
                        + "Zet de auto eventueel op 'buiten gebruik' in plaats van verwijderen.",
                        "Auto kan niet worden verwijderd",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    $"Weet je zeker dat je {carName} wilt verwijderen?",
                    "Auto verwijderen bevestigen",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                const string deleteQuery = """
                    UPDATE car
                    SET deleted_at = @deletedAt
                    WHERE id = @carId;
                    """;

                using MySqlCommand command = new(deleteQuery, connection);
                command.Parameters.AddWithValue("@deletedAt", DateTime.Now);
                command.Parameters.AddWithValue("@carId", carId);
                command.ExecuteNonQuery();

                MessageBox.Show(
                    $"{carName} is verwijderd.",
                    "Auto verwijderd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCars();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"De auto kon niet worden verwijderd.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOpenAdminPanel_Click(object sender, EventArgs e)
        {
            frmAdmin admin = new(_user);
            admin.Show();
            Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmMain? mainForm = Application.OpenForms
                .OfType<frmMain>()
                .FirstOrDefault();

            if (mainForm != null)
            {
                mainForm.Show();
                mainForm.BringToFront();
            }

            Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Weet je zeker dat je wilt uitloggen?",
                "Uitloggen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            CurrentUser.LoggedInUser = new User();

            frmLogin? loginForm = Application.OpenForms
                .OfType<frmLogin>()
                .FirstOrDefault();

            if (loginForm != null)
            {
                loginForm.Show();
                loginForm.BringToFront();
            }
            else
            {
                new frmLogin().Show();
            }

            foreach (Form openForm in Application.OpenForms.Cast<Form>().ToList())
            {
                if (openForm is not frmLogin)
                {
                    openForm.Close();
                }
            }
        }

        private void btnFleet_Click(object sender, EventArgs e)
        {
            HideAllViews();
            SetActiveNavButton(btnFleet);

            pnlTabTopBarEmployee.Visible = true;
            dgvCars.Visible = true;
            dgvCars.BringToFront();
            LoadCars();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            HideAllViews();
            SetActiveNavButton(btnCustomers);

            if (_customersControl == null)
            {
                _customersControl = new frmEmployeeCustomers
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0)
                };

                pnlEmployeeContent.Controls.Add(_customersControl, 0, 0);
                pnlEmployeeContent.SetRowSpan(_customersControl, 2);
            }

            _customersControl.Visible = true;
            _customersControl.BringToFront();
        }

        private void btnDayOverview_Click(object sender, EventArgs e)
        {
            HideAllViews();
            SetActiveNavButton(btnDayOverview);

            if (_dayOverviewControl == null)
            {
                _dayOverviewControl = new frmEmployeeDayOverview
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0)
                };

                pnlEmployeeContent.Controls.Add(_dayOverviewControl, 0, 0);
                pnlEmployeeContent.SetRowSpan(_dayOverviewControl, 2);
            }
            else
            {
                _dayOverviewControl.RefreshOverview();
            }

            _dayOverviewControl.Visible = true;
            _dayOverviewControl.BringToFront();
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            HideAllViews();
            SetActiveNavButton(btnReservations);

            if (_reservationsControl == null)
            {
                _reservationsControl = new frmEmployeeCreateReservation(_user)
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0)
                };

                pnlEmployeeContent.Controls.Add(_reservationsControl, 0, 0);
                pnlEmployeeContent.SetRowSpan(_reservationsControl, 2);
            }
            else
            {
                _reservationsControl.RefreshData();
            }

            _reservationsControl.Visible = true;
            _reservationsControl.BringToFront();
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            HideAllViews();
            SetActiveNavButton(btnSchedule);

            if (_scheduleControl == null)
            {
                _scheduleControl = new frmEmployeeSchedule(_user)
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0)
                };

                pnlEmployeeContent.Controls.Add(_scheduleControl, 0, 0);
                pnlEmployeeContent.SetRowSpan(_scheduleControl, 2);
            }
            else
            {
                _scheduleControl.RefreshSchedule();
            }

            _scheduleControl.Visible = true;
            _scheduleControl.BringToFront();
        }

        private void btnOpeningHours_Click(object sender, EventArgs e)
        {
            HideAllViews();
            SetActiveNavButton(btnOpeningHours);

            if (_openingTimesControl == null)
            {
                _openingTimesControl = new userCtrlAdminOpeningTimes(canEdit: false)
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0)
                };

                pnlEmployeeContent.Controls.Add(_openingTimesControl, 0, 0);
                pnlEmployeeContent.SetRowSpan(_openingTimesControl, 2);
            }

            _openingTimesControl.Visible = true;
            _openingTimesControl.BringToFront();
        }
    }
}
