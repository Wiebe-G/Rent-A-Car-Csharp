using System.Data;
using MySql.Data.MySqlClient;

namespace RentACar
{
    public partial class frmEmployeeSchedule : UserControl
    {
        private readonly Passwords _passwords = new();
        private readonly User _user;

        internal frmEmployeeSchedule(User user)
        {
            InitializeComponent();
            _user = user;
        }

        internal void RefreshSchedule()
        {
            LoadSchedule();
        }

        private void frmEmployeeSchedule_Load(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void chkOnlyUpcoming_CheckedChanged(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            try
            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

                int employeeId = ResolveEmployeeId(connection);
                if (employeeId <= 0)
                {
                    lblStatus.Text = "Geen medewerkers-ID gevonden voor dit account.";
                    return;
                }

                string filterClause = chkOnlyUpcoming.Checked
                    ? "AND p.date >= @today"
                    : string.Empty;

                string query = $"""
                    SELECT
                        p.date AS werkdatum,
                        p.starttime AS begintijd,
                        p.endtime AS eindtijd
                    FROM planning p
                    WHERE p.employee_id = @employeeId
                      {filterClause}
                    ORDER BY p.date ASC, p.starttime ASC;
                    """;

                using MySqlCommand command = new(query, connection);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@today", DateTime.Today);

                using MySqlDataAdapter adapter = new(command);
                DataTable shifts = new();
                adapter.Fill(shifts);

                dgvSchedule.DataSource = shifts;

                if (dgvSchedule.Columns["werkdatum"] != null)
                {
                    dgvSchedule.Columns["werkdatum"].HeaderText = "Datum";
                    dgvSchedule.Columns["werkdatum"].DefaultCellStyle.Format = "dddd dd-MM-yyyy";
                }
                if (dgvSchedule.Columns["begintijd"] != null)
                {
                    dgvSchedule.Columns["begintijd"].HeaderText = "Begintijd";
                    dgvSchedule.Columns["begintijd"].DefaultCellStyle.Format = "HH:mm";
                }
                if (dgvSchedule.Columns["eindtijd"] != null)
                {
                    dgvSchedule.Columns["eindtijd"].HeaderText = "Eindtijd";
                    dgvSchedule.Columns["eindtijd"].DefaultCellStyle.Format = "HH:mm";
                }

                lblStatus.Text = shifts.Rows.Count == 0
                    ? "Er staan momenteel geen diensten in jouw rooster."
                    : $"{shifts.Rows.Count} ingeplande dienst(en) gevonden.";
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"Het rooster kon niet worden geladen.\n\n{exception.Message}",
                    "Databasefout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int ResolveEmployeeId(MySqlConnection connection)
        {
            if (_user.id > 0)
            {
                return _user.id;
            }

            using MySqlCommand cmd = new(
                "SELECT user_id FROM `user` WHERE email = @email LIMIT 1;",
                connection);
            cmd.Parameters.AddWithValue("@email", _user.email);
            object? result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                _user.id = Convert.ToInt32(result);
            }
            return _user.id;
        }
    }
}

