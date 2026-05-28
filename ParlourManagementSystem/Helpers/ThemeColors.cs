using System.Drawing;
using System.Windows.Forms;

namespace ParlourManagementSystem.Helpers
{
    /// <summary>
    /// Elegant Indigo &amp; Emerald color theme for the Parlour Management System.
    /// Replace the original pink scheme with a modern, premium palette.
    /// </summary>
    public static class ThemeColors
    {
        // ── Sidebar / Header ──────────────────────────────────────────
        public static readonly Color SidebarBg      = Color.FromArgb(49, 46, 129);   // Deep Indigo
        public static readonly Color SidebarHover   = Color.FromArgb(67, 56, 202);   // Indigo
        public static readonly Color SidebarActive  = Color.FromArgb(99, 102, 241);  // Bright Indigo
        public static readonly Color SidebarText    = Color.White;
        public static readonly Color SidebarSubText = Color.FromArgb(196, 181, 253); // Lavender

        // ── Backgrounds ──────────────────────────────────────────────
        public static readonly Color FormBg         = Color.FromArgb(238, 242, 255); // Light Lavender
        public static readonly Color CardBg         = Color.White;
        public static readonly Color CardAlt        = Color.FromArgb(245, 243, 255); // Pale Purple
        public static readonly Color InputBg        = Color.White;

        // ── Labels / Text ────────────────────────────────────────────
        public static readonly Color LabelColor     = Color.FromArgb(55, 48, 163);  // Dark Indigo
        public static readonly Color TextDark       = Color.FromArgb(30, 27, 75);   // Near-black Indigo
        public static readonly Color TextMuted      = Color.FromArgb(107, 114, 128);

        // ── Buttons ───────────────────────────────────────────────────
        public static readonly Color BtnAdd         = Color.FromArgb(5,   150, 105); // Emerald
        public static readonly Color BtnUpdate      = Color.FromArgb(79,  70,  229); // Indigo Blue
        public static readonly Color BtnDelete      = Color.FromArgb(225, 29,  72);  // Rose Red
        public static readonly Color BtnClear       = Color.FromArgb(217, 119, 6);   // Amber
        public static readonly Color BtnBack        = Color.FromArgb(107, 114, 128); // Slate
        public static readonly Color BtnLogout      = Color.FromArgb(225, 29,  72);  // Rose Red
        public static readonly Color BtnText        = Color.White;

        // ── Stat Cards ───────────────────────────────────────────────
        public static readonly Color StatCustomers  = Color.FromArgb(99,  102, 241); // Indigo
        public static readonly Color StatAppts      = Color.FromArgb(236, 72,  153); // Pink
        public static readonly Color StatServices   = Color.FromArgb(16,  185, 129); // Emerald
        public static readonly Color StatRevenue    = Color.FromArgb(245, 158, 11);  // Amber

        // ── DataGrid ─────────────────────────────────────────────────
        public static readonly Color GridHeader     = Color.FromArgb(49, 46, 129);   // Deep Indigo
        public static readonly Color GridHeaderText = Color.White;
        public static readonly Color GridAltRow     = Color.FromArgb(237, 233, 254); // Pale Purple
        public static readonly Color GridSelection  = Color.FromArgb(99, 102, 241);  // Indigo

        // ── Borders ──────────────────────────────────────────────────
        public static readonly Color BorderLight    = Color.FromArgb(224, 231, 255); // Light Indigo border
    }

