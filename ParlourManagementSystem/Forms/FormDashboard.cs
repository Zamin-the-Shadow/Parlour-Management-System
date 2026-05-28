using ParlourManagementSystem.Data;
using ParlourManagementSystem.Helpers;
using System.Data;

namespace ParlourManagementSystem.Forms
{
    public class FormDashboard : Form
    {
        private readonly string _username;
        private System.Windows.Forms.Timer _clock = null!;

        // ── Sidebar controls ─────────────────────────────────────────
        private Panel  pnlSidebar   = null!;
        private Button btnCustomers = null!, btnServices = null!;
        private Button btnAppts     = null!, btnBilling  = null!;
        private Button btnReports   = null!;
        private Button _activeBtn   = null!;

        // ── Header controls ──────────────────────────────────────────
        private Label  lblWelcome   = null!;
        private Label  lblDateTime  = null!;

        // ── Stat labels ──────────────────────────────────────────────
        private Label  lblCustCount  = null!;
        private Label  lblApptCount  = null!;
        private Label  lblSvcCount   = null!;
        private Label  lblRevValue   = null!;

        // ── Grid ─────────────────────────────────────────────────────
        private DataGridView dgvToday      = null!;
        private ListBox      lstActivity   = null!;

        public FormDashboard(string username)
        {
            _username = username;
            BuildUI();
            StartClock();
            LoadDashboard();
        }

        // ═════════════════════════════════════════════════════════════
        //  UI CONSTRUCTION
        // ═════════════════════════════════════════════════════════════
        private void BuildUI()
        {
            this.Text            = "Parlour Management System — Dashboard";
            this.ClientSize      = new Size(1280, 720);
            this.MinimumSize     = new Size(1100, 680);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.WindowState     = FormWindowState.Maximized;
            this.DoubleBuffered  = true;
            this.BackColor       = ThemeColors.FormBg;

            // ── Sidebar ───────────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 188,
                BackColor = ThemeColors.SidebarBg,
            };
            this.Controls.Add(pnlSidebar);

            // Logo strip
            var pnlLogo = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 140,
                BackColor = Color.FromArgb(37, 34, 104),
            };
            pnlSidebar.Controls.Add(pnlLogo);

            var picLogo = new PictureBox
            {
                Image     = Image.FromFile(System.IO.Path.Combine(Application.StartupPath, "Resources", "logo.png")),
                SizeMode  = PictureBoxSizeMode.Zoom,
                Dock      = DockStyle.Fill,
                Padding   = new Padding(10),
            };
            pnlLogo.Controls.Add(picLogo);

            // Nav buttons
            int navY = 148;
            btnCustomers = MakeNavBtn("👥  Customers",   navY);       navY += 54;
            btnServices  = MakeNavBtn("✨  Services",    navY);       navY += 54;
            btnAppts     = MakeNavBtn("📅  Appointments", navY);      navY += 54;
            btnBilling   = MakeNavBtn("💳  Billing",     navY);       navY += 54;
            btnReports   = MakeNavBtn("📊  Reports",     navY);

            btnCustomers.Click += (_, __) => { SetActive(btnCustomers); new FormCustomer().ShowDialog(); LoadDashboard(); };
            btnServices.Click  += (_, __) => { SetActive(btnServices);  new FormServices().ShowDialog();  LoadDashboard(); };
            btnAppts.Click     += (_, __) => { SetActive(btnAppts);     new FormAppointments().ShowDialog(); LoadDashboard(); };
            btnBilling.Click   += (_, __) => { SetActive(btnBilling);   new FormBilling().ShowDialog();   LoadDashboard(); };
            btnReports.Click   += (_, __) => { SetActive(btnReports);   new FormReports().ShowDialog(); };

            // ── Main column (right of sidebar) ───────────────────────
            var pnlRight = new Panel { Dock = DockStyle.Fill };
            this.Controls.Add(pnlRight);
            pnlRight.BringToFront();

