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
    public partial class frmEditCar : Form
    {
        readonly Car _car;
        readonly User _user;
        readonly Passwords passwords = new();

        internal frmEditCar(Car car, User user)
        {
            InitializeComponent();
            _user = user;
            _car = car;
            if (!EnsureCarAndUserExistAndAreAllowed()) return;

            txtMerkEdit.Text = car.merk ?? "Onbekend";
            txtModelEdit.Text = car.model ?? "Onbekend";
            txtKentekenEdit.Text = car.kenteken ?? "Onbekend";
            txtTypeEdit.Text = car.type ?? "Onbekend";

            numDagprijsEdit.Maximum = 100000;
            numDagprijsEdit.Value = Math.Clamp(
                (decimal)car.dagprijs,
                numDagprijsEdit.Minimum,
                numDagprijsEdit.Maximum);

            string status = car.status?.ToLowerInvariant() ?? "beschikbaar";

            cmbStatusEdit.SelectedItem = status;

            if (cmbStatusEdit.SelectedIndex == -1)
            {
                cmbStatusEdit.SelectedIndex = 0;
            }
        }

        private bool EnsureCarAndUserExistAndAreAllowed()
        {
            if (_user == null)
            {
                MessageBox.Show("Geen gebruiker gevonden.");
                this.Close();
                return false;
            }

            if (_user.role == "customer")
            {
                MessageBox.Show("Klanten mogen hier niet zijn.");
                this.Close();
                return false;
            }

            if (_car == null)
            {
                MessageBox.Show("Geen auto gevonden");
                return false;
            }

            return true;
        }

        private void btnCancelEdit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Weet je het zeker? Niet opgeslagen data gaat verloren",
                "Afsluiten",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            string Merk = txtMerkEdit.Text.Trim();
            string Model = txtModelEdit.Text.Trim();
            string Kenteken = txtKentekenEdit.Text.Trim();
            string Type = txtTypeEdit.Text.Trim();
            decimal Dagprijs = numDagprijsEdit.Value;
            string Status = cmbStatusEdit.SelectedItem?.ToString()
                ?? string.Empty;
            if (!ValidateInput(Merk, Model, Kenteken, Type, Dagprijs, Status)) return;

            DialogResult confirmation = MessageBox.Show(
                "Weet je zeker dat je deze auto wilt aanpassen?",
                "Wijziging bevestigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            if (!EditCar(Merk, Model, Kenteken, Type, Dagprijs, Status))
            {
                return;
            }

            MessageBox.Show(
                "Auto succesvol bewerkt.",
                "Auto bewerken",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.Close();
        }

        private static bool ValidateInput(string Merk, string Model, string Kenteken, string Type, decimal Dagprijs, string Status)
        {
            if (string.IsNullOrWhiteSpace(Merk)
                            || string.IsNullOrWhiteSpace(Model)
                            || string.IsNullOrWhiteSpace(Kenteken)
                            || string.IsNullOrWhiteSpace(Type)
                            || string.IsNullOrWhiteSpace(Status)
                            )
            {
                MessageBox.Show("Niet alle gegevens zijn ingevuld.");
                return false;
            }

            if (Dagprijs <= 0)
            {
                MessageBox.Show("Auto moet wel een prijs hebben.");
                return false;
            }

            if (Merk.Length > 255
                || Model.Length > 255
                || Kenteken.Length > 255
                || Type.Length > 255
                || Status.Length > 255)
            {
                MessageBox.Show("Input mag maximaal 255 karakters zijn.");
                return false;
            }

            return true;
        }

        private bool EditCar(string Merk, string Model, string Kenteken, string Type, decimal Dagprijs, string Status)
        {
            if (Merk == _car.merk
                && Model == _car.model
                && Kenteken == _car.kenteken
                && Type == _car.type
                && Dagprijs == _car.dagprijs
                && Status == _car.status
                )
            {
                MessageBox.Show("Niks aangepast");
                return false;
            }

            using MySqlConnection conn = new(passwords.ConnStr);
            try
            {
                conn.Open();

                using (var duplicateCmd = conn.CreateCommand())
                {
                    duplicateCmd.CommandText = "SELECT COUNT(*) FROM car WHERE LOWER(kenteken) = LOWER(@kenteken) AND id != @id";
                    duplicateCmd.Parameters.AddWithValue("@kenteken", Kenteken);
                    duplicateCmd.Parameters.AddWithValue("@id", _car.id);

                    if (Convert.ToInt32(duplicateCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show(
                            "Er bestaat al een andere auto met dit kenteken.",
                            "Kenteken bestaat al",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return false;
                    }
                }

                using var cmd = conn.CreateCommand();

                cmd.CommandText = "UPDATE car SET merk=@merk, model=@model, kenteken=@kenteken, type=@type, dagprijs=@dagprijs, status=@status " +
                    "WHERE id=@id";
                cmd.Parameters.AddWithValue("@merk", Merk);
                cmd.Parameters.AddWithValue("@model", Model);
                cmd.Parameters.AddWithValue("@kenteken", Kenteken);
                cmd.Parameters.AddWithValue("@type", Type);
                cmd.Parameters.AddWithValue("@dagprijs", Dagprijs);
                cmd.Parameters.AddWithValue("@status", Status);
                cmd.Parameters.AddWithValue("@id", _car.id);

                int RowsAffected = cmd.ExecuteNonQuery();

                if (RowsAffected <= 0)
                {
                    MessageBox.Show("Auto kon niet worden bijgewerkt. Probeer het later opnieuw.");
                    return false;
                }

                return true;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show(
                    "Er bestaat al een andere auto met dit kenteken.",
                    "Kenteken bestaat al",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden. {ex.Message}");
                return false;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using MySqlConnection conn = new(passwords.ConnStr);

            try
            {
                conn.Open();

                using (var checkCmd = conn.CreateCommand())
                {
                    checkCmd.CommandText = """
                        SELECT COUNT(*)
                        FROM reservering r
                        INNER JOIN reservering_car rc
                            ON rc.reservering_id = r.id
                        WHERE rc.car_id = @id
                          AND r.enddate >= NOW()
                          AND r.status <> 'geannuleerd';
                        """;
                    checkCmd.Parameters.AddWithValue("@id", _car.id);

                    int futureReservations = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (futureReservations > 0)
                    {
                        MessageBox.Show(
                            $"Deze auto kan niet worden verwijderd omdat er nog {futureReservations} toekomstige of lopende reservering(en) aan gekoppeld zijn.\n\n"
                            + "Zet de auto eventueel op 'buiten gebruik' in plaats van verwijderen.",
                            "Auto kan niet worden verwijderd",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }

                DialogResult result = MessageBox.Show(
                    $"Weet je zeker dat je {_car.merk} {_car.model} ({_car.kenteken}) wilt verwijderen?",
                    "Bevestig verwijderen",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (result != DialogResult.Yes)
                {
                    return;
                }

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE car SET deleted_at=@time WHERE id=@id";
                cmd.Parameters.AddWithValue("@time", DateTime.Now);
                cmd.Parameters.AddWithValue("@id", _car.id);

                int RowsAffected = cmd.ExecuteNonQuery();

                if (RowsAffected <= 0)
                {
                    MessageBox.Show("Kon niet verwijderen. Probeer het later opnieuw.");
                    return;
                }

                MessageBox.Show(
                    "Auto succesvol verwijderd.",
                    "Verwijderd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden. {ex.Message}");
            }
        }
    }
}
