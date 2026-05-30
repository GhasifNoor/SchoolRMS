using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SchoolRMS.Database;
using SchoolRMS.Models;

namespace SchoolRMS.Forms
{
    public class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            this.BackColor = Theme.BgMain;
            Build();
        }

        private void Build()
        {
            int px = 28, py = 28;

            var lblGreet = Theme.MakeLabel($"Good {GetTime()}, {Session.Username}!", Theme.FontTitle);
            lblGreet.Location = new Point(px, py);
            this.Controls.Add(lblGreet);

            var lblDate = Theme.MakeLabel(DateTime.Now.ToString("dddd, MMMM dd, yyyy"), Theme.FontBody, Theme.TextSec);
            lblDate.Location = new Point(px, py + 38);
            this.Controls.Add(lblDate);

            if (Session.Role == "Student")
            {
                var lbl = Theme.MakeLabel("Navigate to  My Result  from the left menu to view your results.", Theme.FontBody, Theme.TextSec);
                lbl.Location = new Point(px, py + 100);
                this.Controls.Add(lbl);
                return;
            }

            // Stat cards
            int students = Count("SELECT COUNT(*) FROM Students");
            int subjects  = Count("SELECT COUNT(*) FROM Subjects");
            int results   = Count("SELECT COUNT(*) FROM Results");
            int users     = Count("SELECT COUNT(*) FROM Users");

            int cx = px, cy = py + 80;
            AddCard("Total Students", students.ToString(), "👤", Theme.Accent,        cx,       cy);
            AddCard("Total Subjects",  subjects.ToString(),  "📖", Color.FromArgb(99, 179, 237),  cx+210,  cy);
            AddCard("Marks Entered",  results.ToString(),   "✏",  Color.FromArgb(167,139,250),    cx+420,  cy);
            AddCard("System Users",   users.ToString(),     "⚙",  Theme.AccentAmb,    cx+630,  cy);

            // Recent activity grid
            var lblRecent = Theme.MakeLabel("Recent Results", Theme.FontSub);
            lblRecent.Location = new Point(px, cy + 148);
            this.Controls.Add(lblRecent);

            var grid = Theme.MakeGrid();
            grid.Location = new Point(px, cy + 178);
            grid.Size = new Size(940, 300);
            grid.DataSource = DB.Query(@"
                SELECT TOP 15
                    s.Name  AS [Student],
                    s.RollNo AS [Roll No],
                    sub.SubjectName AS [Subject],
                    r.ObtainedMarks AS [Marks],
                    sub.TotalMarks  AS [Total],
                    r.ExamType,
                    r.Year
                FROM Results r
                JOIN Students s  ON r.StudentId = s.Id
                JOIN Subjects sub ON r.SubjectId = sub.Id
                ORDER BY r.Id DESC");
            this.Controls.Add(grid);
        }

        private void AddCard(string title, string value, string icon, Color accent, int x, int y)
        {
            var card = new Panel
            {
                Size = new Size(190, 128),
                Location = new Point(x, y),
                BackColor = Theme.BgCard
            };
            card.Paint += (s, e) =>
            {
                // left accent border
                using (var brush = new SolidBrush(accent))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, card.Height);
                Theme.PaintCardBorder(e, card.Width, card.Height);
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 22),
                ForeColor = accent,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(12, 12)
            };

            var lblVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Theme.TextPrim,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(12, 50)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = Theme.FontSmall,
                ForeColor = Theme.TextSec,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(14, 98)
            };

            card.Controls.AddRange(new Control[] { lblIcon, lblVal, lblTitle });
            this.Controls.Add(card);
        }

        private int Count(string sql)
        {
            var r = DB.Scalar(sql);
            return r != null ? Convert.ToInt32(r) : 0;
        }

        private string GetTime()
        {
            int h = DateTime.Now.Hour;
            if (h < 12) return "Morning";
            if (h < 17) return "Afternoon";
            return "Evening";
        }
    }
}