    /// <summary>
    /// Shared factory helpers so every form looks identical with zero duplication.
    /// </summary>
    public static class FormHelper
    {
        // ── Fonts ────────────────────────────────────────────────────
        public static readonly Font FontTitle    = new("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font FontSub      = new("Segoe UI", 9.5f);
        public static readonly Font FontLabel    = new("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontInput    = new("Segoe UI", 10.5f);
        public static readonly Font FontBtn      = new("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontNavBtn   = new("Segoe UI", 10f,  FontStyle.Bold);
        public static readonly Font FontStat     = new("Segoe UI", 26f,  FontStyle.Bold);
        public static readonly Font FontStatLbl  = new("Segoe UI", 9.5f, FontStyle.Bold);

        // ─────────────────────────────────────────────────────────────
        // Create a styled action button
        // ─────────────────────────────────────────────────────────────
        public static Button MakeButton(string text, Color back,
                                        int x, int y, int w = 155, int h = 42)
        {
            var btn = new Button
            {
                Text      = text,
                BackColor = back,
                ForeColor = Color.White,
                Font      = FontBtn,
                Location  = new Point(x, y),
                Size      = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                TabStop   = false,
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor  = Lighten(back, 25);
            btn.FlatAppearance.MouseDownBackColor  = Darken(back, 20);
            return btn;
        }

        // ─────────────────────────────────────────────────────────────
        // Create a field label
        // ─────────────────────────────────────────────────────────────
        public static Label MakeLabel(string text, int x, int y, Color? color = null)
        {
            return new Label
            {
                Text      = text,
                AutoSize  = true,
                Font      = FontLabel,
                ForeColor = color ?? ThemeColors.LabelColor,
                Location  = new Point(x, y),
            };
        }

        // ─────────────────────────────────────────────────────────────
        // Create a standard input TextBox
        // ─────────────────────────────────────────────────────────────
        public static TextBox MakeTextBox(int x, int y, int w = 280, int h = 34)
        {
            return new TextBox
            {
                Location    = new Point(x, y),
                Size        = new Size(w, h),
                Font        = FontInput,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = ThemeColors.InputBg,
            };
        }

        // ─────────────────────────────────────────────────────────────
        // Create a standard ComboBox
        // ─────────────────────────────────────────────────────────────
        public static ComboBox MakeComboBox(int x, int y, int w = 280)
        {
            return new ComboBox
            {
                Location      = new Point(x, y),
                Size          = new Size(w, 34),
                Font          = FontInput,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor     = ThemeColors.InputBg,
            };
        }

        // ─────────────────────────────────────────────────────────────
        // Create a DateTimePicker
        // ─────────────────────────────────────────────────────────────
        public static DateTimePicker MakeDatePicker(int x, int y, int w = 280)
        {
            return new DateTimePicker
            {
                Location  = new Point(x, y),
                Size      = new Size(w, 34),
                Font      = FontInput,
                Format    = DateTimePickerFormat.Short,
                CalendarMonthBackground = ThemeColors.FormBg,
            };
        }

        // ─────────────────────────────────────────────────────────────
        // Apply the standard DataGridView styling
        // ─────────────────────────────────────────────────────────────
        public static void StyleGrid(DataGridView dgv)
        {
            // ── Layout / behaviour ────────────────────────────────────
            dgv.BackgroundColor        = Color.White;
            dgv.BorderStyle            = BorderStyle.None;
            dgv.RowHeadersVisible      = false;
            dgv.SelectionMode          = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly               = true;
            dgv.AllowUserToAddRows     = false;
            dgv.AutoSizeColumnsMode    = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ScrollBars             = ScrollBars.Both;

            // Only horizontal lines between rows (matches right-image look)
            dgv.CellBorderStyle        = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor              = Color.FromArgb(220, 220, 240);

            // Taller default row height
            dgv.RowTemplate.Height     = 36;
            dgv.RowTemplate.MinimumHeight = 36;

            // ── Column headers ────────────────────────────────────────
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight    = 44;

            dgv.ColumnHeadersDefaultCellStyle.BackColor   = ThemeColors.GridHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor   = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font        = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment   = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Padding     = new Padding(8, 0, 8, 0);

            // ── Normal rows ───────────────────────────────────────────
            dgv.DefaultCellStyle.BackColor         = Color.White;
            dgv.DefaultCellStyle.ForeColor         = ThemeColors.TextDark;
            dgv.DefaultCellStyle.Font              = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.Padding           = new Padding(8, 4, 8, 4);
            dgv.DefaultCellStyle.SelectionBackColor = ThemeColors.GridSelection;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            // ── Alternating rows ──────────────────────────────────────
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 243, 255);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = ThemeColors.TextDark;
        }

        // ─────────────────────────────────────────────────────────────
        // Build a colored header panel (top of every child form)
        // ─────────────────────────────────────────────────────────────
        public static Panel MakeHeaderPanel(string title, int formWidth)
        {
            var pnl = new Panel
            {
                BackColor = ThemeColors.SidebarBg,
                Dock      = DockStyle.Top,
                Height    = 85,
            };

            var lbl = new Label
            {
                Text      = title,
                Font      = FontTitle,
                ForeColor = Color.White,
                AutoSize  = false,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            pnl.Controls.Add(lbl);
            return pnl;
        }

        // ─────────────────────────────────────────────────────────────
        // Colour helpers
        // ─────────────────────────────────────────────────────────────
        public static Color Lighten(Color c, int amt) =>
            Color.FromArgb(Math.Min(255, c.R + amt),
                           Math.Min(255, c.G + amt),
                           Math.Min(255, c.B + amt));

        public static Color Darken(Color c, int amt) =>
            Color.FromArgb(Math.Max(0, c.R - amt),
                           Math.Max(0, c.G - amt),
                           Math.Max(0, c.B - amt));
    }
}
