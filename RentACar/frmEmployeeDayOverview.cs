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

        private void LoadOverview()
        {
            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                const string query = """
                    SELECT
                        CONCAT_WS(' ', u.fname, u.lname) AS customer_name,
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
                        END AS return_time
                    FROM reservering r
                    INNER JOIN `user` u
                        ON u.user_id = r.customer_id
                    INNER JOIN reservering_car rc
                        ON rc.reservering_id = r.id
                    INNER JOIN car c
                        ON c.id = rc.car_id
                    WHERE (r.startdate >= @selectedDate AND r.startdate < @nextDate)
                       OR (r.enddate >= @selectedDate AND r.enddate < @nextDate)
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

                dgvDayOverview.Columns["customer_name"].HeaderText =
                    "Klant";
                dgvDayOverview.Columns["car_name"].HeaderText =
                    "Auto";
                dgvDayOverview.Columns["pickup_time"].HeaderText =
                    "Ophaalmoment";
                dgvDayOverview.Columns["return_time"].HeaderText =
                    "Terugbrengmoment";

                dgvDayOverview.Columns["pickup_time"]
                    .DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";
                dgvDayOverview.Columns["return_time"]
                    .DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";

                dgvDayOverview.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
                dgvDayOverview.Columns["customer_name"].FillWeight = 100;
                dgvDayOverview.Columns["car_name"].FillWeight = 120;
                dgvDayOverview.Columns["pickup_time"].FillWeight = 100;
                dgvDayOverview.Columns["return_time"].FillWeight = 100;

                lblOverviewStatus.Text = reservations.Rows.Count == 0
                    ? "Geen ophaal- of terugbrengmomenten op deze dag."
                    : $"{reservations.Rows.Count} reservering(en) gevonden.";
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"Het dagoverzicht kon niet worden geladen.\n\n"
                    + $"{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}