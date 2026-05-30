using System;
using System.Drawing;
using System.Windows.Forms;
using SchoolRMS.Models;

namespace SchoolRMS.Forms
{
    public class MainShell : Form
    {
        private Panel _navPanel;
        private Panel _contentArea;
        private Label _lblPageTitle;
        private Button _activeBtn;

        public MainShell()
        {
            Build();
            Navigate(new DashboardPage(), "Dashboard", null);
        }

        private void Build()
        {
            this.Size = new Size(1200, 720);
            this.MinimumSize = new Size(1000, 620);
            this.Text = "AL-Hadeed School – RMS";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Theme.BgMain;

            // ---- Top header bar ----
            var header = new Panel
            {
                Size = new Size(1200, 52),
                Location = new Point(0, 0),
                BackColor = Theme.BgCard
            };
            header.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            var logo = new Label
            {
                Text = "⬡  AL-HADEED RMS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Theme.Accent,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(220, 13)
            };

            _lblPageTitle = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10),
                ForeColor = Theme.TextSec,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(430, 16)
            };

            var lblUser = new Label
            {
                Text = $"  {Session.Username}  ·  {Session.Role}",
                Font = Theme.FontSmall,
                ForeColor = Theme.TextSec,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblUser.Location = new Point(1200 - lblUser.PreferredWidth - 20, 17);
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            header.Controls.AddRange(new Control[] { logo, _lblPageTitle, lblUser });
            this.Controls.Add(header);

            // ---- Left nav panel ----
            _navPanel = new Panel
            {
                Size = new Size(200, 720),
                Location = new Point(0, 52),
                BackColor = Theme.BgSidebar
            };
            _navPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawLine(pen, _navPanel.Width - 1, 0, _navPanel.Width - 1, _navPanel.Height);
            };

            BuildNav();
            this.Controls.Add(_navPanel);

            // ---- Content area ----
            _contentArea = new Panel
            {
                Size = new Size(1000, 668),
                Location = new Point(200, 52),
                BackColor = Theme.BgMain,
                AutoScroll = true
            };
            _contentArea.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(_contentArea);
        }

        private void BuildNav()
        {
            int y = 20;
            string role = Session.Role;

            NavSection("NAVIGATION", ref y);

            NavBtn("⊞  Dashboard",   y, b => Navigate(new DashboardPage(), "Dashboard", b)); y += 46;

            if (role == "Admin" || role == "Teacher")
            {
                NavBtn("👤  Students",    y, b => Navigate(new StudentsPage(), "Students", b)); y += 46;
                NavBtn("📖  Subjects",    y, b => Navigate(new SubjectsPage(), "Subjects", b)); y += 46;
                NavBtn("✏  Enter Marks", y, b => Navigate(new EnterMarksPage(), "Enter Marks", b)); y += 46;
                NavBtn("📊  Results",    y, b => Navigate(new ResultsPage(), "Results", b)); y += 46;
            }

            if (role == "Student")
            {
                NavBtn("📋  My Result",  y, b => Navigate(new MyResultPage(), "My Result", b)); y += 46;
            }

            if (role == "Admin")
            {
                NavSection("ADMIN", ref y);
                NavBtn("⚙  Users",       y, b => Navigate(new UsersPage(), "Manage Users", b)); y += 46;
            }

            // Logout at bottom
            var btnLogout = new Button
            {
                Text = "⏻  Logout",
                Size = new Size(200, 42),
                Location = new Point(0, 600),
                BackColor = Color.Transparent,
                ForeColor = Theme.AccentRed,
                Font = Theme.FontBody,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 68, 68, 30);
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Log out?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    new LoginForm().Show();
                    this.Close();
                }
            };
            _navPanel.Controls.Add(btnLogout);
        }

        private void NavSection(string text, ref int y)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 75, 95),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(16, y)
            };
            _navPanel.Controls.Add(lbl);
            y += 22;
        }

        private void NavBtn(string text, int y, Action<Button> onClick)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(200, 42),
                Location = new Point(0, y),
                BackColor = Color.Transparent,
                ForeColor = Theme.TextSec,
                Font = Theme.FontBody,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 211, 153, 20);
            btn.Click += (s, e) => onClick(btn);
            _navPanel.Controls.Add(btn);
        }

        private void Navigate(UserControl page, string title, Button btn)
        {
            // Deactivate previous button
            if (_activeBtn != null)
            {
                _activeBtn.BackColor = Color.Transparent;
                _activeBtn.ForeColor = Theme.TextSec;
            }

            // Activate new button
            if (btn != null)
            {
                btn.BackColor = Color.FromArgb(52, 211, 153, 25);
                btn.ForeColor = Theme.Accent;
                _activeBtn = btn;
            }

            _lblPageTitle.Text = "›  " + title;

            _contentArea.Controls.Clear();
            page.Dock = DockStyle.Fill;
            _contentArea.Controls.Add(page);
        }
    }
}
