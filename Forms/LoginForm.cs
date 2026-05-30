using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SchoolRMS.Database;
using SchoolRMS.Models;

namespace SchoolRMS.Forms
{
    public class LoginForm : Form
    {
        public LoginForm()
        {
            DB.Initialize();
            Build();
        }

        private void Build()
        {
            this.Size = new Size(820, 520);
            this.Text = "AL-Hadeed School — RMS";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Theme.BgMain;

            // ---- LEFT: decorative accent strip ----
            var strip = new Panel
            {
                Size = new Size(6, 520),
                Location = new Point(0, 0),
                BackColor = Theme.Accent
            };
            this.Controls.Add(strip);

            // ---- School badge area (top-centre) ----
            var badge = new Panel
            {
                Size = new Size(820, 120),
                Location = new Point(0, 0),
                BackColor = Color.Transparent
            };

            var lblSchool = new Label
            {
                Text = "AL-HADEED SCHOOL",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Theme.Accent,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblSchool.Location = new Point((820 - lblSchool.PreferredWidth) / 2, 30);

            var lblSub = new Label
            {
                Text = "RESULT MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Theme.TextSec,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblSub.Location = new Point((820 - lblSub.PreferredWidth) / 2, 62);

            // Divider line
            var divTop = new Panel { Size = new Size(300, 1), BackColor = Theme.Border };
            divTop.Location = new Point((820 - 300) / 2, 93);

            badge.Controls.AddRange(new Control[] { lblSchool, lblSub, divTop });
            this.Controls.Add(badge);

            // ---- LOGIN CARD ----
            var card = Theme.MakeCard(380, 290);
            card.Location = new Point((820 - 380) / 2, 130);
            card.Paint += (s, e) => Theme.PaintCardBorder(e, card.Width, card.Height);

            var lblWelcome = Theme.MakeLabel("Sign In", new Font("Segoe UI", 15, FontStyle.Bold));
            lblWelcome.Location = new Point(28, 22);

            var lblHint = Theme.MakeLabel("Use your assigned credentials to continue", Theme.FontSmall, Theme.TextSec);
            lblHint.Location = new Point(28, 52);

            // Username
            var lblU = Theme.MakeLabel("USERNAME", Theme.FontSmall, Theme.TextSec);
            lblU.Location = new Point(28, 88);

            var txtUser = Theme.MakeTextBox(324);
            txtUser.Location = new Point(28, 108);
            txtUser.Text = "admin";

            // Password
            var lblP = Theme.MakeLabel("PASSWORD", Theme.FontSmall, Theme.TextSec);
            lblP.Location = new Point(28, 150);

            var txtPass = Theme.MakeTextBox(324);
            txtPass.Location = new Point(28, 170);
            txtPass.PasswordChar = '•';
            txtPass.Text = "admin123";

            // Login button
            var btnLogin = Theme.MakeButton("  LOGIN  →", Theme.Accent, 324, 42);
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.ForeColor = Theme.BgMain;
            btnLogin.Location = new Point(28, 222);

            card.Controls.AddRange(new Control[] { lblWelcome, lblHint, lblU, txtUser, lblP, txtPass, btnLogin });
            this.Controls.Add(card);

            // ---- Credentials hint at bottom ----
            var lblCreds = new Label
            {
                Text = "admin / admin123   |   teacher1 / teach123   |   student roll no / student123",
                Font = Theme.FontSmall,
                ForeColor = Theme.TextSec,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblCreds.Location = new Point((820 - lblCreds.PreferredWidth) / 2 + 20, 445);
            this.Controls.Add(lblCreds);

            var lblCopy = new Label
            {
                Text = "© 2025 AL-Hadeed School",
                Font = Theme.FontSmall,
                ForeColor = Color.FromArgb(60, 65, 80),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblCopy.Location = new Point((820 - lblCopy.PreferredWidth) / 2, 465);
            this.Controls.Add(lblCopy);

            // ---- Wire up login ----
            btnLogin.Click += (s, e) => DoLogin(txtUser.Text.Trim(), txtPass.Text.Trim());
            this.AcceptButton = btnLogin;

            this.Controls.Add(strip); // ensure strip is on top
        }

        private void DoLogin(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                ShowError("Please enter both username and password.");
                return;
            }

            try
            {
                var dt = DB.Query(
                    "SELECT * FROM Users WHERE Username=@u AND Password=@p",
                    new[] {
                        new SqlParameter("@u", user),
                        new SqlParameter("@p", pass)
                    });

                if (dt.Rows.Count == 0)
                {
                    ShowError("Incorrect username or password. Try again.");
                    return;
                }

                var row = dt.Rows[0];
                Session.UserId   = Convert.ToInt32(row["Id"]);
                Session.Username = row["Username"].ToString();
                Session.Role     = row["Role"].ToString();
                Session.StudentId = 0;

                if (Session.Role == "Student")
                {
                    var sdt = DB.Query("SELECT Id FROM Students WHERE RollNo=@r",
                        new[] { new SqlParameter("@r", user) });
                    if (sdt.Rows.Count > 0)
                        Session.StudentId = Convert.ToInt32(sdt.Rows[0]["Id"]);
                }

                this.Hide();
                var dash = new MainShell();
                dash.FormClosed += (_, __) => this.Close();
                dash.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowError(string msg)
        {
            MessageBox.Show(msg, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
