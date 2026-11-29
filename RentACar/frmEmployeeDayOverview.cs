using System.Data;
using MySql.Data.MySqlClient;

namespace RentACar
{
    public partial class frmEmployeeDayOverview : UserControl
    {
        private readonly Passwords _passwords = new();

        internal frmEmployeeDayOverview()
        {
            InitializeComponent();
            cmbActionFilter.SelectedIndex = 0;
        }

        internal void RefreshOverview()
        {
            LoadOverview();
        }

        private void frmEmployeeDayOverview_Load(object sender, EventArgs e)
        {
            LoadOverview();
        }

        private void btnRefreshOverview_Click(object sender, EventArgs e)
        {
            LoadOverview();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            if (dtpOverviewDate.Value.Date == DateTime.Today)
            {
                LoadOverview();
                return;
            }

            dtpOverviewDate.Value = DateTime.Today;
        }

        private void dtpOverviewDate_ValueChanged(object sender, EventArgs e)
        {
            LoadOverview();
        }

        private void cmbActionFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOverview();
        }

        private void btnMarkPickedUp_Click(object sender, EventArgs e)
        {
            UpdateReservationHandover(
                newReservationStatus: "opgehaald",
                newCarStatus: "verhuurd",
                actionLabel: "als opgehaald markeren");
        }

        private void btnMarkReturned_Click(object sender, EventArgs e)
        {
            UpdateReservationHandover(
                newReservationStatus: "teruggebracht",
                newCarStatus: "beschikbaar",
                actionLabel: "als teruggebracht markeren");
        }

