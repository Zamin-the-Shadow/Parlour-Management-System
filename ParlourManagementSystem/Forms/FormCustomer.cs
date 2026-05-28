using ParlourManagementSystem.Data;
using ParlourManagementSystem.Helpers;
using System.Data;

namespace ParlourManagementSystem.Forms
{
    public class FormCustomer : Form
    {
        // ── Controls ─────────────────────────────────────────────────
        private TextBox      txtName    = null!;
        private TextBox      txtPhone   = null!;
        private ComboBox     cmbGender  = null!;
        private DataGridView dgvData    = null!;

        // ── Buttons ───────────────────────────────────────────────────
        private Button btnAdd    = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnBack   = null!;

        // Holds selected row ID for update/delete
        private int _selectedId = -1;

        public FormCustomer()
        {
            BuildUI();
            LoadData();
        }

        // ═════════════════════════════════════════════════════════════
        //  UI
        // ═════════════════════════════════════════════════════════════
        private void BuildUI()
        {
            this.Text            = "Customer — Parlour Management System";
            this.ClientSize      = new Size(900, 640);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.DoubleBuffered  = true;
            this.BackColor       = ThemeColors.FormBg;

            // ── Header ────────────────────────────────────────────────
            var pnlHeader = FormHelper.MakeHeaderPanel("CUSTOMER", this.Width);
            this.Controls.Add(pnlHeader);

            // ── Content area ──────────────────────────────────────────
            var pnlContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = ThemeColors.FormBg,
                Padding   = new Padding(30, 22, 30, 18),
            };
            this.Controls.Add(pnlContent);
            pnlContent.BringToFront();

            // ── Form card (left) ──────────────────────────────────────
            var pnlForm = new Panel
            {
                Location  = new Point(20, 25),
                Size      = new Size(380, 290),
                BackColor = Color.White,
                Padding   = new Padding(20),
            };
            pnlContent.Controls.Add(pnlForm);

            // Name
            pnlForm.Controls.Add(FormHelper.MakeLabel("Name :", 20, 20));
            txtName = FormHelper.MakeTextBox(20, 46, 340);
            pnlForm.Controls.Add(txtName);

            // Phone
            pnlForm.Controls.Add(FormHelper.MakeLabel("Phone :", 20, 95));
            txtPhone = FormHelper.MakeTextBox(20, 121, 340);
            pnlForm.Controls.Add(txtPhone);

            // Gender
            pnlForm.Controls.Add(FormHelper.MakeLabel("Gender :", 20, 170));
            cmbGender = FormHelper.MakeComboBox(20, 196, 340);
            cmbGender.Items.AddRange(new object[] { "Female", "Male", "Other" });
            cmbGender.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbGender);

            // ── Buttons (right) ───────────────────────────────────────
            var pnlBtns = new Panel
            {
                Location  = new Point(420, 25),
                Size      = new Size(460, 290),
                BackColor = ThemeColors.FormBg,
            };
            pnlContent.Controls.Add(pnlBtns);

            btnAdd    = FormHelper.MakeButton("➕  Add Customer",    ThemeColors.BtnAdd,    0,  0,  440, 52);
            btnUpdate = FormHelper.MakeButton("✏️  Update Customer", ThemeColors.BtnUpdate, 0,  62, 440, 52);
            btnDelete = FormHelper.MakeButton("🗑  Delete Customer",  ThemeColors.BtnDelete, 0, 124, 440, 52);
            btnBack   = FormHelper.MakeButton("← Back",              ThemeColors.BtnBack,   0, 186, 440, 52);

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnBack.Click   += (_, __) => this.Close();

            pnlBtns.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnBack });

            // ── DataGrid ──────────────────────────────────────────────
            var lblGrid = new Label
            {
                Text      = "All Customers",
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = ThemeColors.LabelColor,
                AutoSize  = true,
                Location  = new Point(20, 340),
            };
            pnlContent.Controls.Add(lblGrid);

            dgvData = new DataGridView
            {
                Location = new Point(20, 370),
                Size     = new Size(870, 220),
                Anchor   = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom,
            };
            FormHelper.StyleGrid(dgvData);
            dgvData.CellClick += DgvData_CellClick;
            pnlContent.Controls.Add(dgvData);
        }

        // ═════════════════════════════════════════════════════════════
        //  DATA OPERATIONS  –  all from Oracle
        // ═════════════════════════════════════════════════════════════
        private void LoadData()
        {
            try
            {
                dgvData.DataSource = OracleDbHelper.ExecuteQuery(
                    OracleDbHelper.Queries.GetAllCustomers);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load customers:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            try
            {
                OracleDbHelper.ExecuteNonQuery(
                    OracleDbHelper.Queries.InsertCustomer,
                    ("name",   txtName.Text.Trim()),
                    ("phone",  txtPhone.Text.Trim()),
                    ("gender", cmbGender.SelectedItem?.ToString() ?? ""));
                LoadData();
                ClearFields();
                MessageBox.Show("Customer added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add customer:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Please select a customer from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateForm()) return;
            try
            {
                OracleDbHelper.ExecuteNonQuery(
                    OracleDbHelper.Queries.UpdateCustomer,
                    ("name",   txtName.Text.Trim()),
                    ("phone",  txtPhone.Text.Trim()),
                    ("gender", cmbGender.SelectedItem?.ToString() ?? ""),
                    ("id",     _selectedId));
                LoadData();
                ClearFields();
                MessageBox.Show("Customer updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update customer:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Please select a customer from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this customer? All related appointments and bills will also be removed.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    OracleDbHelper.ExecuteNonQuery(
                        OracleDbHelper.Queries.DeleteCustomer, ("id", _selectedId));
                    LoadData();
                    ClearFields();
                    MessageBox.Show("Customer deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete customer:\n" + ex.Message,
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
            txtName.Text      = row.Cells[1].Value?.ToString() ?? "";
            txtPhone.Text     = row.Cells[2].Value?.ToString() ?? "";
            cmbGender.Text    = row.Cells[3].Value?.ToString() ?? "Female";
        }

        // ─────────────────────────────────────────────────────────────
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            txtName.Clear(); txtPhone.Clear();
            cmbGender.SelectedIndex = 0;
            _selectedId = -1;
        }
    }
}
