using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using SchoolRMS.Database;
using SchoolRMS.Models;

namespace SchoolRMS.Forms
{
    public class ResultsPage : UserControl
    {
        private ComboBox _cmbClass, _cmbStudent, _cmbExamType, _cmbYear;
        private Button _btnSearch, _btnPrint;
        private DataGridView _grid;
        private Panel _summaryBar;
        private Label _lblSummary;

        public ResultsPage()
        {
            this.BackColor = Theme.BgMain;
            Build();
            FillFilters();
        }

        private void Build()
        {
            int px = 28, py = 24;

            var lblTitle = Theme.MakeLabel("View Results", Theme.FontTitle);
            lblTitle.Location = new Point(px, py);
            this.Controls.Add(lblTitle);

            var lblSub = Theme.MakeLabel("Filter and view results for any student", Theme.FontSmall, Theme.TextSec);
            lblSub.Location = new Point(px, py + 36);
            this.Controls.Add(lblSub);

            // ---- Filter bar ----
            var fCard = Theme.MakeCard(940, 80);
            fCard.Location = new Point(px, py + 70);
            fCard.Paint += (s, e) => Theme.PaintCardBorder(e, fCard.Width, fCard.Height);

            AddCbF(fCard, "Class",     16,  14, 110, out _cmbClass);   _cmbClass.SelectedIndexChanged += LoadStudents;
            AddCbF(fCard, "Student",  142,  14, 210, out _cmbStudent);
            AddCbF(fCard, "Exam Type",368,  14, 145, out _cmbExamType);
            AddCbF(fCard, "Year",     529,  14,  95, out _cmbYear);

            _btnSearch = Theme.MakeButton("  Search", Theme.Accent, 115, 35);
            _btnSearch.Location = new Point(640, 24);
            _btnSearch.Click += DoSearch;
            fCard.Controls.Add(_btnSearch);

            _btnPrint = Theme.MakeButton("  Print", Theme.BgInput, 100, 35);
            _btnPrint.ForeColor = Theme.TextSec;
            _btnPrint.Location = new Point(768, 24);
            _btnPrint.Click += DoPrint;
            fCard.Controls.Add(_btnPrint);

            this.Controls.Add(fCard);

            // ---- Summary bar (hidden until search) ----
            _summaryBar = new Panel
            {
                Size = new Size(940, 50),
                Location = new Point(px, py + 168),
                BackColor = Theme.BgCard,
                Visible = false
            };
            _summaryBar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Accent, 3))
                    e.Graphics.DrawLine(pen, 0, 0, 0, _summaryBar.Height);
                Theme.PaintCardBorder(e, _summaryBar.Width, _summaryBar.Height);
            };

            _lblSummary = Theme.MakeLabel("", Theme.FontBold, Theme.TextPrim);
            _lblSummary.Location = new Point(16, 14);
            _summaryBar.Controls.Add(_lblSummary);
            this.Controls.Add(_summaryBar);

            // ---- Grid ----
            _grid = Theme.MakeGrid();
            _grid.Location = new Point(px, py + 168);
            _grid.Size = new Size(940, 370);
            this.Controls.Add(_grid);
        }

        private void AddCbF(Panel p, string label, int x, int y, int w, out ComboBox cb)
        {
            var lbl = Theme.MakeLabel(label, Theme.FontSmall, Theme.TextSec);
            lbl.Location = new Point(x, y);
            cb = Theme.MakeCombo(w);
            cb.Location = new Point(x, y + 18);
            p.Controls.AddRange(new Control[] { lbl, cb });
        }

        private void FillFilters()
        {
            _cmbClass.Items.Add("— All Classes —");
            var dt = DB.Query("SELECT DISTINCT Class FROM Students ORDER BY Class");
            foreach (DataRow r in dt.Rows) _cmbClass.Items.Add(r["Class"].ToString());
            _cmbClass.SelectedIndex = 0;

            _cmbExamType.Items.AddRange(new object[] { "— All Types —", "Annual", "Mid-Term", "Monthly Test", "Pre-Board" });
            _cmbExamType.SelectedIndex = 0;

            _cmbYear.Items.Add("— All Years —");
            for (int y = DateTime.Now.Year; y >= DateTime.Now.Year - 5; y--) _cmbYear.Items.Add(y);
            _cmbYear.SelectedIndex = 0;
        }

        private void LoadStudents(object s, EventArgs e)
        {
            _cmbStudent.Items.Clear();
            _cmbStudent.Items.Add("— All Students —");
            string cls = _cmbClass.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(cls) && !cls.StartsWith("—"))
            {
                var dt = DB.Query("SELECT Id, Name, RollNo FROM Students WHERE Class=@c ORDER BY Name",
                    new[] { new SqlParameter("@c", cls) });
                foreach (DataRow r in dt.Rows)
                    _cmbStudent.Items.Add(new CbItem($"{r["Name"]} ({r["RollNo"]})", Convert.ToInt32(r["Id"])));
            }
            _cmbStudent.SelectedIndex = 0;
        }

        private void DoSearch(object s, EventArgs e)
        {
            var sb = new StringBuilder(@"
                SELECT s.Name AS [Student], s.RollNo AS [Roll No], s.Class,
                       sub.SubjectName AS [Subject],
                       r.ObtainedMarks AS [Obtained], sub.TotalMarks AS [Total],
                       CAST(ROUND(CAST(r.ObtainedMarks AS FLOAT)/sub.TotalMarks*100,1) AS NVARCHAR)+'%' AS [Percentage],
                       r.ExamType AS [Exam Type], r.Year
                FROM Results r
                JOIN Students s   ON r.StudentId = s.Id
                JOIN Subjects sub ON r.SubjectId = sub.Id
                WHERE 1=1");

            var parms = new System.Collections.Generic.List<SqlParameter>();

            string cls = _cmbClass.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(cls) && !cls.StartsWith("—"))
            { sb.Append(" AND s.Class=@c"); parms.Add(new SqlParameter("@c", cls)); }

            if (_cmbStudent.SelectedItem is CbItem si)
            { sb.Append(" AND r.StudentId=@sid"); parms.Add(new SqlParameter("@sid", si.Id)); }

            string et = _cmbExamType.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(et) && !et.StartsWith("—"))
            { sb.Append(" AND r.ExamType=@et"); parms.Add(new SqlParameter("@et", et)); }

            string yr = _cmbYear.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(yr) && !yr.StartsWith("—"))
            { sb.Append(" AND r.Year=@y"); parms.Add(new SqlParameter("@y", Convert.ToInt32(yr))); }

            sb.Append(" ORDER BY s.Name, sub.SubjectName");

            var dt = DB.Query(sb.ToString(), parms.ToArray());
            _grid.DataSource = dt;

            // Show summary if a single student was selected
            if (_cmbStudent.SelectedItem is CbItem && dt.Rows.Count > 0)
            {
                double totObt = 0, totMax = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totObt += Convert.ToDouble(row["Obtained"]);
                    totMax += Convert.ToDouble(row["Total"]);
                }
                double pct   = totMax > 0 ? totObt / totMax * 100 : 0;
                string grade = Grades.GetGrade(pct);
                bool   pass  = Grades.IsPassing(pct);

                _lblSummary.Text = $"Total: {totObt}/{totMax}   ·   {pct:F1}%   ·   Grade: {grade}   ·   {Grades.GetRemarks(pct)}   ·   {(pass ? "✔ PASS" : "✘ FAIL")}";
                _lblSummary.ForeColor = pass ? Theme.Accent : Theme.AccentRed;
                _summaryBar.Visible = true;
                _grid.Location = new Point(_grid.Left, _summaryBar.Bottom + 8);
            }
            else
            {
                _summaryBar.Visible = false;
                _grid.Location = new Point(_grid.Left, 28 + 70 + 168);
            }
        }

        private void DoPrint(object s, EventArgs e)
        {
            if (_grid.Rows.Count == 0) { MessageBox.Show("No results to print."); return; }
            var pd = new PrintDocument();
            pd.PrintPage += (_, ev) =>
            {
                var g = ev.Graphics;
                float y = 40;
                g.DrawString("AL-Hadeed School", new Font("Segoe UI", 18, FontStyle.Bold), Brushes.DarkSlateBlue, 180, y); y += 30;
                g.DrawString("Student Result Report", new Font("Segoe UI", 12), Brushes.Gray, 240, y); y += 22;
                g.DrawLine(Pens.DarkSlateBlue, 40, y, 760, y); y += 10;

                string[] hdr = { "Student", "Roll", "Subject", "Obtained", "Total", "%", "Grade" };
                int[]    wid = { 170, 60, 160, 80, 60, 70, 60 };
                int x = 40;
                foreach (var (h, w) in Zip(hdr, wid))
                { g.DrawString(h, new Font("Segoe UI", 9, FontStyle.Bold), Brushes.DarkSlateBlue, x, y); x += w; }
                y += 18;

                foreach (DataGridViewRow row in _grid.Rows)
                {
                    string obtStr = row.Cells["Obtained"].Value?.ToString() ?? "0";
                    double obt = double.TryParse(obtStr, out double o) ? o : 0;
                    string totStr = row.Cells["Total"].Value?.ToString() ?? "100";
                    double tot = double.TryParse(totStr, out double t) ? t : 100;
                    double pct = tot > 0 ? obt / tot * 100 : 0;

                    string[] vals = {
                        row.Cells["Student"].Value?.ToString(),
                        row.Cells["Roll No"].Value?.ToString(),
                        row.Cells["Subject"].Value?.ToString(),
                        obtStr, totStr,
                        $"{pct:F1}%",
                        Grades.GetGrade(pct)
                    };
                    x = 40;
                    foreach (var (v, w) in Zip(vals, wid))
                    { g.DrawString(v ?? "", new Font("Segoe UI", 8), Brushes.Black, x, y); x += w; }
                    y += 16;
                }

                if (_summaryBar.Visible)
                {
                    y += 10;
                    g.DrawLine(Pens.DarkSlateBlue, 40, y, 760, y); y += 8;
                    g.DrawString(_lblSummary.Text, new Font("Segoe UI", 10, FontStyle.Bold), Brushes.DarkSlateBlue, 40, y);
                }
            };
            new PrintPreviewDialog { Document = pd, Width = 900, Height = 720 }.ShowDialog();
        }

        private System.Collections.Generic.IEnumerable<(T1, T2)> Zip<T1, T2>(T1[] a, T2[] b)
        {
            for (int i = 0; i < Math.Min(a.Length, b.Length); i++) yield return (a[i], b[i]);
        }
    }
}
