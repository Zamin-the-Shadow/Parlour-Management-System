using ParlourManagementSystem.Data;
using ParlourManagementSystem.Helpers;
using System.Data;

namespace ParlourManagementSystem.Forms
{
    public class FormBilling : Form
    {
        private ComboBox      cmbCustomer = null!;
        private ComboBox      cmbService  = null!;
        private TextBox       txtAmount   = null!;
        private DateTimePicker dtpDate    = null!;
        private DataGridView   dgvData    = null!;

        private Button btnAdd    = null!;
        private Button btnDelete = null!;
        private Button btnClear  = null!;
        private Button btnBack   = null!;

        private int _selectedId = -1;

        public FormBilling()
        {
            BuildUI();
            LoadDropdowns();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text            = "Billing — Parlour Management System";
            this.ClientSize      = new Size(900, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.DoubleBuffered  = true;
            this.BackColor       = ThemeColors.FormBg;

            this.Controls.Add(FormHelper.MakeHeaderPanel("BILLING", this.Width));

            var pnlContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = ThemeColors.FormBg,
                Padding   = new Padding(30, 22, 30, 18),
            };
            this.Controls.Add(pnlContent);
            pnlContent.BringToFront();

            var pnlForm = new Panel
            {
                Location  = new Point(20, 25),
                Size      = new Size(380, 330),
                BackColor = Color.White,
            };
            pnlContent.Controls.Add(pnlForm);

            pnlForm.Controls.Add(FormHelper.MakeLabel("Customer :", 20, 20));
            cmbCustomer = FormHelper.MakeComboBox(20, 46, 340);
            pnlForm.Controls.Add(cmbCustomer);

            pnlForm.Controls.Add(FormHelper.MakeLabel("Service :", 20, 96));
            cmbService = FormHelper.MakeComboBox(20, 122, 340);
            // Auto-fill amount when service is selected
            cmbService.SelectedIndexChanged += CmbService_SelectedIndexChanged;
            pnlForm.Controls.Add(cmbService);

            pnlForm.Controls.Add(FormHelper.MakeLabel("Amount (Rs.) :", 20, 172));
            txtAmount = FormHelper.MakeTextBox(20, 198, 340);
            pnlForm.Controls.Add(txtAmount);

            pnlForm.Controls.Add(FormHelper.MakeLabel("Date :", 20, 248));
            dtpDate = FormHelper.MakeDatePicker(20, 274, 340);
            pnlForm.Controls.Add(dtpDate);

            var pnlBtns = new Panel
            {
                Location  = new Point(420, 25),
                Size      = new Size(460, 330),
                BackColor = ThemeColors.FormBg,
            };
            pnlContent.Controls.Add(pnlBtns);

            btnAdd    = FormHelper.MakeButton("➕  Add Bill",  ThemeColors.BtnAdd,    0,   0,  215, 52);
            btnDelete = FormHelper.MakeButton("🗑  Delete",   ThemeColors.BtnDelete, 225, 0,  215, 52);
            btnClear  = FormHelper.MakeButton("✖  Clear",    ThemeColors.BtnClear,  0,   62, 215, 52);
            btnBack   = FormHelper.MakeButton("← Back",      ThemeColors.BtnBack,   225, 62, 215, 52);

            btnAdd.Click    += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (_, __) => ClearFields();
            btnBack.Click   += (_, __) => this.Close();

            pnlBtns.Controls.AddRange(new Control[] { btnAdd, btnDelete, btnClear, btnBack });

            pnlContent.Controls.Add(new Label
            {
                Text      = "All Bills",
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = ThemeColors.LabelColor,
                AutoSize  = true,
                Location  = new Point(20, 375),
            });

            dgvData = new DataGridView
            {
                Location = new Point(20, 405),
                Size     = new Size(870, 210),
                Anchor   = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom,
            };
            FormHelper.StyleGrid(dgvData);
            dgvData.CellClick += DgvData_CellClick;
            pnlContent.Controls.Add(dgvData);
        }

        // ═════════════════════════════════════════════════════════════
        //  DROPDOWN LOADING  –  from Oracle
        // ═════════════════════════════════════════════════════════════
        private void LoadDropdowns()
        {
            try
            {
                var dtCust = OracleDbHelper.ExecuteQuery(OracleDbHelper.Queries.GetCustomerNames);
                cmbCustomer.DataSource    = dtCust;
                cmbCustomer.DisplayMember = "NAME";
                cmbCustomer.ValueMember   = "CUSTOMER_ID";
                cmbCustomer.SelectedIndex = -1;

                var dtSvc = OracleDbHelper.ExecuteQuery(OracleDbHelper.Queries.GetServiceNames);
                cmbService.DataSource    = dtSvc;
                cmbService.DisplayMember = "SERVICE_NAME";
                cmbService.ValueMember   = "SERVICE_ID";
                cmbService.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dropdown data:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Auto-fill amount when a service is chosen
        private void CmbService_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbService.SelectedValue == null) return;
            try
            {
                var svcId = Convert.ToInt32(cmbService.SelectedValue);
                var price = OracleDbHelper.ExecuteScalar(
                    "SELECT PRICE FROM SERVICES WHERE SERVICE_ID = :id",
                    ("id", svcId));
                if (price != null && price != DBNull.Value)
                    txtAmount.Text = Convert.ToDecimal(price).ToString("F2");
            }
            catch { /* ignore auto-fill errors */ }
        }

        // ═════════════════════════════════════════════════════════════
        //  DATA OPERATIONS  –  all from Oracle
        // ═════════════════════════════════════════════════════════════
        private void LoadData()
        {
            try
            {
                dgvData.DataSource = OracleDbHelper.ExecuteQuery(
                    OracleDbHelper.Queries.GetAllBills);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load billing records:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            try
            {
                OracleDbHelper.ExecuteNonQuery(
                    OracleDbHelper.Queries.InsertBill,
                    ("custId", cmbCustomer.SelectedValue),
                    ("svcId",  cmbService.SelectedValue),
                    ("amount", decimal.Parse(txtAmount.Text.Trim())),
                    ("date",   dtpDate.Value.Date));
                LoadData();
                ClearFields();
                MessageBox.Show("Bill generated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to generate bill:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Select a bill from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this bill?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    OracleDbHelper.ExecuteNonQuery(
                        OracleDbHelper.Queries.DeleteBill, ("id", _selectedId));
                    LoadData();
                    ClearFields();
                    MessageBox.Show("Bill deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete bill:\n" + ex.Message,
                        "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvData_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;

            _selectedId       = Convert.ToInt32(row.Cells[0].Value);
            cmbCustomer.Text  = row.Cells[1].Value?.ToString() ?? "";
            cmbService.Text   = row.Cells[2].Value?.ToString() ?? "";
            txtAmount.Text    = row.Cells[3].Value?.ToString() ?? "";
            if (DateTime.TryParse(row.Cells[4].Value?.ToString(), out DateTime date))
                dtpDate.Value = date;
        }

        private bool ValidateForm()
        {
            if (cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbService.SelectedValue == null)
            {
                MessageBox.Show("Please select a service.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtAmount.Text.Trim(), out _))
            {
                MessageBox.Show("Amount must be a valid number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            cmbCustomer.SelectedIndex = -1;
            cmbService.SelectedIndex  = -1;
            txtAmount.Clear();
            dtpDate.Value = DateTime.Today;
            _selectedId = -1;
        }
    }
}
