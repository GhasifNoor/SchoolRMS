using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SchoolRMS.Database;

namespace SchoolRMS.Forms
{
    public class UsersPage : UserControl
    {
        private TextBox  _txtUser, _txtPass;
        private ComboBox _cmbRole;
        private Button   _btnSave, _btnDelete, _btnClear;
        private DataGridView _grid;
        private int _selId = -1;
        private Label _lblFormTitle;

        public UsersPage()
        {
            this.BackColor = Theme.BgMain;
            Build();
            Reload();
        }

        private void Build()
        {
            int px = 28, py = 24;

            var lblTitle = Theme.MakeLabel("User Management", Theme.FontTitle);
            lblTitle.Location = new Point(px, py);
            this.Controls.Add(lblTitle);

            var lblSub = Theme.MakeLabel("Create and manage system user accounts", Theme.FontSmall, Theme.TextSec);
            lblSub.Location = new Point(px, py + 36);
            this.Controls.Add(lblSub);

            // Form card
            var card = Theme.MakeCard(940, 155);
            card.Location = new Point(px, py + 70);
            card.Paint += (s, e) => Theme.PaintCardBorder(e, card.Width, card.Height);

            _lblFormTitle = new Label
            {
                Text = "ADD NEW USER",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Theme.Accent,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(16, 14)
            };
            card.Controls.Add(_lblFormTitle);

            // Fields
            var lblU = Theme.MakeLabel("Username", Theme.FontSmall, Theme.TextSec);
            lblU.Location = new Point(16, 36);
            _txtUser = Theme.MakeTextBox(200);
            _txtUser.Location = new Point(16, 54);
            card.Controls.AddRange(new Control[] { lblU, _txtUser });

            var lblP = Theme.MakeLabel("Password", Theme.FontSmall, Theme.TextSec);
            lblP.Location = new Point(232, 36);
            _txtPass = Theme.MakeTextBox(200);
            _txtPass.Location = new Point(232, 54);
            card.Controls.AddRange(new Control[] { lblP, _txtPass });

            var lblR = Theme.MakeLabel("Role", Theme.FontSmall, Theme.TextSec);
            lblR.Location = new Point(448, 36);
            _cmbRole = Theme.MakeCombo(140);
            _cmbRole.Location = new Point(448, 54);
            _cmbRole.Items.AddRange(new object[] { "Admin", "Teacher", "Student" });
            _cmbRole.SelectedIndex = 1;
            card.Controls.AddRange(new Control[] { lblR, _cmbRole });

            _btnSave   = Theme.MakeButton("  Save",   Theme.Accent,    120, 36); _btnSave.Location   = new Point(16,  106); _btnSave.Click += Save;
            _btnDelete = Theme.MakeButton("  Delete", Theme.AccentRed,  120, 36); _btnDelete.Location = new Point(148, 106); _btnDelete.Click += Delete;
            _btnClear  = Theme.MakeButton("  Clear",  Theme.BgInput,    120, 36); _btnClear.ForeColor = Theme.TextSec;
            _btnClear.Location = new Point(280, 106); _btnClear.Click += (s, e) => ClearForm();
            card.Controls.AddRange(new Control[] { _btnSave, _btnDelete, _btnClear });
            this.Controls.Add(card);

            // Note
            var note = Theme.MakeLabel("Note: For students, set Username = their Roll No so they can log in.", Theme.FontSmall, Theme.AccentAmb);
            note.Location = new Point(px, py + 242);
            this.Controls.Add(note);

            // Grid
            _grid = Theme.MakeGrid();
            _grid.Location = new Point(px, py + 268);
            _grid.Size = new Size(940, 360);
            _grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = _grid.Rows[e.RowIndex];
                _selId = Convert.ToInt32(row.Cells["Id"].Value);
                _txtUser.Text = row.Cells["Username"].Value.ToString();
                _txtPass.Text = row.Cells["Password"].Value.ToString();
                _cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();
                _lblFormTitle.Text = "EDIT USER";
                _lblFormTitle.ForeColor = Theme.AccentAmb;
            };
            this.Controls.Add(_grid);
        }

        private void Reload()
        {
            _grid.DataSource = DB.Query("SELECT Id, Username, Password, Role FROM Users ORDER BY Role, Username");
        }

        private void Save(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtUser.Text) || string.IsNullOrWhiteSpace(_txtPass.Text))
            { MessageBox.Show("Username and Password are required.", "Validation"); return; }
            try
            {
                if (_selId == -1)
                    DB.NonQuery("INSERT INTO Users(Username,Password,Role) VALUES(@u,@p,@r)",
                        new[] { new SqlParameter("@u", _txtUser.Text), new SqlParameter("@p", _txtPass.Text), new SqlParameter("@r", _cmbRole.SelectedItem.ToString()) });
                else
                    DB.NonQuery("UPDATE Users SET Username=@u,Password=@p,Role=@r WHERE Id=@id",
                        new[] { new SqlParameter("@u", _txtUser.Text), new SqlParameter("@p", _txtPass.Text), new SqlParameter("@r", _cmbRole.SelectedItem.ToString()), new SqlParameter("@id", _selId) });
                MessageBox.Show("Saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); Reload();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void Delete(object s, EventArgs e)
        {
            if (_selId == -1) { MessageBox.Show("Select a user first."); return; }
            if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { DB.NonQuery("DELETE FROM Users WHERE Id=@id", new[] { new SqlParameter("@id", _selId) }); ClearForm(); Reload(); }
        }

        private void ClearForm()
        {
            _selId = -1; _txtUser.Text = _txtPass.Text = "";
            _cmbRole.SelectedIndex = 1;
            _lblFormTitle.Text = "ADD NEW USER";
            _lblFormTitle.ForeColor = Theme.Accent;
        }
    }
}
