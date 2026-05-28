using ParlourManagementSystem.Data;
using ParlourManagementSystem.Helpers;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ParlourManagementSystem.Forms
{
    public class FormLogin : Form
    {
        // ── Controls ─────────────────────────────────────────────────
        private Panel    pnlCard      = null!;
        private Label    lblSysTitle  = null!;
        private Label    lblSubtitle  = null!;
        private Label    lblUsername  = null!;
        private TextBox  txtUsername  = null!;
        private Label    lblPassword  = null!;
        private TextBox  txtPassword  = null!;
        private Button   btnLogin     = null!;
        private Label    lblHint      = null!;

        public FormLogin()
        {
            BuildUI();
        }

        // ─────────────────────────────────────────────────────────────
        //  Build UI (replaces Designer.cs)
        // ─────────────────────────────────────────────────────────────
        private void BuildUI()
        {
            this.Text            = "Parlour Management System — Login";
            this.ClientSize      = new Size(500, 620);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.DoubleBuffered  = true;
            this.BackColor       = ThemeColors.SidebarBg;

            // ── Card ─────────────────────────────────────────────────
            pnlCard = new Panel
            {
                Size      = new Size(400, 400),
                Location  = new Point(50, 110),
                BackColor = Color.White,
            };
            this.Controls.Add(pnlCard);

            // ── Decorative top strip on card ─────────────────────────
            var strip = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 6,
                BackColor = ThemeColors.StatServices,   // Emerald
            };
            pnlCard.Controls.Add(strip);

            // ── Title ─────────────────────────────────────────────────
            lblSysTitle = new Label
            {
                Text      = "PARLOUR MANAGEMENT",
                Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = ThemeColors.SidebarBg,
                AutoSize  = false,
                Location  = new Point(15, 25),
                Size      = new Size(370, 38),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlCard.Controls.Add(lblSysTitle);

            var lblSysTitle2 = new Label
            {
                Text      = "SYSTEM",
                Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = ThemeColors.SidebarBg,
                AutoSize  = false,
                Location  = new Point(15, 60),
                Size      = new Size(370, 38),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlCard.Controls.Add(lblSysTitle2);

            // ── Subtitle ─────────────────────────────────────────────
            lblSubtitle = new Label
            {
                Text      = "Sign in to your account",
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = ThemeColors.TextMuted,
                AutoSize  = false,
                Location  = new Point(15, 100),
                Size      = new Size(370, 22),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlCard.Controls.Add(lblSubtitle);

            // ── Divider ───────────────────────────────────────────────
            var divider = new Panel
            {
                BackColor = ThemeColors.BorderLight,
                Location  = new Point(15, 128),
                Size      = new Size(370, 1),
            };
            pnlCard.Controls.Add(divider);

            // ── Username ──────────────────────────────────────────────
            lblUsername = FormHelper.MakeLabel("Username", 25, 142);
            pnlCard.Controls.Add(lblUsername);

            txtUsername = FormHelper.MakeTextBox(25, 165, 350);
            pnlCard.Controls.Add(txtUsername);

            // ── Password ──────────────────────────────────────────────
            lblPassword = FormHelper.MakeLabel("Password", 25, 213);
            pnlCard.Controls.Add(lblPassword);

            txtPassword = FormHelper.MakeTextBox(25, 236, 350);
            txtPassword.PasswordChar = '●';
            pnlCard.Controls.Add(txtPassword);

            // ── Login button ──────────────────────────────────────────
            btnLogin = FormHelper.MakeButton("  LOGIN", ThemeColors.BtnAdd, 25, 290, 350, 48);
            btnLogin.Font   = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;
            pnlCard.Controls.Add(btnLogin);

            // ── Hint ──────────────────────────────────────────────────
            lblHint = new Label
            {
                Text      = "Default credentials:  admin  /  admin",
                Font      = new Font("Segoe UI", 8f),
                ForeColor = ThemeColors.TextMuted,
                AutoSize  = false,
                Location  = new Point(15, 355),
                Size      = new Size(370, 30),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlCard.Controls.Add(lblHint);

            // ── Decorative text below card ────────────────────────────
            var lblBrand = new Label
            {
                Text      = "Beauty & Wellness Management",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = ThemeColors.SidebarSubText,
                AutoSize  = false,
                Location  = new Point(50, 525),
                Size      = new Size(400, 30),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            this.Controls.Add(lblBrand);

            // Enter key triggers login
            this.AcceptButton = btnLogin;
        }

        // ─────────────────────────────────────────────────────────────
        //  Paint gradient background
        // ─────────────────────────────────────────────────────────────
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var br = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(49,  46, 129),   // Deep Indigo
                Color.FromArgb(79,  70, 229),   // Indigo Blue
                LinearGradientMode.ForwardDiagonal);
            e.Graphics.FillRectangle(br, ClientRectangle);
        }

        // ─────────────────────────────────────────────────────────────
        //  Login handler  –  authenticated against Oracle APP_USERS
        // ─────────────────────────────────────────────────────────────
        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter both username and password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var count = OracleDbHelper.ExecuteScalar(
                    OracleDbHelper.Queries.AuthenticateUser,
                    ("u", user), ("p", pass));

                if (Convert.ToInt32(count) > 0)
                {
                    new FormDashboard(user.ToUpper()).Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid credentials.\n\nCheck your username and password.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection failed.\n\n" +
                    "Make sure Oracle XE is running and setup_oracle.sql has been executed.\n\n" +
                    "Error: " + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}
