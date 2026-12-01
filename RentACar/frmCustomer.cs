using MySql.Data.MySqlClient;
using System.Data;
using System.Globalization;

namespace RentACar
{
    public partial class frmCustomer : Form
    {
        User _user;
        Passwords passwords = new();

        int UserId => _user.id;

        // ===== Thema =====
        static readonly Color MenuColor = Color.FromArgb(45, 45, 48);
        static readonly Color MenuHoverColor = Color.FromArgb(63, 63, 70);
        static readonly Color AccentColor = Color.FromArgb(0, 120, 212);
        static readonly Color DangerColor = Color.FromArgb(200, 40, 50);
        static readonly Color PageColor = Color.FromArgb(244, 245, 247);
        static readonly Color MutedText = Color.FromArgb(108, 117, 125);
        static readonly Font BoldFont = new("Segoe UI", 10F, FontStyle.Bold);
        static readonly TimeSpan PickupTime = new(10, 0, 0);

        List<Button> _menuButtons = new();

        internal frmCustomer(User user)
        {
            InitializeComponent();
            _user = user;

            StyleLayout();
            ShowWagenpark();
        }

        private void btnWagenpark_Click(object sender, EventArgs e) => ShowWagenpark();
        private void btnReserveringen_Click(object sender, EventArgs e) => ShowReserveringen();
        private void btnHuurgeschiedenis_Click(object sender, EventArgs e) => ShowHuurgeschiedenis();
        private void btnFacturen_Click(object sender, EventArgs e) => ShowFacturen();

        // ===== Opmaak =====
        private void StyleLayout()
        {
            pnlMenu.Width = 220;
            pnlMenu.BackColor = MenuColor;
            pnlContent.BackColor = PageColor;
            pnlContent.Padding = new Padding(32, 24, 32, 24);

            _menuButtons = new() { btnWagenpark, btnReserveringen, btnHuurgeschiedenis, btnFacturen };
            foreach (Button btn in _menuButtons)
            {
                btn.Height = 52;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = MenuColor;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10.5F);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(24, 0, 0, 0);
                btn.Cursor = Cursors.Hand;
                btn.UseVisualStyleBackColor = false;
                btn.FlatAppearance.MouseOverBackColor = MenuHoverColor;
            }

            pnlMenu.Controls.Add(new Label
            {
                Text = "RentACar",
                Dock = DockStyle.Top,
                Height = 80,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(24, 0, 0, 0)
            });
        }

        private void SetActive(Button active)
        {
            foreach (Button btn in _menuButtons)
            {
                bool isActive = btn == active;
                btn.BackColor = isActive ? AccentColor : MenuColor;
                btn.FlatAppearance.MouseOverBackColor = isActive ? AccentColor : MenuHoverColor;
            }
        }

        private void ShowPage(Button menuButton, string title, string subtitle, Control body, Control? toolbar = null)
        {
            SetActive(menuButton);

            pnlContent.SuspendLayout();
            pnlContent.Controls.Clear();

            pnlContent.Controls.Add(body);
            if (toolbar != null) pnlContent.Controls.Add(toolbar);
            pnlContent.Controls.Add(new Label
            {
                Text = subtitle,
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = MutedText,
                Font = new Font("Segoe UI", 10F)
            });
            pnlContent.Controls.Add(new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 48,
                ForeColor = Color.FromArgb(33, 37, 41),
                Font = new Font("Segoe UI", 22F, FontStyle.Bold)
            });

