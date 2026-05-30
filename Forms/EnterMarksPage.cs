using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SchoolRMS.Database;
using SchoolRMS.Models;

namespace SchoolRMS.Forms
{
    // Helper for combo boxes that need to store an Id
    public class CbItem
    {
        public string Label { get; }
        public int    Id    { get; }
        public int    Extra { get; }  // TotalMarks for subjects
        public CbItem(string label, int id, int extra = 0) { Label = label; Id = id; Extra = extra; }
        public override string ToString() => Label;
    }

    public class EnterMarksPage : UserControl
    {
        private ComboBox _cmbClass, _cmbStudent, _cmbSubject, _cmbExamType, _cmbYear;
        private TextBox  _txtMarks;
        private Button   _btnSave;
        private DataGridView _grid;
        private Label _lblPreview; // live grade preview

        public EnterMarksPage()
        {
            this.BackColor = Theme.BgMain;
            Build();
            LoadClasses();
        }

        private void Build()
        {
            int px = 28, py = 24;

            var lblTitle = Theme.MakeLabel("Enter Student Marks", Theme.FontTitle);
            lblTitle.Location = new Point(px, py);
            this.Controls.Add(lblTitle);

            var lblSub = Theme.MakeLabel("Select student and subject, then enter the obtained marks", Theme.FontSmall, Theme.TextSec);
            lblSub.Location = new Point(px, py + 36);
            this.Controls.Add(lblSub);

            // ---- Form card ----
            var card = Theme.MakeCard(940, 188);
            card.Location = new Point(px, py + 70);
            card.Paint += (s, e) => Theme.PaintCardBorder(e, card.Width, card.Height);

            // Row 1
            AddCbField(card, "Class",   16, 16, 120, out _cmbClass);
            AddCbField(card, "Student", 152, 16, 220, out _cmbStudent);
            AddCbField(card, "Subject", 388, 16, 220, out _cmbSubject);
            _cmbClass.SelectedIndexChanged += (s, e) => PopulateStudentsSubjects();
            _cmbSubject.SelectedIndexChanged += (s, e) => UpdatePreview();

            // Row 2
            AddCbField(card, "Exam Type", 16, 88, 150, out _cmbExamType);
            _cmbExamType.Items.AddRange(new object[] { "Annual", "Mid-Term", "Monthly Test", "Pre-Board" });
            _cmbExamType.SelectedIndex = 0;

            AddCbField(card, "Year", 182, 88, 100, out _cmbYear);
            for (int y = DateTime.Now.Year; y >= DateTime.Now.Year - 5; y--) _cmbYear.Items.Add(y);
            _cmbYear.SelectedIndex = 0;

            var lblM = Theme.MakeLabel("Obtained Marks", Theme.FontSmall, Theme.TextSec);
            lblM.Location = new Point(298, 88);
            _txtMarks = Theme.MakeTextBox(120);
            _txtMarks.Location = new Point(298, 108);
            _txtMarks.TextChanged += (s, e) => UpdatePreview();
            card.Controls.AddRange(new Control[] { lblM, _txtMarks });

            // Live preview badge
            _lblPreview = new Label
            {
                Text = "Enter marks to see grade",
                Font = new Font("Segoe UI", 9),
                ForeColor = Theme.TextSec,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(434, 118)
            };
            card.Controls.Add(_lblPreview);

            _btnSave = Theme.MakeButton("  Save Marks", Theme.Accent, 150, 38);
            _btnSave.Location = new Point(16, 140);
            _btnSave.Click += SaveMarks;
            card.Controls.Add(_btnSave);

            this.Controls.Add(card);

            // ---- Existing results grid ----
            var lblGrid = Theme.MakeLabel("Existing Marks for Selected Class", Theme.FontSub);
            lblGrid.Location = new Point(px, py + 278);
            this.Controls.Add(lblGrid);

            _grid = Theme.MakeGrid();
            _grid.Location = new Point(px, py + 308);
            _grid.Size = new Size(940, 300);
            this.Controls.Add(_grid);
        }

        private void AddCbField(Panel p, string label, int x, int y, int w, out ComboBox cb)
        {
            var lbl = Theme.MakeLabel(label, Theme.FontSmall, Theme.TextSec);
            lbl.Location = new Point(x, y);
            cb = Theme.MakeCombo(w);
            cb.Location = new Point(x, y + 18);
            p.Controls.AddRange(new Control[] { lbl, cb });
        }

        private void LoadClasses()
        {
            _cmbClass.Items.Clear();
            var dt = DB.Query("SELECT DISTINCT Class FROM Students ORDER BY Class");
            foreach (DataRow row in dt.Rows)
                _cmbClass.Items.Add(row["Class"].ToString());
            if (_cmbClass.Items.Count > 0) _cmbClass.SelectedIndex = 0;
        }

