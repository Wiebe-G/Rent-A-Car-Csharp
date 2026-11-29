using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RentACar
{
    public partial class frmEmployee : Form
    {
        private readonly User _user;
        private readonly Passwords _passwords = new();
        private frmEmployeeCustomers? _customersControl;
        private frmEmployeeDayOverview? _dayOverviewControl;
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

            btnOpenAdminPanel.Visible = user.role == "owner";
            btnOpenAdminPanel.Enabled = user.role == "owner";

            Load += (_, _) => LoadCars();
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
                    WHERE (
                            @search = ''
                            OR merk LIKE @searchLike
                            OR model LIKE @searchLike
                            OR kenteken LIKE @searchLike
                          )
                      AND (
                            @status = ''
                            OR status = @status
                          )
                    ORDER BY merk, model;
                    """;

                using MySqlCommand command = new(query, connection);

                string search = txtSearch.Text.Trim();
                string status = cmbStatusFilter.Text == "Alle statussen"
                    ? string.Empty
                    : cmbStatusFilter.Text;

                command.Parameters.AddWithValue("@search", search);
                command.Parameters.AddWithValue("@searchLike", $"%{search}%");
                command.Parameters.AddWithValue("@status", status);

                using MySqlDataAdapter adapter = new(command);
                DataTable cars = new();

                adapter.Fill(cars);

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

                // Add this block to translate the status column
                foreach (DataRow row in cars.Rows)
                {
                    row["status"] = row["status"] switch
                    {
                        "available" => "Beschikbaar",
                        "rented" => "Verhuurd",
                        "maintenance" => "In onderhoud",
                        "out_of_service" => "Buiten gebruik",
                        _ => row["status"]
                    };
                }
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
                Size = new Size(1200, 600),
                MinimumSize = new Size(1000, 500)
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

            DialogResult result = MessageBox.Show(
                $"Wil je {carName} buiten gebruik zetten?",
                "Bevestiging",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try

            {
                using MySqlConnection connection = new(_passwords.ConnStr);
                connection.Open();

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

        private void btnFleet_Click(object sender, EventArgs e)
        {
            if (_customersControl != null)
            {
                _customersControl.Visible = false;
            }

            if (_dayOverviewControl != null)
            {
                _dayOverviewControl.Visible = false;
            }

            if (_openingTimesControl != null)
            {
                _openingTimesControl.Visible = false;
            }

            pnlTabTopBarEmployee.Visible = true;
            dgvCars.Visible = true;
            dgvCars.BringToFront();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            pnlTabTopBarEmployee.Visible = false;
            dgvCars.Visible = false;

            if (_dayOverviewControl != null)
            {
                _dayOverviewControl.Visible = false;
            }

            if (_openingTimesControl != null)
            {
                _openingTimesControl.Visible = false;
            }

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
            pnlTabTopBarEmployee.Visible = false;
            dgvCars.Visible = false;

            if (_customersControl != null)
            {
                _customersControl.Visible = false;
            }

            if (_openingTimesControl != null)
            {
                _openingTimesControl.Visible = false;
            }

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

            _dayOverviewControl.Visible = true;
            _dayOverviewControl.BringToFront();
        }

        private void btnOpeningHours_Click(object sender, EventArgs e)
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