            // ── Header ────────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 85,
                BackColor = ThemeColors.SidebarBg,
                Padding   = new Padding(20, 0, 20, 0),
            };
            pnlRight.Controls.Add(pnlHeader);

            var lblTitle = new Label
            {
                Text      = "PARLOUR MANAGEMENT SYSTEM",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = false,
                Location  = new Point(20, 12),
                Size      = new Size(500, 60),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            pnlHeader.Controls.Add(lblTitle);

            lblWelcome = new Label
            {
                Text      = $"WELCOME, {_username}",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = ThemeColors.SidebarSubText,
                AutoSize  = false,
                Location  = new Point(540, 14),
                Size      = new Size(340, 22),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlHeader.Controls.Add(lblWelcome);

            lblDateTime = new Label
            {
                Font      = new Font("Segoe UI", 8f),
                ForeColor = ThemeColors.SidebarSubText,
                AutoSize  = false,
                Location  = new Point(540, 38),
                Size      = new Size(340, 20),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlHeader.Controls.Add(lblDateTime);

            var btnLogout = FormHelper.MakeButton("Logout", ThemeColors.BtnLogout,
                                                  0, 24, 90, 36);
            btnLogout.Anchor   = AnchorStyles.Right | AnchorStyles.Top;
            btnLogout.Location = new Point(pnlHeader.Width - 110, 25);
            btnLogout.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Click   += BtnLogout_Click;
            pnlHeader.Controls.Add(btnLogout);

            pnlHeader.Resize += (_, __) =>
                btnLogout.Location = new Point(pnlHeader.Width - 110, 25);

            // ── Scrollable main body ──────────────────────────────────
            var pnlMain = new Panel
            {
                Dock        = DockStyle.Fill,
                BackColor   = ThemeColors.FormBg,
                Padding     = new Padding(22),
                AutoScroll  = true,
            };
            pnlRight.Controls.Add(pnlMain);
            pnlMain.BringToFront();

            // ── Quick Stats heading ───────────────────────────────────
            var lblStats = new Label
            {
                Text      = "Quick Stats",
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = ThemeColors.LabelColor,
                AutoSize  = true,
                Location  = new Point(22, 18),
            };
            pnlMain.Controls.Add(lblStats);

            // ── 4 Stat Cards ──────────────────────────────────────────
            int cardY = 52, cardW = 220, cardH = 108, gap = 18;

            lblCustCount = BuildStatCard(pnlMain, "👥  Total Customers",    "...",    ThemeColors.StatCustomers, 22,                         cardY, cardW, cardH);
            lblApptCount = BuildStatCard(pnlMain, "📅  Total Appointments", "...",    ThemeColors.StatAppts,     22 + (cardW + gap),          cardY, cardW, cardH);
            lblSvcCount  = BuildStatCard(pnlMain, "✨  Total Services",     "...",    ThemeColors.StatServices,  22 + (cardW + gap) * 2,      cardY, cardW, cardH);
            lblRevValue  = BuildStatCard(pnlMain, "💰  Total Revenue",      "...",    ThemeColors.StatRevenue,   22 + (cardW + gap) * 3,      cardY, cardW, cardH);

            // ── Section: Today's Appointments ────────────────────────
            int rowY = cardY + cardH + 28;
            var lblToday = new Label
            {
                Text      = "Today's Appointments",
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = ThemeColors.LabelColor,
                AutoSize  = true,
                Location  = new Point(22, rowY),
            };
            pnlMain.Controls.Add(lblToday);

            dgvToday = new DataGridView
            {
                Location           = new Point(22, rowY + 32),
                Size               = new Size(710, 290),
                Anchor             = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom,
            };
            FormHelper.StyleGrid(dgvToday);
            pnlMain.Controls.Add(dgvToday);

            // ── Quick Actions ─────────────────────────────────────────
            int qaX = 22 + 710 + 20;
            var pnlQA = new Panel
            {
                Location  = new Point(qaX, rowY),
                Size      = new Size(310, 195),
                BackColor = Color.White,
                Anchor    = AnchorStyles.Top | AnchorStyles.Right,
            };
            pnlMain.Controls.Add(pnlQA);

            var lblQA = new Label
            {
                Text      = "Quick Actions",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = ThemeColors.LabelColor,
                AutoSize  = true,
                Location  = new Point(12, 12),
            };
            pnlQA.Controls.Add(lblQA);

            int qaBtnY = 42;
            var qaAdd  = FormHelper.MakeButton("👥  Add Customer",     ThemeColors.BtnAdd,      12, qaBtnY, 286, 38); qaBtnY += 46;
            var qaAppt = FormHelper.MakeButton("📅  Book Appointment", ThemeColors.BtnUpdate,   12, qaBtnY, 286, 38); qaBtnY += 46;
            var qaBill = FormHelper.MakeButton("💳  Generate Bill",    ThemeColors.StatRevenue, 12, qaBtnY, 286, 38);

            qaAdd.Click  += (_, __) => { new FormCustomer().ShowDialog();     LoadDashboard(); };
            qaAppt.Click += (_, __) => { new FormAppointments().ShowDialog(); LoadDashboard(); };
            qaBill.Click += (_, __) => { new FormBilling().ShowDialog();      LoadDashboard(); };

            pnlQA.Controls.AddRange(new Control[] { qaAdd, qaAppt, qaBill });

            // ── Recent Activity ───────────────────────────────────────
            var pnlRA = new Panel
            {
                Location  = new Point(qaX, rowY + 205),
                Size      = new Size(310, 120),
                BackColor = Color.White,
                Anchor    = AnchorStyles.Top | AnchorStyles.Right,
            };
            pnlMain.Controls.Add(pnlRA);

            var lblRA = new Label
            {
                Text      = "Recent Activity",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = ThemeColors.LabelColor,
                AutoSize  = true,
                Location  = new Point(12, 12),
            };
            pnlRA.Controls.Add(lblRA);

            lstActivity = new ListBox
            {
                Location    = new Point(10, 38),
                Size        = new Size(290, 72),
                BorderStyle = BorderStyle.None,
                Font        = new Font("Segoe UI", 8.5f),
                ForeColor   = ThemeColors.SidebarBg,
                BackColor   = ThemeColors.CardAlt,
            };
            lstActivity.Items.AddRange(new object[]
            {
                "✓ System started",
                "✓ Login: " + _username,
            });
            pnlRA.Controls.Add(lstActivity);
        }

        // ─────────────────────────────────────────────────────────────
        //  Sidebar nav button factory
        // ─────────────────────────────────────────────────────────────
        private Button MakeNavBtn(string text, int y)
        {
            var btn = new Button
            {
                Text      = text,
                Font      = FormHelper.FontNavBtn,
                ForeColor = ThemeColors.SidebarSubText,
                BackColor = ThemeColors.SidebarBg,
                Location  = new Point(0, y),
                Size      = new Size(188, 50),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(18, 0, 0, 0),
                Cursor    = Cursors.Hand,
                TabStop   = false,
            };
            btn.FlatAppearance.BorderSize            = 0;
            btn.FlatAppearance.MouseOverBackColor    = ThemeColors.SidebarHover;
            pnlSidebar.Controls.Add(btn);
            return btn;
        }

        // ─────────────────────────────────────────────────────────────
        //  Active nav highlight
        // ─────────────────────────────────────────────────────────────
        private void SetActive(Button btn)
        {
            if (_activeBtn != null)
                _activeBtn.BackColor = ThemeColors.SidebarBg;
            _activeBtn           = btn;
            btn.BackColor        = ThemeColors.SidebarActive;
        }

        // ─────────────────────────────────────────────────────────────
        //  Stat card builder (returns the value Label)
        // ─────────────────────────────────────────────────────────────
        private Label BuildStatCard(Panel parent, string title, string value,
                                    Color color, int x, int y, int w, int h)
        {
            var card = new Panel
            {
                BackColor = color,
                Location  = new Point(x, y),
                Size      = new Size(w, h),
            };
            parent.Controls.Add(card);

            var lblT = new Label
            {
                Text      = title,
                Font      = FormHelper.FontStatLbl,
                ForeColor = Color.FromArgb(240, 240, 255),
                AutoSize  = false,
                Location  = new Point(12, 12),
                Size      = new Size(w - 24, 24),
            };
            card.Controls.Add(lblT);

            var lblV = new Label
            {
                Text      = value,
                Font      = new Font("Segoe UI", 24f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = false,
                Location  = new Point(12, 42),
                Size      = new Size(w - 24, 54),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            card.Controls.Add(lblV);
            return lblV;
        }

        // ═════════════════════════════════════════════════════════════
        //  DATA LOADING  –  all from Oracle
        // ═════════════════════════════════════════════════════════════
        private void LoadDashboard()
        {
            LoadStats();
            LoadTodayAppointments();
        }

        private void LoadStats()
        {
            try
            {
                lblCustCount.Text = OracleDbHelper.ExecuteScalar(
                    OracleDbHelper.Queries.CountCustomers)?.ToString() ?? "0";

                lblApptCount.Text = OracleDbHelper.ExecuteScalar(
                    OracleDbHelper.Queries.CountAppointments)?.ToString() ?? "0";

                lblSvcCount.Text = OracleDbHelper.ExecuteScalar(
                    OracleDbHelper.Queries.CountServices)?.ToString() ?? "0";

                var rev = OracleDbHelper.ExecuteScalar(OracleDbHelper.Queries.GetTotalRevenue);
                lblRevValue.Text = $"Rs.{Convert.ToDecimal(rev):N0}";

                lstActivity.Items.Add("✓ Stats refreshed " + DateTime.Now.ToString("hh:mm tt"));
            }
            catch (Exception ex)
            {
                lblCustCount.Text = "DB Err";
                lblApptCount.Text = "DB Err";
                lblSvcCount.Text  = "DB Err";
                lblRevValue.Text  = "DB Err";
                lstActivity.Items.Add("✗ DB error: " + ex.Message[..Math.Min(40, ex.Message.Length)]);
            }
        }

        private void LoadTodayAppointments()
        {
            try
            {
                dgvToday.DataSource = OracleDbHelper.ExecuteQuery(
                    OracleDbHelper.Queries.GetTodayAppointments);
            }
            catch
            {
                // silently ignore – stats block already shows error
            }
        }

        // ═════════════════════════════════════════════════════════════
        //  CLOCK
        // ═════════════════════════════════════════════════════════════
        private void StartClock()
        {
            _clock          = new System.Windows.Forms.Timer { Interval = 1000 };
            _clock.Tick    += (_, __) => Tick();
            _clock.Start();
            Tick();
        }

        private void Tick() =>
            lblDateTime.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  hh:mm:ss tt").ToUpper();

        // ═════════════════════════════════════════════════════════════
        //  LOGOUT
        // ═════════════════════════════════════════════════════════════
        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _clock.Stop();
                new FormLogin().Show();
                this.Close();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _clock?.Stop();
            base.OnFormClosed(e);
        }
    }
}
