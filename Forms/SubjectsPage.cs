using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SchoolRMS.Database;

namespace SchoolRMS.Forms
{
    public class SubjectsPage : UserControl
    {
        private TextBox _txtSubject, _txtClass, _txtTotal;
        private Button _btnSave, _btnDelete, _btnClear;
        private DataGridView _grid;
        private int _selId = -1;
        private Label _lblFormTitle;

        public SubjectsPage()
        {
            this.BackColor = Theme.BgMain;
            Build();
            Reload();
        }

        private void Build()
        {
            int px = 28, py = 24;

            var lblTitle = Theme.MakeLabel("Subject Management", Theme.FontTitle);
            lblTitle.Location = new Point(px, py);
            this.Controls.Add(lblTitle);

            var lblSub = Theme.MakeLabel("Manage subjects for each class", Theme.FontSmall, Theme.TextSec);
            lblSub.Location = new Point(px, py + 36);
            this.Controls.Add(lblSub);

            // Form card
            var card = Theme.MakeCard(940, 155);
            card.Location = new Point(px, py + 70);
            card.Paint += (s, e) => Theme.PaintCardBorder(e, card.Width, card.Height);

            _lblFormTitle = new Label
            {
                Text = "ADD NEW SUBJECT",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Theme.Accent,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(16, 14)
            };
            card.Controls.Add(_lblFormTitle);

            AddField(card, "Subject Name", 16,  36, 260, out _txtSubject);
            AddField(card, "Class",       292,  36, 130, out _txtClass);
            AddField(card, "Total Marks", 438,  36, 130, out _txtTotal);
            _txtTotal.Text = "100";

            _btnSave   = Theme.MakeButton("  Save",   Theme.Accent,    120, 36); _btnSave.Location   = new Point(16,  106); _btnSave.Click += Save;
            _btnDelete = Theme.MakeButton("  Delete", Theme.AccentRed,  120, 36); _btnDelete.Location = new Point(148, 106); _btnDelete.Click += Delete;
            _btnClear  = Theme.MakeButton("  Clear",  Theme.BgInput,    120, 36);
            _btnClear.ForeColor = Theme.TextSec;
            _btnClear.Location = new Point(280, 106); _btnClear.Click += (s, e) => ClearForm();
            card.Controls.AddRange(new Control[] { _btnSave, _btnDelete, _btnClear });
            this.Controls.Add(card);

            _grid = Theme.MakeGrid();
            _grid.Location = new Point(px, py + 248);
            _grid.Size = new Size(940, 390);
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

        private void Reload()
        {
            _grid.DataSource = DB.Query("SELECT Id, SubjectName, Class, TotalMarks FROM Subjects ORDER BY Class, SubjectName");
        }

        private void GridClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            _selId = Convert.ToInt32(row.Cells["Id"].Value);
            _txtSubject.Text = row.Cells["SubjectName"].Value.ToString();
            _txtClass.Text   = row.Cells["Class"].Value.ToString();
            _txtTotal.Text   = row.Cells["TotalMarks"].Value.ToString();
            _lblFormTitle.Text = "EDIT SUBJECT";
            _lblFormTitle.ForeColor = Theme.AccentAmb;
        }

        private void Save(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtSubject.Text) || string.IsNullOrWhiteSpace(_txtClass.Text))
            { MessageBox.Show("Subject and Class are required.", "Validation"); return; }

            int total = int.TryParse(_txtTotal.Text, out int t) ? t : 100;
            try
            {
                if (_selId == -1)
                    DB.NonQuery("INSERT INTO Subjects(SubjectName,Class,TotalMarks) VALUES(@n,@c,@t)",
                        new[] { new SqlParameter("@n", _txtSubject.Text), new SqlParameter("@c", _txtClass.Text), new SqlParameter("@t", total) });
                else
                    DB.NonQuery("UPDATE Subjects SET SubjectName=@n,Class=@c,TotalMarks=@t WHERE Id=@id",
                        new[] { new SqlParameter("@n", _txtSubject.Text), new SqlParameter("@c", _txtClass.Text), new SqlParameter("@t", total), new SqlParameter("@id", _selId) });

                MessageBox.Show("Saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); Reload();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void Delete(object s, EventArgs e)
        {
            if (_selId == -1) { MessageBox.Show("Select a subject first."); return; }
            if (MessageBox.Show("Delete subject?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DB.NonQuery("DELETE FROM Subjects WHERE Id=@id", new[] { new SqlParameter("@id", _selId) });
                ClearForm(); Reload();
            }
        }

        private void ClearForm()
        {
            _selId = -1;
            _txtSubject.Text = _txtClass.Text = "";
            _txtTotal.Text = "100";
            _lblFormTitle.Text = "ADD NEW SUBJECT";
            _lblFormTitle.ForeColor = Theme.Accent;
        }
    }
}