            pnlContent.ResumeLayout();
        }

        // ===== Wagenpark en huren =====
        private void ShowWagenpark()
        {
            DataTable cars = new();
            DateTimePicker dtpVan = CreateDatePicker(DateTime.Today.AddDays(1));
            DateTimePicker dtpTot = CreateDatePicker(DateTime.Today.AddDays(4));
            LoadCars();

            DataGridView grid = CreateDataGrid(cars);

            ComboBox cmbType = new()
            {
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 20, 0)
            };
            cmbType.Items.Add("Alle types");
            foreach (string t in cars.AsEnumerable().Select(r => r.Field<string>("Type")!).Distinct().OrderBy(t => t))
                cmbType.Items.Add(t);
            cmbType.SelectedIndex = 0;

            Button btnRent = CreateActionButton("Huur geselecteerde auto", null);

            cmbType.SelectedIndexChanged += (s, e) =>
            {
                cars.DefaultView.RowFilter = cmbType.SelectedIndex == 0
                    ? ""
                    : $"[Type] = '{cmbType.Text.Replace("'", "''")}'";
            };

            dtpVan.ValueChanged += (s, e) =>
            {
                if (dtpTot.Value.Date <= dtpVan.Value.Date) dtpTot.Value = dtpVan.Value.Date.AddDays(1);
                LoadCars();
            };
            dtpTot.ValueChanged += (s, e) => LoadCars();

            btnRent.Click += (s, e) =>
            {
                DataGridViewRow? row = grid.CurrentRow;
                if (row == null)
                {
                    Info("Selecteer eerst een auto in de lijst.");
                    return;
                }

                if (Convert.ToString(row.Cells["Beschikbaar"].Value) != "Ja")
                {
                    Info("Deze auto is niet beschikbaar in de gekozen periode.");
                    return;
                }

                DateTime start = dtpVan.Value.Date + PickupTime;
                DateTime end = dtpTot.Value.Date + PickupTime;
                int dagen = (end.Date - start.Date).Days;
                if (dagen < 1)
                {
                    Info("De einddatum moet na de startdatum liggen.");
                    return;
                }

                string auto = $"{row.Cells["Merk"].Value} {row.Cells["Model"].Value}";
                int dagprijs = Convert.ToInt32(row.Cells["Dagprijs"].Value);

                DialogResult confirm = MessageBox.Show(
                    $"Auto: {auto}\nPeriode: {start:dd-MM-yyyy} t/m {end:dd-MM-yyyy} ({dagen} dagen)\nTotaalprijs: € {dagprijs * dagen:N0}\n\nWil je deze auto reserveren?",
                    "Reservering bevestigen", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                if (RentCar(Convert.ToInt32(row.Cells["Id"].Value), start, end, out string message))
                {
                    Info("Je reservering is aangemaakt. Je vindt hem onder Reserveringen.");
                    ShowReserveringen();
                }
                else
                {
                    Info(message);
                    LoadCars();
                }
            };

            Control toolbar = CreateToolbar(
                CreateToolbarLabel("Type"), cmbType,
                CreateToolbarLabel("Van"), dtpVan,
                CreateToolbarLabel("Tot"), dtpTot,
                btnRent);

            ShowPage(btnWagenpark, "Wagenpark", "Kies een periode en huur een beschikbare auto", grid, toolbar);

            void LoadCars()
            {
                DateTime start = dtpVan.Value.Date + PickupTime;
                DateTime end = dtpTot.Value.Date + PickupTime;
                Fill(cars,
                    @"SELECT c.id AS Id, c.merk AS Merk, c.model AS Model, c.kenteken AS Kenteken,
                             c.type AS Type, c.dagprijs AS Dagprijs,
                             CASE
                                 WHEN LOWER(c.status) = 'buiten gebruik' THEN 'Buiten gebruik'
                                 WHEN LOWER(c.status) = 'onderhoud' THEN 'Onderhoud'
                                 WHEN EXISTS (SELECT 1 FROM reservering_car rc
                                              JOIN reservering r ON r.id = rc.reservering_id
                                              WHERE rc.car_id = c.id
                                                AND r.status <> 'geannuleerd'
                                                AND r.startdate < @eind
                                                AND r.enddate > @start)
                                     THEN 'Nee'
                                 ELSE 'Ja'
                             END AS Beschikbaar
                      FROM car c
                      WHERE c.deleted_at IS NULL
                      ORDER BY c.merk, c.model",
                    ("@start", start), ("@eind", end));
            }
        }

        private bool RentCar(int carId, DateTime start, DateTime end, out string message)
        {
            message = "";
            try
            {
                using MySqlConnection conn = new(passwords.ConnStr);
                conn.Open();
                using MySqlTransaction tx = conn.BeginTransaction();

                object? dagprijsValue = Scalar(conn, tx,
                    "SELECT dagprijs FROM car WHERE id = @car AND deleted_at IS NULL AND LOWER(status) NOT IN ('onderhoud', 'buiten gebruik') FOR UPDATE",
                    ("@car", carId));
                if (dagprijsValue == null)
                {
                    message = "Deze auto is niet beschikbaar voor verhuur.";
                    return false;
                }

                long overlap = Convert.ToInt64(Scalar(conn, tx,
                    @"SELECT COUNT(*) FROM reservering_car rc
                      JOIN reservering r ON r.id = rc.reservering_id
                      WHERE rc.car_id = @car
                        AND r.status <> 'geannuleerd'
                        AND r.startdate < @eind
                        AND r.enddate > @start",
                    ("@car", carId), ("@start", start), ("@eind", end)));
                if (overlap > 0)
                {
                    message = "Deze auto is in de gekozen periode net door iemand anders gereserveerd.";
                    return false;
                }

                int dagprijs = Convert.ToInt32(dagprijsValue);
                int dagen = (end.Date - start.Date).Days;

                long invoiceId = Insert(conn, tx,
                    "INSERT INTO invoice (status, dagprijs_bij_boeking, total_price) VALUES (0, @dagprijs, @totaal)",
                    ("@dagprijs", dagprijs), ("@totaal", dagprijs * dagen));

                long reserveringId = Insert(conn, tx,
                    "INSERT INTO reservering (employee_id, customer_id, invoice_id, startdate, enddate) VALUES (NULL, @klant, @factuur, @start, @eind)",
                    ("@klant", UserId), ("@factuur", invoiceId), ("@start", start), ("@eind", end));

                NonQuery(conn, tx,
                    "INSERT INTO reservering_car (reservering_id, car_id) VALUES (@reservering, @car)",
                    ("@reservering", reserveringId), ("@car", carId));

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                message = $"Er is een fout opgetreden. {ex.Message}";
                return false;
            }
        }

        // ===== Reserveringen en annuleren =====
        private void ShowReserveringen()
        {
            DataTable table = GetTable(
                @"SELECT r.id AS Reservering, r.startdate AS Startdatum, r.enddate AS Einddatum,
                         GROUP_CONCAT(CONCAT(c.merk, ' ', c.model) SEPARATOR ', ') AS Auto,
                         i.total_price AS Totaalprijs,
                         CASE
                             WHEN r.enddate < NOW() THEN 'Afgelopen'
                             WHEN r.startdate <= NOW() THEN 'Lopend'
                             ELSE 'Gepland'
                         END AS Status
                  FROM reservering r
                  LEFT JOIN reservering_car rc ON rc.reservering_id = r.id
                  LEFT JOIN car c ON c.id = rc.car_id
                  LEFT JOIN invoice i ON i.id = r.invoice_id
                  WHERE r.customer_id = @id
                  GROUP BY r.id, r.startdate, r.enddate, i.total_price
                  ORDER BY r.startdate DESC",
                ("@id", UserId));

            DataGridView grid = CreateDataGrid(table);
            Button btnCancel = CreateActionButton("Annuleer geselecteerde reservering", null, DangerColor);

            btnCancel.Click += (s, e) =>
            {
                DataGridViewRow? row = grid.CurrentRow;
                if (row == null)
                {
                    Info("Selecteer eerst een reservering in de lijst.");
                    return;
                }

                if (Convert.ToString(row.Cells["Status"].Value) != "Gepland")
                {
                    Info("Alleen geplande reserveringen kunnen worden geannuleerd.");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Weet je zeker dat je reservering {row.Cells["Reservering"].Value} ({row.Cells["Auto"].Value}) wilt annuleren?",
                    "Reservering annuleren", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;

                if (CancelReservering(Convert.ToInt32(row.Cells["Reservering"].Value)))
                {
                    Info("De reservering is geannuleerd.");
                    ShowReserveringen();
                }
                else
                {
                    Info("De reservering kon niet worden geannuleerd.");
                }
            };

            Control body = table.Rows.Count == 0 ? CreateEmptyMessage("Je hebt nog geen reserveringen.") : grid;
            ShowPage(btnReserveringen, "Reserveringen", "Je reserveringen. Geplande reserveringen kun je annuleren", body, CreateToolbar(btnCancel));
        }

        private bool CancelReservering(int reserveringId)
        {
            try
            {
                using MySqlConnection conn = new(passwords.ConnStr);
                conn.Open();
                using MySqlTransaction tx = conn.BeginTransaction();

                object? invoiceId = Scalar(conn, tx,
                    "SELECT invoice_id FROM reservering WHERE id = @id AND customer_id = @klant AND startdate > NOW() FOR UPDATE",
                    ("@id", reserveringId), ("@klant", UserId));
                if (invoiceId == null) return false;

                NonQuery(conn, tx, "DELETE FROM reservering WHERE id = @id", ("@id", reserveringId));
                NonQuery(conn, tx, "DELETE FROM invoice WHERE id = @factuur", ("@factuur", invoiceId));

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden. {ex.Message}");
                return false;
            }
        }

        // ===== Huurgeschiedenis en beoordelen =====
        private void ShowHuurgeschiedenis()
        {
            DataTable table = GetTable(
                @"SELECT r.id AS Reservering, c.id AS CarId, CONCAT(c.merk, ' ', c.model) AS Auto,
                         r.startdate AS Startdatum, r.enddate AS Einddatum,
                         IFNULL(CONCAT(b.sterren, ' / 5'), 'Nog niet beoordeeld') AS Beoordeling,
                         b.sterren AS Sterren, b.opmerking AS Opmerking
                  FROM reservering r
                  JOIN reservering_car rc ON rc.reservering_id = r.id
                  JOIN car c ON c.id = rc.car_id
                  LEFT JOIN beoordeling b ON b.reservering_id = r.id AND b.car_id = c.id
                  WHERE r.customer_id = @id AND r.enddate < NOW()
                  ORDER BY r.enddate DESC",
                ("@id", UserId));

            DataGridView grid = CreateDataGrid(table);
            Button btnRate = CreateActionButton("Beoordeel geselecteerde auto", null);

            btnRate.Click += (s, e) =>
            {
                DataGridViewRow? row = grid.CurrentRow;
                if (row == null)
                {
                    Info("Selecteer eerst een auto in de lijst.");
                    return;
                }

                string auto = Convert.ToString(row.Cells["Auto"].Value) ?? "";
                int huidigeSterren = row.Cells["Sterren"].Value is DBNull or null ? 0 : Convert.ToInt32(row.Cells["Sterren"].Value);
                string huidigeOpmerking = row.Cells["Opmerking"].Value as string ?? "";

                if (!AskRating(auto, huidigeSterren, huidigeOpmerking, out int sterren, out string opmerking)) return;

                int result = Run(
                    @"INSERT INTO beoordeling (reservering_id, car_id, sterren, opmerking)
                      SELECT rc.reservering_id, rc.car_id, @sterren, @opmerking
                      FROM reservering_car rc
                      JOIN reservering r ON r.id = rc.reservering_id
                      WHERE r.id = @reservering AND rc.car_id = @car AND r.customer_id = @klant AND r.enddate < NOW()
                      ON DUPLICATE KEY UPDATE sterren = @sterren, opmerking = @opmerking",
                    ("@sterren", sterren),
                    ("@opmerking", string.IsNullOrWhiteSpace(opmerking) ? null : opmerking),
                    ("@reservering", Convert.ToInt32(row.Cells["Reservering"].Value)),
                    ("@car", Convert.ToInt32(row.Cells["CarId"].Value)),
                    ("@klant", UserId));

                if (result >= 0)
                {
                    Info("Bedankt voor je beoordeling!");
                    ShowHuurgeschiedenis();
                }
            };

            Control body = table.Rows.Count == 0 ? CreateEmptyMessage("Je hebt nog geen afgelopen verhuurperiodes.") : grid;
            ShowPage(btnHuurgeschiedenis, "Huurgeschiedenis", "Afgelopen verhuurperiodes. Beoordeel de auto's die je hebt gehuurd", body, CreateToolbar(btnRate));
        }

        private bool AskRating(string auto, int huidigeSterren, string huidigeOpmerking, out int sterren, out string opmerking)
        {
            using Form dlg = CreateDialog($"Beoordeel {auto}", 420, 300);

            Label lblSterren = new() { Text = "Aantal sterren", AutoSize = true, Location = new Point(20, 20) };
            ComboBox cmbSterren = new()
            {
                Location = new Point(20, 46),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSterren.Items.AddRange(new object[] { "1 - Slecht", "2 - Matig", "3 - Voldoende", "4 - Goed", "5 - Uitstekend" });
            cmbSterren.SelectedIndex = huidigeSterren is >= 1 and <= 5 ? huidigeSterren - 1 : 4;

            Label lblOpmerking = new() { Text = "Opmerking (optioneel)", AutoSize = true, Location = new Point(20, 90) };
            TextBox txtOpmerking = new()
            {
                Location = new Point(20, 116),
                Size = new Size(380, 100),
                Multiline = true,
                MaxLength = 500,
                Text = huidigeOpmerking
            };

            Button btnOk = CreateActionButton("Opslaan", null);
            btnOk.Location = new Point(20, 238);
            btnOk.DialogResult = DialogResult.OK;

            Button btnAnnuleer = CreateActionButton("Annuleren", null, MutedText);
            btnAnnuleer.Location = new Point(130, 238);
            btnAnnuleer.DialogResult = DialogResult.Cancel;

            dlg.Controls.AddRange(new Control[] { lblSterren, cmbSterren, lblOpmerking, txtOpmerking, btnOk, btnAnnuleer });
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnAnnuleer;

            bool ok = dlg.ShowDialog(this) == DialogResult.OK;
            sterren = cmbSterren.SelectedIndex + 1;
            opmerking = txtOpmerking.Text.Trim();
            return ok;
        }

        // ===== Facturen en betalen =====
        private void ShowFacturen()
        {
            DataTable table = GetTable(
                @"SELECT i.id AS Factuurnummer, r.id AS Reservering,
                         i.dagprijs_bij_boeking AS DagprijsBijBoeking,
                         i.total_price AS Totaalprijs,
                         CASE i.status WHEN 1 THEN 'Betaald' ELSE 'Open' END AS Status
                  FROM invoice i
                  JOIN reservering r ON r.invoice_id = i.id
                  WHERE r.customer_id = @id
                  ORDER BY i.id DESC",
                ("@id", UserId));

            DataGridView grid = CreateDataGrid(table);
            Button btnPay = CreateActionButton("Betaal geselecteerde factuur", null);

            btnPay.Click += async (s, e) =>
            {
                DataGridViewRow? row = grid.CurrentRow;
                if (row == null)
                {
                    Info("Selecteer eerst een factuur in de lijst.");
                    return;
                }

                if (Convert.ToString(row.Cells["Status"].Value) != "Open")
                {
                    Info("Deze factuur is al betaald.");
                    return;
                }

                int factuur = Convert.ToInt32(row.Cells["Factuurnummer"].Value);
                int totaal = Convert.ToInt32(row.Cells["Totaalprijs"].Value);

                string? methode = AskPaymentMethod(factuur, totaal);
                if (methode == null) return;

                btnPay.Enabled = false;
                Cursor = Cursors.WaitCursor;
                await Task.Delay(1500);
                Cursor = Cursors.Default;

                int result = Run(
                    @"UPDATE invoice i
                      JOIN reservering r ON r.invoice_id = i.id
                      SET i.status = 1
                      WHERE i.id = @factuur AND r.customer_id = @klant",
                    ("@factuur", factuur), ("@klant", UserId));

                if (result >= 0)
                {
                    Info($"Betaling via {methode} gelukt. Bedankt!");
                    ShowFacturen();
                }
                else
                {
                    btnPay.Enabled = true;
                }
            };

            Control body = table.Rows.Count == 0 ? CreateEmptyMessage("Je hebt nog geen facturen.") : grid;
            ShowPage(btnFacturen, "Facturen", "Je facturen. Open facturen kun je hier betalen", body, CreateToolbar(btnPay));
        }

        private string? AskPaymentMethod(int factuur, int totaal)
        {
            using Form dlg = CreateDialog($"Factuur {factuur} betalen", 400, 240);

            Label lblTotaal = new()
            {
                Text = $"Te betalen: € {totaal:N0}",
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(20, 20)
            };

            Label lblMethode = new() { Text = "Betaalmethode", AutoSize = true, Location = new Point(20, 70) };
            ComboBox cmbMethode = new()
            {
                Location = new Point(20, 96),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMethode.Items.AddRange(new object[] { "iDEAL", "Creditcard", "PayPal" });
            cmbMethode.SelectedIndex = 0;

            Label lblDemo = new()
            {
                Text = "Dit is een demo: er wordt niet echt betaald.",
                AutoSize = true,
                ForeColor = MutedText,
                Location = new Point(20, 135)
            };

            Button btnBetaal = CreateActionButton($"Betaal € {totaal:N0}", null);
            btnBetaal.Location = new Point(20, 175);
            btnBetaal.DialogResult = DialogResult.OK;

            Button btnAnnuleer = CreateActionButton("Annuleren", null, MutedText);
            btnAnnuleer.Location = new Point(190, 175);
            btnAnnuleer.DialogResult = DialogResult.Cancel;

            dlg.Controls.AddRange(new Control[] { lblTotaal, lblMethode, cmbMethode, lblDemo, btnBetaal, btnAnnuleer });
            dlg.AcceptButton = btnBetaal;
            dlg.CancelButton = btnAnnuleer;

            return dlg.ShowDialog(this) == DialogResult.OK ? cmbMethode.Text : null;
        }

        // ===== Database =====
        private static MySqlCommand BuildCommand(MySqlConnection conn, MySqlTransaction? tx, string sql, (string Name, object? Value)[] parameters)
        {
            MySqlCommand cmd = new(sql, conn, tx);
            foreach ((string name, object? value) in parameters)
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            return cmd;
        }

        private static object? Scalar(MySqlConnection conn, MySqlTransaction tx, string sql, params (string Name, object? Value)[] parameters)
        {
            using MySqlCommand cmd = BuildCommand(conn, tx, sql, parameters);
            return cmd.ExecuteScalar();
        }

        private static int NonQuery(MySqlConnection conn, MySqlTransaction tx, string sql, params (string Name, object? Value)[] parameters)
        {
            using MySqlCommand cmd = BuildCommand(conn, tx, sql, parameters);
            return cmd.ExecuteNonQuery();
        }

        private static long Insert(MySqlConnection conn, MySqlTransaction tx, string sql, params (string Name, object? Value)[] parameters)
        {
            using MySqlCommand cmd = BuildCommand(conn, tx, sql, parameters);
            cmd.ExecuteNonQuery();
            return cmd.LastInsertedId;
        }

        private int Run(string sql, params (string Name, object? Value)[] parameters)
        {
            try
            {
                using MySqlConnection conn = new(passwords.ConnStr);
                conn.Open();
                using MySqlCommand cmd = BuildCommand(conn, null, sql, parameters);
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden. {ex.Message}");
                return -1;
            }
        }

        private void Fill(DataTable table, string query, params (string Name, object? Value)[] parameters)
        {
            try
            {
                using MySqlConnection conn = new(passwords.ConnStr);
                using MySqlCommand cmd = BuildCommand(conn, null, query, parameters);
                using MySqlDataAdapter adapter = new(cmd);
                table.Clear();
                adapter.Fill(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden. {ex.Message}");
            }
        }

        private DataTable GetTable(string query, params (string Name, object? Value)[] parameters)
        {
            DataTable table = new();
            Fill(table, query, parameters);
            return table;
        }

        // ===== Onderdelen en opmaak =====
        private static void Info(string text, string title = "RentACar")
        {
            MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static Form CreateDialog(string title, int width, int height)
        {
            return new Form
            {
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                ClientSize = new Size(width, height),
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.White
            };
        }

        private static Button CreateActionButton(string text, EventHandler? onClick, Color? color = null)
        {
            Button btn = new()
            {
                Text = text,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(0, 34),
                Padding = new Padding(12, 0, 12, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = color ?? AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 12, 0),
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            if (onClick != null) btn.Click += onClick;
            return btn;
        }

        private static DateTimePicker CreateDatePicker(DateTime value)
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd-MM-yyyy",
                Width = 130,
                MinDate = DateTime.Today,
                Value = value,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 20, 0)
            };
        }

        private static Label CreateToolbarLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = MutedText,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 6, 6, 0)
            };
        }

        private static FlowLayoutPanel CreateToolbar(params Control[] controls)
        {
            FlowLayoutPanel toolbar = new()
            {
                Dock = DockStyle.Top,
                Height = 56,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 0, 0, 12)
            };
            toolbar.Controls.AddRange(controls);
            return toolbar;
        }

        private static Label CreateEmptyMessage(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ForeColor = MutedText,
                Font = new Font("Segoe UI", 12F),
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private static DataGridView CreateDataGrid(DataTable table)
        {
            DataGridView grid = CreateGrid();
            grid.DataSource = table;
            FormatColumns(grid);
            return grid;
        }

        private static DataGridView CreateGrid()
        {
            DataGridView grid = new()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 232, 236),
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 44
            };

            grid.RowTemplate.Height = 40;
            grid.Font = new Font("Segoe UI", 10F);

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(73, 80, 87);
            grid.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(73, 80, 87);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 237, 252);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 252);

            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (grid.Columns[e.ColumnIndex].Name is not ("Status" or "Beschikbaar")) return;

                Color? color = e.Value?.ToString() switch
                {
                    "Betaald" or "Lopend" or "Ja" => Color.FromArgb(25, 135, 84),
                    "Open" => Color.FromArgb(214, 118, 0),
                    "Gepland" => AccentColor,
                    "Nee" or "Buiten gebruik" => DangerColor,
                    "Afgelopen" or "Onderhoud" => MutedText,
                    _ => null
                };

                if (color == null) return;
                e.CellStyle.ForeColor = color.Value;
                e.CellStyle.Font = BoldFont;
            };

            return grid;
        }

        private static void FormatColumns(DataGridView grid)
        {
            CultureInfo nl = new("nl-NL");

            foreach (DataGridViewColumn col in grid.Columns)
            {
                switch (col.Name)
                {
                    case "Startdatum":
                    case "Einddatum":
                        col.DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";
                        break;

                    case "Dagprijs":
                    case "DagprijsBijBoeking":
                    case "Totaalprijs":
                        col.DefaultCellStyle.Format = "€ #,##0";
                        col.DefaultCellStyle.FormatProvider = nl;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        break;

                    case "Id":
                    case "Reservering":
                    case "Factuurnummer":
                        col.FillWeight = 40;
                        break;

                    case "CarId":
                    case "Sterren":
                        col.Visible = false;
                        break;
                }

                if (col.Name == "DagprijsBijBoeking") col.HeaderText = "Dagprijs bij boeking";
            }
        }
    }
}