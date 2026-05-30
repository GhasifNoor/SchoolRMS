using System.Drawing;
using System.Windows.Forms;

namespace SchoolRMS
{
    /// Central place for all colors and reusable UI helpers.   
    public static class Theme
    {
        // Core palette
        public static Color BgMain     = Color.FromArgb(18, 18, 24);      // near-black background
        public static Color BgSidebar  = Color.FromArgb(24, 24, 32);      // sidebar
        public static Color BgCard     = Color.FromArgb(30, 32, 42);      // card panels
        public static Color BgInput    = Color.FromArgb(38, 40, 52);      // textbox bg
        public static Color Accent     = Color.FromArgb(52, 211, 153);    // emerald green
        public static Color AccentDark = Color.FromArgb(16, 150, 100);    // darker emerald
        public static Color AccentRed  = Color.FromArgb(239, 68, 68);     // fail/delete red
        public static Color AccentAmb  = Color.FromArgb(251, 191, 36);    // amber for warnings
        public static Color TextPrim   = Color.FromArgb(240, 240, 245);   // primary text
        public static Color TextSec    = Color.FromArgb(140, 145, 165);   // secondary text
        public static Color Border     = Color.FromArgb(50, 55, 70);      // border lines

        // Fonts
        public static Font FontTitle  = new Font("Segoe UI", 18, FontStyle.Bold);
        public static Font FontSub    = new Font("Segoe UI", 11, FontStyle.Bold);
        public static Font FontBody   = new Font("Segoe UI", 10);
        public static Font FontSmall  = new Font("Segoe UI", 8.5f);
        public static Font FontBold   = new Font("Segoe UI", 10, FontStyle.Bold);
        public static Font FontMono   = new Font("Consolas", 10);

        // ---- Factory methods ---- //

        public static Label MakeLabel(string text, Font font, Color? fg = null)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = fg ?? TextPrim,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        public static TextBox MakeTextBox(int width = 220)
        {
            return new TextBox
            {
                Size = new Size(width, 32),
                Font = FontBody,
                BackColor = BgInput,
                ForeColor = TextPrim,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public static ComboBox MakeCombo(int width = 180)
        {
            return new ComboBox
            {
                Size = new Size(width, 32),
                Font = FontBody,
                BackColor = BgInput,
                ForeColor = TextPrim,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }

        public static Button MakeButton(string text, Color? bg = null, int w = 130, int h = 38)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(w, h),
                BackColor = bg ?? Accent,
                ForeColor = bg == null ? BgMain : TextPrim,
                Font = FontBold,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Panel MakeCard(int w, int h)
        {
            return new Panel
            {
                Size = new Size(w, h),
                BackColor = BgCard
            };
        }

        public static DataGridView MakeGrid()
        {
            var g = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.FromArgb(30, 32, 42),
                ForeColor = Color.FromArgb(220, 220, 228),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = FontSmall,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(50, 55, 70),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            };

            // Header — solid green bg, white bold text — EnableHeadersVisualStyles=false is required
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(16, 150, 100);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(16, 150, 100);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            // Data rows
            g.DefaultCellStyle.BackColor = Color.FromArgb(30, 32, 42);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(220, 220, 228);
            g.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 120, 80);
            g.DefaultCellStyle.SelectionForeColor = Color.White;

            // Alternating rows
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(36, 39, 52);
            g.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(220, 220, 228);
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 120, 80);
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            return g;
        }

        /// <summary>Draws a rounded rectangle border on a panel using the Paint event.</summary>
        public static void PaintCardBorder(System.Windows.Forms.PaintEventArgs e, int w, int h)
        {
            using (var pen = new Pen(Border, 1))
                e.Graphics.DrawRectangle(pen, 0, 0, w - 1, h - 1);
        }
    }
}
