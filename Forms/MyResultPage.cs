using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using SchoolRMS.Database;
using SchoolRMS.Models;

namespace SchoolRMS.Forms
{
    public class MyResultPage : UserControl
    {
        private ComboBox _cmbExamType, _cmbYear;
        private Button _btnView, _btnPrint;
        private DataGridView _grid;
        private Panel _infoCard, _summaryCard;
        private Label _lblName, _lblRoll, _lblClass;
        private Label _lblSummaryText;

        public MyResultPage()
        {
            this.BackColor = Theme.BgMain;
            Build();
            LoadStudentInfo();
        }

        private void Build()
        {
            int px = 28, py = 24;

            var lblTitle = Theme.MakeLabel("My Result", Theme.FontTitle);
            lblTitle.Location = new Point(px, py);
            this.Controls.Add(lblTitle);

            // ---- Student info banner ----
            _infoCard = new Panel
            {
                Size = new Size(940, 70),
                Location = new Point(px, py + 48),
                BackColor = Theme.BgCard
            };
            _infoCard.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Theme.Accent))
                    e.Graphics.FillRectangle(brush, 0, 0, 5, _infoCard.Height);
                Theme.PaintCardBorder(e, _infoCard.Width, _infoCard.Height);
            };

            _lblName  = Theme.MakeLabel("Name: —", new Font("Segoe UI", 13, FontStyle.Bold));
            _lblName.Location = new Point(18, 12);

            _lblRoll  = Theme.MakeLabel("Roll No: —", Theme.FontBody, Theme.TextSec);
            _lblRoll.Location = new Point(18, 40);

            _lblClass = Theme.MakeLabel("Class: —", Theme.FontBody, Theme.TextSec);
            _lblClass.Location = new Point(200, 40);

            _infoCard.Controls.AddRange(new Control[] { _lblName, _lblRoll, _lblClass });
            this.Controls.Add(_infoCard);

            // ---- Filter row ----
            var fPanel = Theme.MakeCard(940, 65);
            fPanel.Location = new Point(px, py + 132);
            fPanel.Paint += (s, e) => Theme.PaintCardBorder(e, fPanel.Width, fPanel.Height);

            var lblEt = Theme.MakeLabel("Exam Type", Theme.FontSmall, Theme.TextSec);
            lblEt.Location = new Point(16, 10);
            _cmbExamType = Theme.MakeCombo(155);
            _cmbExamType.Location = new Point(16, 28);
            _cmbExamType.Items.AddRange(new object[] { "— All Types —", "Annual", "Mid-Term", "Monthly Test", "Pre-Board" });
            _cmbExamType.SelectedIndex = 0;

            var lblYr = Theme.MakeLabel("Year", Theme.FontSmall, Theme.TextSec);
            lblYr.Location = new Point(188, 10);
            _cmbYear = Theme.MakeCombo(100);
            _cmbYear.Location = new Point(188, 28);
            _cmbYear.Items.Add("— All —");
            for (int y = DateTime.Now.Year; y >= DateTime.Now.Year - 5; y--) _cmbYear.Items.Add(y);
            _cmbYear.SelectedIndex = 0;

            _btnView = Theme.MakeButton("  View Result", Theme.Accent, 140, 36);
            _btnView.Location = new Point(304, 15);
            _btnView.Click += ViewResult;

            _btnPrint = Theme.MakeButton("  Print", Theme.BgInput, 100, 36);
            _btnPrint.ForeColor = Theme.TextSec;
            _btnPrint.Location = new Point(454, 15);
            _btnPrint.Click += Print;

            fPanel.Controls.AddRange(new Control[] { lblEt, _cmbExamType, lblYr, _cmbYear, _btnView, _btnPrint });
            this.Controls.Add(fPanel);

            // ---- Summary card (hidden until results loaded) ----
            _summaryCard = new Panel
            {
                Size = new Size(940, 56),
                Location = new Point(px, py + 212),
                BackColor = Theme.BgCard,
                Visible = false
            };
            _summaryCard.Paint += (s, e) => Theme.PaintCardBorder(e, _summaryCard.Width, _summaryCard.Height);

            _lblSummaryText = Theme.MakeLabel("", Theme.FontBold, Theme.Accent);
            _lblSummaryText.Location = new Point(16, 16);
            _summaryCard.Controls.Add(_lblSummaryText);
            this.Controls.Add(_summaryCard);

            // ---- Grid ----
            _grid = Theme.MakeGrid();
            _grid.Location = new Point(px, py + 212);
            _grid.Size = new Size(940, 330);
            this.Controls.Add(_grid);
        }

        private void LoadStudentInfo()
        {
            if (Session.StudentId > 0)
            {
                var dt = DB.Query("SELECT * FROM Students WHERE Id=@id",
                    new[] { new SqlParameter("@id", Session.StudentId) });
                if (dt.Rows.Count > 0) FillInfo(dt.Rows[0]);
            }
            else
            {
                var dt = DB.Query("SELECT * FROM Students WHERE RollNo=@r",
                    new[] { new SqlParameter("@r", Session.Username) });
                if (dt.Rows.Count > 0)
                {
                    Session.StudentId = Convert.ToInt32(dt.Rows[0]["Id"]);
                    FillInfo(dt.Rows[0]);
                }
            }
        }

        private void FillInfo(DataRow row)
        {
            _lblName.Text  = "Name: "  + row["Name"].ToString();
            _lblRoll.Text  = "Roll No: " + row["RollNo"].ToString();
            _lblClass.Text = "Class: " + row["Class"].ToString();
        }

        private void ViewResult(object s, EventArgs e)
        {
            if (Session.StudentId <= 0) { MessageBox.Show("Your student record was not found. Contact admin."); return; }

            var sb = new System.Text.StringBuilder(@"
                SELECT sub.SubjectName AS [Subject],
                       r.ObtainedMarks AS [Obtained],
                       sub.TotalMarks  AS [Total],
                       CAST(ROUND(CAST(r.ObtainedMarks AS FLOAT)/sub.TotalMarks*100,1) AS NVARCHAR)+'%' AS [Percentage],
                       r.ExamType, r.Year
                FROM Results r
                JOIN Subjects sub ON r.SubjectId = sub.Id
                WHERE r.StudentId = @sid");

            var parms = new System.Collections.Generic.List<SqlParameter>
            {
                new SqlParameter("@sid", Session.StudentId)
            };

            string et = _cmbExamType.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(et) && !et.StartsWith("—"))
            { sb.Append(" AND r.ExamType=@et"); parms.Add(new SqlParameter("@et", et)); }

            string yr = _cmbYear.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(yr) && !yr.StartsWith("—"))
            { sb.Append(" AND r.Year=@y"); parms.Add(new SqlParameter("@y", Convert.ToInt32(yr))); }

            sb.Append(" ORDER BY sub.SubjectName");

            var dt = DB.Query(sb.ToString(), parms.ToArray());
            _grid.DataSource = dt;

            if (dt.Rows.Count > 0)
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

                _lblSummaryText.Text = $"Total Marks: {totObt}/{totMax}   ·   {pct:F1}%   ·   Grade: {grade}   ·   {Grades.GetRemarks(pct)}   ·   {(pass ? "✔ PASS" : "✘ FAIL")}";
                _lblSummaryText.ForeColor = pass ? Theme.Accent : Theme.AccentRed;
                _summaryCard.Visible = true;
                _grid.Location = new Point(_grid.Left, _summaryCard.Bottom + 8);
            }
            else
            {
                _summaryCard.Visible = false;
                MessageBox.Show("No results found for the selected filters.", "No Results");
            }
        }

        private void Print(object s, EventArgs e)
        {
            if (_grid.Rows.Count == 0) { MessageBox.Show("No results to print."); return; }
            var pd = new PrintDocument();
            pd.PrintPage += (_, ev) =>
            {
                var g = ev.Graphics;
                float y = 40;
                g.DrawString("AL-Hadeed School", new Font("Segoe UI", 18, FontStyle.Bold), Brushes.DarkSlateBlue, 190, y); y += 30;
                g.DrawString("Student Result Card", new Font("Segoe UI", 12), Brushes.Gray, 240, y); y += 22;
                g.DrawLine(Pens.DarkSlateBlue, 40, y, 760, y); y += 10;
                g.DrawString($"{_lblName.Text}     {_lblRoll.Text}     {_lblClass.Text}",
                    new Font("Segoe UI", 10), Brushes.Black, 40, y); y += 22;
                g.DrawLine(Pens.LightGray, 40, y, 760, y); y += 10;

                string[] hdr = { "Subject", "Obtained", "Total", "Percentage", "Grade" };
                int[]    wid = { 200, 90, 80, 110, 70 };
                int x = 40;
                foreach (var (h, w) in Zip(hdr, wid))
                { g.DrawString(h, new Font("Segoe UI", 10, FontStyle.Bold), Brushes.DarkSlateBlue, x, y); x += w; }
                y += 18;

                foreach (DataGridViewRow row in _grid.Rows)
                {
                    string obtS = row.Cells["Obtained"].Value?.ToString() ?? "0";
                    string totS = row.Cells["Total"].Value?.ToString() ?? "100";
                    double obt = double.TryParse(obtS, out double o) ? o : 0;
                    double tot = double.TryParse(totS, out double t) ? t : 100;
                    double pct = tot > 0 ? obt / tot * 100 : 0;
                    string[] vals = { row.Cells["Subject"].Value?.ToString(), obtS, totS, $"{pct:F1}%", Grades.GetGrade(pct) };
                    x = 40;
                    foreach (var (v, w) in Zip(vals, wid))
                    { g.DrawString(v ?? "", new Font("Segoe UI", 9), Brushes.Black, x, y); x += w; }
                    y += 16;
                }

                if (_summaryCard.Visible)
                {
                    y += 12;
                    g.DrawLine(Pens.DarkSlateBlue, 40, y, 760, y); y += 8;
                    g.DrawString(_lblSummaryText.Text, new Font("Segoe UI", 10, FontStyle.Bold), Brushes.DarkSlateBlue, 40, y);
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
