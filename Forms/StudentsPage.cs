using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SchoolRMS.Database;

namespace SchoolRMS.Forms
{
    public class StudentsPage : UserControl
    {
        private TextBox _txtName, _txtRoll, _txtClass, _txtSection, _txtSearch;
        private Button _btnSave, _btnDelete, _btnClear;
        private DataGridView _grid;
        private int _selId = -1;
        private Label _lblFormTitle;

        public StudentsPage()
        {
            this.BackColor = Theme.BgMain;
            Build();
            Reload();
        }

        private void Build()
        {
            int px = 28, py = 24;

            // Page header
            var lblTitle = Theme.MakeLabel("Student Management", Theme.FontTitle);
            lblTitle.Location = new Point(px, py);
            this.Controls.Add(lblTitle);

            var lblSub = Theme.MakeLabel("Add, edit, or remove student records", Theme.FontSmall, Theme.TextSec);
            lblSub.Location = new Point(px, py + 36);
            this.Controls.Add(lblSub);

            // ---- Form card ----
            var card = Theme.MakeCard(940, 160);
            card.Location = new Point(px, py + 70);
            card.Paint += (s, e) => Theme.PaintCardBorder(e, card.Width, card.Height);

            _lblFormTitle = new Label
            {
                Text = "ADD NEW STUDENT",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Theme.Accent,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(16, 14)
            };
            card.Controls.Add(_lblFormTitle);

            // Row 1 fields
            AddField(card, "Full Name",    16,  36, 240, out _txtName);
            AddField(card, "Roll Number", 272,  36, 150, out _txtRoll);
            AddField(card, "Class",       438,  36, 120, out _txtClass);
            AddField(card, "Section",     574,  36, 100, out _txtSection);

            // Buttons
            _btnSave = Theme.MakeButton("  Save", Theme.Accent, 120, 36);
            _btnSave.Location = new Point(16, 108);
            _btnSave.Click += Save;
            card.Controls.Add(_btnSave);

            _btnDelete = Theme.MakeButton("  Delete", Theme.AccentRed, 120, 36);
            _btnDelete.Location = new Point(148, 108);
            _btnDelete.Click += Delete;
            card.Controls.Add(_btnDelete);

            _btnClear = Theme.MakeButton("  Clear", Theme.BgInput, 120, 36);
            _btnClear.ForeColor = Theme.TextSec;
            _btnClear.Location = new Point(280, 108);
            _btnClear.Click += (s, e) => ClearForm();
            card.Controls.Add(_btnClear);

            this.Controls.Add(card);

            // ---- Search ----
            _txtSearch = Theme.MakeTextBox(300);
            _txtSearch.Text = "Search name or roll no...";
            _txtSearch.ForeColor = Theme.TextSec;
            _txtSearch.GotFocus += (s, e) => {
                if (_txtSearch.ForeColor == Theme.TextSec)
                { _txtSearch.Text = ""; _txtSearch.ForeColor = Theme.TextPrim; }
            };
            _txtSearch.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(_txtSearch.Text))
                { _txtSearch.Text = "Search name or roll no..."; _txtSearch.ForeColor = Theme.TextSec; }
            };
            _txtSearch.Location = new Point(px, py + 248);
            _txtSearch.TextChanged += (s, e) => {
                if (_txtSearch.ForeColor != Theme.TextSec) Reload(_txtSearch.Text);
            };
            this.Controls.Add(_txtSearch);

            // ---- Grid ----
            _grid = Theme.MakeGrid();
            _grid.Location = new Point(px, py + 292);
            _grid.Size = new Size(940, 340);
            _grid.CellClick += GridClick;
            this.Controls.Add(_grid);
        }

        private void AddField(Panel p, string label, int x, int y, int w, out TextBox txt)
        {
            var lbl = Theme.MakeLabel(label, Theme.FontSmall, Theme.TextSec);
            lbl.Location = new Point(x, y);
            txt = Theme.MakeTextBox(w);
            txt.Location = new Point(x, y + 18);
            p.Controls.AddRange(new Control[] { lbl, txt });
        }

        private void Reload(string search = "")
        {
            string sql = string.IsNullOrWhiteSpace(search)
                ? "SELECT Id, Name, RollNo, Class, Section FROM Students ORDER BY Id DESC"
                : "SELECT Id, Name, RollNo, Class, Section FROM Students WHERE Name LIKE @s OR RollNo LIKE @s ORDER BY Id DESC";

            var parms = string.IsNullOrWhiteSpace(search)
                ? null
                : new[] { new SqlParameter("@s", $"%{search}%") };

            _grid.DataSource = DB.Query(sql, parms);
        }

        private void GridClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            _selId = Convert.ToInt32(row.Cells["Id"].Value);
            _txtName.Text    = row.Cells["Name"].Value.ToString();
            _txtRoll.Text    = row.Cells["RollNo"].Value.ToString();
            _txtClass.Text   = row.Cells["Class"].Value.ToString();
            _txtSection.Text = row.Cells["Section"].Value?.ToString() ?? "";
            _lblFormTitle.Text = "EDIT STUDENT";
            _lblFormTitle.ForeColor = Theme.AccentAmb;
        }

        private void Save(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text) || string.IsNullOrWhiteSpace(_txtRoll.Text) || string.IsNullOrWhiteSpace(_txtClass.Text))
            {
                MessageBox.Show("Name, Roll No, and Class are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_selId == -1)
                {
                    DB.NonQuery(
                        "INSERT INTO Students(Name,RollNo,Class,Section) VALUES(@n,@r,@c,@s)",
                        new[] {
                            new SqlParameter("@n", _txtName.Text),
                            new SqlParameter("@r", _txtRoll.Text),
                            new SqlParameter("@c", _txtClass.Text),
                            new SqlParameter("@s", _txtSection.Text)
                        });
                    MessageBox.Show("Student added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DB.NonQuery(
                        "UPDATE Students SET Name=@n,RollNo=@r,Class=@c,Section=@s WHERE Id=@id",
                        new[] {
                            new SqlParameter("@n", _txtName.Text),
                            new SqlParameter("@r", _txtRoll.Text),
                            new SqlParameter("@c", _txtClass.Text),
                            new SqlParameter("@s", _txtSection.Text),
                            new SqlParameter("@id", _selId)
                        });
                    MessageBox.Show("Student updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                ClearForm(); Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete(object s, EventArgs e)
        {
            if (_selId == -1) { MessageBox.Show("Select a student first."); return; }
            if (MessageBox.Show("Delete this student? All their results will also be removed.", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DB.NonQuery("DELETE FROM Results WHERE StudentId=@id", new[] { new SqlParameter("@id", _selId) });
                DB.NonQuery("DELETE FROM Students WHERE Id=@id",  new[] { new SqlParameter("@id", _selId) });
                ClearForm(); Reload();
            }
        }

        private void ClearForm()
        {
            _selId = -1;
            _txtName.Text = _txtRoll.Text = _txtClass.Text = _txtSection.Text = "";
            _lblFormTitle.Text = "ADD NEW STUDENT";
            _lblFormTitle.ForeColor = Theme.Accent;
        }
    }
}
