using ParlourManagementSystem.Data;
using ParlourManagementSystem.Helpers;
using System.Data;

namespace ParlourManagementSystem.Forms
{
    public class FormAppointments : Form
    {
        private ComboBox      cmbCustomer = null!;
        private ComboBox      cmbService  = null!;
        private DateTimePicker dtpDate    = null!;
        private DataGridView   dgvData    = null!;

        private Button btnAdd    = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear  = null!;
        private Button btnBack   = null!;

        private int _selectedId = -1;

        // Cache the lookup tables so we can resolve IDs from text
        private DataTable _dtCustomers = new();
        private DataTable _dtServices  = new();

        public FormAppointments()
        {
            BuildUI();
            LoadDropdowns();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text            = "Appointments — Parlour Management System";
            this.ClientSize      = new Size(900, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.DoubleBuffered  = true;
            this.BackColor       = ThemeColors.FormBg;

            this.Controls.Add(FormHelper.MakeHeaderPanel("APPOINTMENTS", this.Width));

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
            pnlForm.Controls.Add(cmbService);

            pnlForm.Controls.Add(FormHelper.MakeLabel("Date :", 20, 172));
            dtpDate = FormHelper.MakeDatePicker(20, 198, 340);
            pnlForm.Controls.Add(dtpDate);

            var pnlBtns = new Panel
            {
                Location  = new Point(420, 25),
                Size      = new Size(460, 330),
                BackColor = ThemeColors.FormBg,
            };
            pnlContent.Controls.Add(pnlBtns);

            btnAdd    = FormHelper.MakeButton("➕  Add",    ThemeColors.BtnAdd,    0,   0,  215, 52);
            btnUpdate = FormHelper.MakeButton("✏️  Update", ThemeColors.BtnUpdate, 225, 0,  215, 52);
            btnDelete = FormHelper.MakeButton("🗑  Delete",  ThemeColors.BtnDelete, 0,  62, 215, 52);
            btnClear  = FormHelper.MakeButton("✖  Clear",   ThemeColors.BtnClear,  225,62, 215, 52);
            btnBack   = FormHelper.MakeButton("← Back",     ThemeColors.BtnBack,   0, 124, 440, 52);

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (_, __) => ClearFields();
            btnBack.Click   += (_, __) => this.Close();

            pnlBtns.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear, btnBack });

            pnlContent.Controls.Add(new Label
            {
                Text      = "All Appointments",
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
                _dtCustomers = OracleDbHelper.ExecuteQuery(OracleDbHelper.Queries.GetCustomerNames);
                cmbCustomer.DataSource    = _dtCustomers;
                cmbCustomer.DisplayMember = "NAME";
                cmbCustomer.ValueMember   = "CUSTOMER_ID";
                cmbCustomer.SelectedIndex = -1;

                _dtServices = OracleDbHelper.ExecuteQuery(OracleDbHelper.Queries.GetServiceNames);
                cmbService.DataSource    = _dtServices;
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

        // ═════════════════════════════════════════════════════════════
        //  DATA OPERATIONS  –  all from Oracle
        // ═════════════════════════════════════════════════════════════
        private void LoadData()
        {
            try
            {
                dgvData.DataSource = OracleDbHelper.ExecuteQuery(
                    OracleDbHelper.Queries.GetAllAppointments);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load appointments:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            try
            {
                OracleDbHelper.ExecuteNonQuery(
                    OracleDbHelper.Queries.InsertAppointment,
                    ("custId", cmbCustomer.SelectedValue),
                    ("svcId",  cmbService.SelectedValue),
                    ("date",   dtpDate.Value.Date));
                LoadData();
                ClearFields();
                MessageBox.Show("Appointment booked successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add appointment:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Select an appointment from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateForm()) return;
            try
            {
                OracleDbHelper.ExecuteNonQuery(
                    OracleDbHelper.Queries.UpdateAppointment,
                    ("custId", cmbCustomer.SelectedValue),
                    ("svcId",  cmbService.SelectedValue),
                    ("date",   dtpDate.Value.Date),
                    ("id",     _selectedId));
                LoadData();
                ClearFields();
                MessageBox.Show("Appointment updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update appointment:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Select an appointment from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this appointment?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    OracleDbHelper.ExecuteNonQuery(
                        OracleDbHelper.Queries.DeleteAppointment, ("id", _selectedId));
                    LoadData();
                    ClearFields();
                    MessageBox.Show("Appointment deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete appointment:\n" + ex.Message,
                        "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvData_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;

            _selectedId           = Convert.ToInt32(row.Cells[0].Value);
            cmbCustomer.Text      = row.Cells[1].Value?.ToString() ?? "";
            cmbService.Text       = row.Cells[2].Value?.ToString() ?? "";
            if (DateTime.TryParse(row.Cells[3].Value?.ToString(), out DateTime date))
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
            return true;
        }

        private void ClearFields()
        {
            cmbCustomer.SelectedIndex = -1;
            cmbService.SelectedIndex  = -1;
            dtpDate.Value = DateTime.Today;
            _selectedId = -1;
        }
    }
}