        private void PopulateStudentsSubjects()
        {
            if (_cmbClass.SelectedItem == null) return;
            string cls = _cmbClass.SelectedItem.ToString();

            _cmbStudent.Items.Clear();
            var sdt = DB.Query("SELECT Id, Name, RollNo FROM Students WHERE Class=@c ORDER BY Name",
                new[] { new SqlParameter("@c", cls) });
            foreach (DataRow r in sdt.Rows)
                _cmbStudent.Items.Add(new CbItem($"{r["Name"]} ({r["RollNo"]})", Convert.ToInt32(r["Id"])));
            if (_cmbStudent.Items.Count > 0) _cmbStudent.SelectedIndex = 0;

            _cmbSubject.Items.Clear();
            var subdt = DB.Query("SELECT Id, SubjectName, TotalMarks FROM Subjects WHERE Class=@c ORDER BY SubjectName",
                new[] { new SqlParameter("@c", cls) });
            foreach (DataRow r in subdt.Rows)
                _cmbSubject.Items.Add(new CbItem(r["SubjectName"].ToString(), Convert.ToInt32(r["Id"]), Convert.ToInt32(r["TotalMarks"])));
            if (_cmbSubject.Items.Count > 0) _cmbSubject.SelectedIndex = 0;

            LoadGrid(cls);
        }

        private void UpdatePreview()
        {
            if (_cmbSubject.SelectedItem is CbItem sub && double.TryParse(_txtMarks.Text, out double obtained))
            {
                double pct  = sub.Extra > 0 ? obtained / sub.Extra * 100 : 0;
                string grade   = Grades.GetGrade(pct);
                string remarks = Grades.GetRemarks(pct);
                bool   pass    = Grades.IsPassing(pct);

                _lblPreview.Text      = $"  {pct:F1}%   Grade: {grade}   {remarks}";
                _lblPreview.ForeColor = pass ? Theme.Accent : Theme.AccentRed;
            }
            else
            {
                _lblPreview.Text      = "Enter marks to see grade";
                _lblPreview.ForeColor = Theme.TextSec;
            }
        }

        private void SaveMarks(object s, EventArgs e)
        {
            if (_cmbStudent.SelectedItem == null || _cmbSubject.SelectedItem == null)
            { MessageBox.Show("Select a student and subject.", "Validation"); return; }

            if (!double.TryParse(_txtMarks.Text, out double marks))
            { MessageBox.Show("Enter a valid number for marks.", "Validation"); return; }

            var stu  = (CbItem)_cmbStudent.SelectedItem;
            var sub  = (CbItem)_cmbSubject.SelectedItem;
            string et = _cmbExamType.SelectedItem?.ToString() ?? "Annual";
            int year  = Convert.ToInt32(_cmbYear.SelectedItem);

            if (marks > sub.Extra || marks < 0)
            { MessageBox.Show($"Marks must be between 0 and {sub.Extra}.", "Validation"); return; }

            try
            {
                // Check if already exists
                var ex2 = DB.Query(
                    "SELECT Id FROM Results WHERE StudentId=@s AND SubjectId=@sub AND ExamType=@et AND Year=@y",
                    new[] {
                        new SqlParameter("@s",   stu.Id),
                        new SqlParameter("@sub", sub.Id),
                        new SqlParameter("@et",  et),
                        new SqlParameter("@y",   year)
                    });

                if (ex2.Rows.Count > 0)
                {
                    int rid = Convert.ToInt32(ex2.Rows[0]["Id"]);
                    DB.NonQuery("UPDATE Results SET ObtainedMarks=@m WHERE Id=@id",
                        new[] { new SqlParameter("@m", marks), new SqlParameter("@id", rid) });
                    MessageBox.Show("Marks updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DB.NonQuery("INSERT INTO Results(StudentId,SubjectId,ObtainedMarks,ExamType,Year) VALUES(@s,@sub,@m,@et,@y)",
                        new[] {
                            new SqlParameter("@s",   stu.Id),
                            new SqlParameter("@sub", sub.Id),
                            new SqlParameter("@m",   marks),
                            new SqlParameter("@et",  et),
                            new SqlParameter("@y",   year)
                        });
                    MessageBox.Show("Marks saved!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                _txtMarks.Clear();
                LoadGrid(_cmbClass.SelectedItem?.ToString());
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void LoadGrid(string cls)
        {
            if (string.IsNullOrEmpty(cls)) return;
            _grid.DataSource = DB.Query(@"
                SELECT s.Name AS [Student], s.RollNo AS [Roll No],
                       sub.SubjectName AS [Subject],
                       r.ObtainedMarks AS [Obtained], sub.TotalMarks AS [Total],
                       CAST(ROUND(r.ObtainedMarks/sub.TotalMarks*100,1) AS NVARCHAR) + '%' AS [Percentage],
                       r.ExamType, r.Year
                FROM Results r
                JOIN Students s   ON r.StudentId = s.Id
                JOIN Subjects sub ON r.SubjectId = sub.Id
                WHERE s.Class = @c
                ORDER BY s.Name, sub.SubjectName",
                new[] { new SqlParameter("@c", cls) });
        }
    }
}