        private void UpdateReservationHandover(
            string newReservationStatus,
            string newCarStatus,
            string actionLabel)
        {
            if (dgvDayOverview.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecteer eerst een reservering in het dagoverzicht.",
                    "Geen reservering geselecteerd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvDayOverview.SelectedRows[0];
            int reservationId = Convert.ToInt32(row.Cells["reservation_id"].Value);
            int carId = Convert.ToInt32(row.Cells["car_id"].Value);
            string customerName = Convert.ToString(row.Cells["customer_name"].Value) ?? "klant";
            string carName = Convert.ToString(row.Cells["car_name"].Value) ?? "auto";

            DialogResult confirmation = MessageBox.Show(
                $"Wil je de reservering van {customerName} ({carName}) {actionLabel}?\n\n"
                + $"De autostatus wordt daarbij op '{newCarStatus}' gezet.",
                "Bevestiging",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();
                using MySqlTransaction transaction = connection.BeginTransaction();

                using (MySqlCommand resCmd = new(
                    "UPDATE reservering SET status = @status WHERE id = @id;",
                    connection,
                    transaction))
                {
                    resCmd.Parameters.AddWithValue("@status", newReservationStatus);
                    resCmd.Parameters.AddWithValue("@id", reservationId);
                    resCmd.ExecuteNonQuery();
                }

                using (MySqlCommand carCmd = new(
                    "UPDATE car SET status = @status WHERE id = @carId;",
                    connection,
                    transaction))
                {
                    carCmd.Parameters.AddWithValue("@status", newCarStatus);
                    carCmd.Parameters.AddWithValue("@carId", carId);
                    carCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                LoadOverview();

                MessageBox.Show(
                    $"Reservering is bijgewerkt naar '{newReservationStatus}' en de auto staat nu op '{newCarStatus}'.",
                    "Status bijgewerkt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"De status kon niet worden bijgewerkt.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadOverview()
        {
            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                string dateFilter = cmbActionFilter.SelectedIndex switch
                {
                    1 => "(r.startdate >= @selectedDate AND r.startdate < @nextDate)",
                    2 => "(r.enddate >= @selectedDate AND r.enddate < @nextDate)",
                    _ => "((r.startdate >= @selectedDate AND r.startdate < @nextDate) OR (r.enddate >= @selectedDate AND r.enddate < @nextDate))"
                };

                string query = $"""
                    SELECT
                        r.id AS reservation_id,
                        c.id AS car_id,
                        CASE
                            WHEN (r.startdate >= @selectedDate AND r.startdate < @nextDate)
                             AND (r.enddate >= @selectedDate AND r.enddate < @nextDate)
                            THEN 'Ophalen & terugbrengen'
                            WHEN r.startdate >= @selectedDate AND r.startdate < @nextDate
                            THEN 'Ophalen'
                            ELSE 'Terugbrengen'
                        END AS action_type,
                        CONCAT_WS(' ', u.fname, u.lname) AS customer_name,
                        u.email AS customer_email,
                        CONCAT(c.merk, ' ', c.model, ' - ', c.kenteken) AS car_name,
                        CASE
                            WHEN r.startdate >= @selectedDate
                             AND r.startdate < @nextDate
                            THEN r.startdate
                            ELSE NULL
                        END AS pickup_time,
                        CASE
                            WHEN r.enddate >= @selectedDate
                             AND r.enddate < @nextDate
                            THEN r.enddate
                            ELSE NULL
                        END AS return_time,
                        r.status AS reservation_status,
                        c.status AS car_status
                    FROM reservering r
                    INNER JOIN `user` u
                        ON u.user_id = r.customer_id
                    INNER JOIN reservering_car rc
                        ON rc.reservering_id = r.id
                    INNER JOIN car c
                        ON c.id = rc.car_id
                    WHERE r.status <> 'geannuleerd'
                      AND {dateFilter}
                    ORDER BY
                        CASE
                            WHEN r.startdate >= @selectedDate
                             AND r.startdate < @nextDate
                            THEN r.startdate
                            ELSE r.enddate
                        END,
                        u.lname,
                        u.fname;
                    """;

                using MySqlCommand command = new(query, connection);
                DateTime selectedDate = dtpOverviewDate.Value.Date;
                command.Parameters.AddWithValue("@selectedDate", selectedDate);
                command.Parameters.AddWithValue("@nextDate", selectedDate.AddDays(1));
                using MySqlDataAdapter adapter = new(command);

                DataTable reservations = new();
                adapter.Fill(reservations);

                dgvDayOverview.DataSource = reservations;

                if (dgvDayOverview.Columns["reservation_id"] != null)
                    dgvDayOverview.Columns["reservation_id"].Visible = false;
                if (dgvDayOverview.Columns["car_id"] != null)
                    dgvDayOverview.Columns["car_id"].Visible = false;

                dgvDayOverview.Columns["action_type"].HeaderText = "Actie";
                dgvDayOverview.Columns["customer_name"].HeaderText = "Klant";
                dgvDayOverview.Columns["customer_email"].HeaderText = "E-mail";
                dgvDayOverview.Columns["car_name"].HeaderText = "Auto";
                dgvDayOverview.Columns["pickup_time"].HeaderText = "Ophaalmoment";
                dgvDayOverview.Columns["return_time"].HeaderText = "Terugbrengmoment";
                dgvDayOverview.Columns["reservation_status"].HeaderText = "Reservering";
                dgvDayOverview.Columns["car_status"].HeaderText = "Autostatus";

                dgvDayOverview.Columns["pickup_time"].DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";
                dgvDayOverview.Columns["return_time"].DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";

                dgvDayOverview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDayOverview.Columns["action_type"].FillWeight = 95;
                dgvDayOverview.Columns["customer_name"].FillWeight = 95;
                dgvDayOverview.Columns["customer_email"].FillWeight = 120;
                dgvDayOverview.Columns["car_name"].FillWeight = 125;
                dgvDayOverview.Columns["pickup_time"].FillWeight = 95;
                dgvDayOverview.Columns["return_time"].FillWeight = 95;
                dgvDayOverview.Columns["reservation_status"].FillWeight = 75;
                dgvDayOverview.Columns["car_status"].FillWeight = 75;

                lblOverviewStatus.Text = reservations.Rows.Count == 0
                    ? "Geen ophaal- of terugbrengmomenten op deze dag."
                    : $"{reservations.Rows.Count} reservering(en) gevonden voor {selectedDate:dd-MM-yyyy}.";
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"Het dagoverzicht kon niet worden geladen.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}