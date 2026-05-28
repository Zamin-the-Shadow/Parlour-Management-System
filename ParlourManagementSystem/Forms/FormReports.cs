using ParlourManagementSystem.Data;
using ParlourManagementSystem.Helpers;
using System.Data;

namespace ParlourManagementSystem.Forms
{
    public class FormReports : Form
    {
        private Label        lblTotalRevenue = null!;
        private Button       btnRefresh      = null!;
        private Button       btnBack         = null!;
        private DataGridView dgvData         = null!;

        public FormReports()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text            = "Reports — Parlour Management System";
            this.ClientSize      = new Size(900, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.DoubleBuffered  = true;
            this.BackColor       = ThemeColors.FormBg;

            this.Controls.Add(FormHelper.MakeHeaderPanel("REPORTS", this.Width));

            var pnlContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = ThemeColors.FormBg,
                Padding   = new Padding(30, 22, 30, 18),
            };
            this.Controls.Add(pnlContent);
            pnlContent.BringToFront();

            // ── Revenue section ───────────────────────────────────────
            var pnlRevenue = new Panel
            {
                Location  = new Point(250, 65),
                Size      = new Size(400, 220),
                BackColor = Color.White,
            };
            pnlContent.Controls.Add(pnlRevenue);

            var lblTitle = new Label
            {
                Text      = "Total Revenue :",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = ThemeColors.LabelColor,
                AutoSize  = false,
                Location  = new Point(0, 30),
                Size      = new Size(400, 30),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlRevenue.Controls.Add(lblTitle);

            lblTotalRevenue = new Label
            {
                Text      = "Loading...",
                Font      = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = ThemeColors.StatRevenue,
                AutoSize  = false,
                Location  = new Point(0, 65),
                Size      = new Size(400, 60),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlRevenue.Controls.Add(lblTotalRevenue);

            btnRefresh = FormHelper.MakeButton("🔄  Refresh", ThemeColors.BtnUpdate, 40,  150, 150, 42);
            btnBack    = FormHelper.MakeButton("← Back",      ThemeColors.BtnBack,   210, 150, 150, 42);

            btnRefresh.Click += (_, __) => LoadData();
            btnBack.Click    += (_, __) => this.Close();

            pnlRevenue.Controls.AddRange(new Control[] { btnRefresh, btnBack });

            // ── DataGrid ──────────────────────────────────────────────
            pnlContent.Controls.Add(new Label
            {
                Text      = "Recent Billing Records",
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = ThemeColors.LabelColor,
                AutoSize  = true,
                Location  = new Point(20, 300),
            });

            dgvData = new DataGridView
            {
                Location = new Point(20, 330),
                Size     = new Size(870, 240),
                Anchor   = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom,
            };
            FormHelper.StyleGrid(dgvData);
            pnlContent.Controls.Add(dgvData);
        }

        // ═════════════════════════════════════════════════════════════
        //  DATA LOADING  –  all from Oracle
        // ═════════════════════════════════════════════════════════════
        private void LoadData()
        {
            try
            {
                var rev = OracleDbHelper.ExecuteScalar(OracleDbHelper.Queries.GetTotalRevenue);
                lblTotalRevenue.Text = $"Rs. {Convert.ToDecimal(rev):N0}";

                dgvData.DataSource = OracleDbHelper.ExecuteQuery(
                    OracleDbHelper.Queries.GetAllBills);
            }
            catch (Exception ex)
            {
                lblTotalRevenue.Text = "DB Error";
                MessageBox.Show("Failed to load report data:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
