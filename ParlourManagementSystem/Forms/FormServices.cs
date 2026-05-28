using ParlourManagementSystem.Data;
using ParlourManagementSystem.Helpers;
using System.Data;

namespace ParlourManagementSystem.Forms
{
    public class FormServices : Form
    {
        private TextBox      txtServiceId   = null!;
        private TextBox      txtServiceName = null!;
        private TextBox      txtPrice       = null!;
        private DataGridView dgvData        = null!;

        private Button btnAdd    = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear  = null!;
        private Button btnBack   = null!;

        private int _selectedId = -1;

        public FormServices()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text            = "Services — Parlour Management System";
            this.ClientSize      = new Size(900, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.DoubleBuffered  = true;
            this.BackColor       = ThemeColors.FormBg;

            this.Controls.Add(FormHelper.MakeHeaderPanel("SERVICES", this.Width));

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

            pnlForm.Controls.Add(FormHelper.MakeLabel("Service ID :", 20, 20));
            txtServiceId = FormHelper.MakeTextBox(20, 46, 340);
            txtServiceId.BackColor = Color.FromArgb(245, 243, 255);
            txtServiceId.ReadOnly  = true;
            pnlForm.Controls.Add(txtServiceId);

            pnlForm.Controls.Add(FormHelper.MakeLabel("Service Name :", 20, 96));
            txtServiceName = FormHelper.MakeTextBox(20, 122, 340);
            pnlForm.Controls.Add(txtServiceName);

            pnlForm.Controls.Add(FormHelper.MakeLabel("Price (Rs.) :", 20, 172));
            txtPrice = FormHelper.MakeTextBox(20, 198, 340);
            pnlForm.Controls.Add(txtPrice);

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
                Text      = "All Services",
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
        //  DATA OPERATIONS  –  all from Oracle
        // ═════════════════════════════════════════════════════════════
        private void LoadData()
        {
            try
            {
                dgvData.DataSource = OracleDbHelper.ExecuteQuery(
                    OracleDbHelper.Queries.GetAllServices);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load services:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            try
            {
                OracleDbHelper.ExecuteNonQuery(
                    OracleDbHelper.Queries.InsertService,
                    ("name",  txtServiceName.Text.Trim()),
                    ("price", decimal.Parse(txtPrice.Text.Trim())));
                LoadData();
                ClearFields();
                MessageBox.Show("Service added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add service:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Select a service from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateForm()) return;
            try
            {
                OracleDbHelper.ExecuteNonQuery(
                    OracleDbHelper.Queries.UpdateService,
                    ("name",  txtServiceName.Text.Trim()),
                    ("price", decimal.Parse(txtPrice.Text.Trim())),
                    ("id",    _selectedId));
                LoadData();
                ClearFields();
                MessageBox.Show("Service updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update service:\n" + ex.Message,
                    "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Select a service from the grid first.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this service?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    OracleDbHelper.ExecuteNonQuery(
                        OracleDbHelper.Queries.DeleteService, ("id", _selectedId));
                    LoadData();
                    ClearFields();
                    MessageBox.Show("Service deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete service:\n" + ex.Message,
                        "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvData_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;

            _selectedId            = Convert.ToInt32(row.Cells[0].Value);
            txtServiceId.Text      = _selectedId.ToString();
            txtServiceName.Text    = row.Cells[1].Value?.ToString() ?? "";
            txtPrice.Text          = row.Cells[2].Value?.ToString() ?? "";
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtServiceName.Text))
            {
                MessageBox.Show("Service Name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServiceName.Focus(); return false;
            }
            if (!decimal.TryParse(txtPrice.Text.Trim(), out _))
            {
                MessageBox.Show("Price must be a valid number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus(); return false;
            }
            return true;
        }

        private void ClearFields()
        {
            txtServiceId.Clear(); txtServiceName.Clear(); txtPrice.Clear();
            _selectedId = -1;
        }
    }
}
