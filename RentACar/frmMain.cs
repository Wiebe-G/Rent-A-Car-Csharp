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
    public partial class frmMain : Form
    {
        User _user;
        Passwords passwords = new();
        private userCtrlAdminOpeningTimes? _openingTimesControl;
        internal frmMain(User user)
        {
            InitializeComponent();
            _user = user;
            // hier de role pakken omdat het te lastig was om in login te doen 
            GetCorrectRole();
            btnOpenProfileForm.Text = $"{_user.fname} {_user.lname}";
            btnOpenEmployeePanel.Enabled = _user.role == "customer" ? false : true;
            btnOpenEmployeePanel.Visible = _user.role == "customer" ? false : true;
            ShowCustomerForm();
        }

        internal void GetCorrectRole()
        {
            using MySqlConnection conn = new(passwords.ConnStr);
            try
            {
                conn.Open();

                string query = "SELECT name FROM role WHERE id = @id";

                using MySqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@id", int.Parse(_user.role));

                using MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string Role = reader.GetString("name");
                    _user.role = Role;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden. {ex.Message} \n Stacktrace: {ex.StackTrace}");
            }
        }

        private void btnOpenEmployeePanel_Click(object sender, EventArgs e)
        {
            frmEmployee emp = new(_user);
            this.Hide();
            emp.Show();
        }

        private void btnOpenProfileForm_Click(object sender, EventArgs e)
        {
            if (_openingTimesControl != null)
            {
                _openingTimesControl.Visible = false;
                btnOpenOpeningHours.Text = "Openingstijden";
            }

            frmUserProfile user = new(_user);
            this.Hide();
            user.Show();
        }

        private void btnOpenOpeningHours_Click(object sender, EventArgs e)
        {
            if (_openingTimesControl == null)
            {
                _openingTimesControl = new userCtrlAdminOpeningTimes(canEdit: false)
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0),
                    Visible = false
                };

                pnlCustomer.Controls.Add(_openingTimesControl);
            }

            _openingTimesControl.Visible = !_openingTimesControl.Visible;
            if (_openingTimesControl.Visible)
            {
                _openingTimesControl.BringToFront();
            }

            btnOpenOpeningHours.Text = _openingTimesControl.Visible
                ? "Terug"
                : "Openingstijden";
        }

        private void ShowCustomerForm()
        {
            frmCustomer customer = new(_user)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            pnlCustomer.Controls.Clear();
            pnlCustomer.Controls.Add(customer);
            pnlCustomer.Visible = true;
            pnlCustomer.BringToFront();
            customer.Show();
        }
    }
}
