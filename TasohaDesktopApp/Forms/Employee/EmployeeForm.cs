using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Services;
using TasohaDesktopApp.Utils;

namespace TasohaDesktopApp.Forms.Employee
{
    public class EmployeeForm : Form
    {
        private readonly EmployeeService _employeeService;
        private readonly TextBox _maNVTextBox;
        private readonly TextBox _tenNVTextBox;
        private readonly ComboBox _gioiTinhComboBox;
        private readonly DateTimePicker _ngaySinhPicker;
        private readonly TextBox _sdtTextBox;
        private readonly TextBox _diaChiTextBox;
        private readonly DateTimePicker _ngayVaoLamPicker;
        private readonly TextBox _keywordTextBox;
        private readonly DateTimePicker _tuNgayDoanhThuPicker;
        private readonly DateTimePicker _denNgayDoanhThuPicker;
        private readonly Label _doanhThuLabel;
        private readonly DataGridView _employeeGrid;
        private readonly Button _loadButton;
        private readonly Button _searchButton;
        private readonly Button _addButton;
        private readonly Button _updateButton;
        private readonly Button _employeeRevenueButton;

        public EmployeeForm()
        {
            _employeeService = new EmployeeService();
            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1280, (int)(workingArea.Width * 0.78)));
            var formHeight = Math.Min(workingArea.Height - 80, Math.Max(940, (int)(workingArea.Height * 0.84)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quan ly nhan vien";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1280, 940);

            _maNVTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
            };
            _tenNVTextBox = new TextBox { Dock = DockStyle.Fill };
            _gioiTinhComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
            };
            _gioiTinhComboBox.Items.AddRange(new object[] { "Nam", "Nu" });
            _gioiTinhComboBox.SelectedIndex = 0;

            _ngaySinhPicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddYears(-18),
            };
            _sdtTextBox = new TextBox { Dock = DockStyle.Fill };
            _diaChiTextBox = new TextBox { Dock = DockStyle.Fill };
            _ngayVaoLamPicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
            };
            _keywordTextBox = new TextBox { Dock = DockStyle.Fill };
            _tuNgayDoanhThuPicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
            };
            _denNgayDoanhThuPicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
            };
            _doanhThuLabel = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point),
                Text = "Doanh thu: 0 VND",
                TextAlign = ContentAlignment.MiddleLeft,
            };

            _employeeGrid = CreateGrid();
            _employeeGrid.SelectionChanged += EmployeeGrid_SelectionChanged;

            _loadButton = CreateButton("Tai du lieu", LoadButton_Click);
            _searchButton = CreateButton("Tim kiem", SearchButton_Click);
            _addButton = CreateButton("Them", AddButton_Click);
            _updateButton = CreateButton("Cap nhat", UpdateButton_Click);
            _employeeRevenueButton = CreateButton("Tinh doanh thu NV", EmployeeRevenueButton_Click, 150);

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            rootLayout.Controls.Add(CreateTitleLabel("QUAN LY NHAN VIEN"), 0, 0);
            rootLayout.Controls.Add(CreateInputPanel(), 0, 1);
            rootLayout.Controls.Add(_employeeGrid, 0, 2);
            rootLayout.Controls.Add(CreateBottomPanel(), 0, 3);
            Controls.Add(rootLayout);
            UiTheme.ApplyFormTheme(this, "Quản lý nhân viên");
            UiTheme.StyleMoneyLabel(_doanhThuLabel);

            Load += EmployeeForm_Load;
            Shown += EmployeeForm_Shown;
        }

        private void EmployeeForm_Shown(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVBanHang || Session.Role == UserRole.NVNhapHang)
            {
                MessageBox.Show(
                    this,
                    "Ban khong co quyen su dung chuc nang quan ly nhan vien.",
                    "Khong co quyen",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
            }
        }

        private void EmployeeForm_Load(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVBanHang || Session.Role == UserRole.NVNhapHang)
            {
                return;
            }

            try
            {
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Loi tai du lieu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadButton_Click(object? sender, EventArgs e)
        {
            try
            {
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Loi tai du lieu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SearchButton_Click(object? sender, EventArgs e)
        {
            try
            {
                BindEmployeeData(_employeeService.SearchEmployees(_keywordTextBox.Text));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Loi tim kiem nhan vien",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!ValidateEmployeeInputs(requireEmployeeId: false))
                {
                    return;
                }

                var maNV = _employeeService.AddEmployee(
                    _tenNVTextBox.Text,
                    ReadGender(),
                    _ngaySinhPicker.Value,
                    _sdtTextBox.Text,
                    _diaChiTextBox.Text,
                    _ngayVaoLamPicker.Value);

                MessageBox.Show(
                    this,
                    $"Them nhan vien thanh cong. Ma nhan vien: {maNV}",
                    "Thanh cong",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEmployees();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Loi them nhan vien",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!ValidateEmployeeInputs(requireEmployeeId: true))
                {
                    return;
                }

                _employeeService.UpdateEmployee(
                    _maNVTextBox.Text,
                    _tenNVTextBox.Text,
                    ReadGender(),
                    _ngaySinhPicker.Value,
                    _sdtTextBox.Text,
                    _diaChiTextBox.Text,
                    _ngayVaoLamPicker.Value);

                MessageBox.Show(
                    this,
                    "Cap nhat nhan vien thanh cong.",
                    "Thanh cong",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Loi cap nhat nhan vien",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EmployeeRevenueButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_maNVTextBox.Text))
                {
                    MessageBox.Show(this, "Vui long chon hoac nhap ma nhan vien.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var tuNgay = _tuNgayDoanhThuPicker.Value.Date;
                var denNgay = _denNgayDoanhThuPicker.Value.Date;
                if (tuNgay > denNgay)
                {
                    MessageBox.Show(this, "Tu ngay khong duoc lon hon Den ngay.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = _employeeService.GetEmployeeRevenueByDateRange(_maNVTextBox.Text, tuNgay, denNgay);
                _employeeGrid.DataSource = result;

                if (result.Rows.Count == 0)
                {
                    _doanhThuLabel.Text = $"Doanh thu tu {tuNgay:dd/MM/yyyy} den {denNgay:dd/MM/yyyy}: 0 VND";
                    return;
                }

                var doanhThu = result.Columns.Contains("DoanhThu") && result.Rows[0]["DoanhThu"] != DBNull.Value
                    ? Convert.ToDecimal(result.Rows[0]["DoanhThu"])
                    : 0m;

                _doanhThuLabel.Text =
                    $"Doanh thu tu {tuNgay:dd/MM/yyyy} den {denNgay:dd/MM/yyyy}: {doanhThu.ToString("N0", CultureInfo.InvariantCulture)} VND";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Loi tinh doanh thu nhan vien",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            try
            {
                ClearInputs();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Loi lam moi du lieu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EmployeeGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (_employeeGrid.CurrentRow == null || _employeeGrid.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            var rowView = _employeeGrid.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                return;
            }

            var row = rowView.Row;
            _maNVTextBox.Text = GetRowText(row, "MaNV");
            _tenNVTextBox.Text = GetRowText(row, "TenNV");
            _sdtTextBox.Text = GetRowText(row, "Sdt");
            _diaChiTextBox.Text = GetRowText(row, "DiaChi");

            if (row.Table.Columns.Contains("GioiTinh") && row["GioiTinh"] != DBNull.Value)
            {
                var gioiTinhValue = row["GioiTinh"];
                if (gioiTinhValue is bool gioiTinhBool)
                {
                    _gioiTinhComboBox.SelectedItem = gioiTinhBool ? "Nam" : "Nu";
                }
                else
                {
                    _gioiTinhComboBox.SelectedItem = string.Equals(gioiTinhValue.ToString(), "Nam", StringComparison.OrdinalIgnoreCase)
                        ? "Nam"
                        : "Nu";
                }
            }

            if (row.Table.Columns.Contains("NgaySinh") && row["NgaySinh"] != DBNull.Value)
            {
                _ngaySinhPicker.Value = Convert.ToDateTime(row["NgaySinh"]);
            }

            if (row.Table.Columns.Contains("NgayVaoLam") && row["NgayVaoLam"] != DBNull.Value)
            {
                _ngayVaoLamPicker.Value = Convert.ToDateTime(row["NgayVaoLam"]);
            }
        }

        private void LoadEmployees()
        {
            BindEmployeeData(_employeeService.GetAllEmployees());
            _doanhThuLabel.Text = "Doanh thu: 0 VND";
        }

        private void BindEmployeeData(DataTable data)
        {
            var displayTable = data.Copy();
            if (displayTable.Columns.Contains("GioiTinh"))
            {
                displayTable.Columns.Add("GioiTinhHienThi", typeof(string));
                foreach (DataRow row in displayTable.Rows)
                {
                    row["GioiTinhHienThi"] = row["GioiTinh"] != DBNull.Value && Convert.ToBoolean(row["GioiTinh"])
                        ? "Nam"
                        : "Nu";
                }

                displayTable.Columns.Remove("GioiTinh");
                var gioiTinhDisplayColumn = displayTable.Columns["GioiTinhHienThi"];
                if (gioiTinhDisplayColumn != null)
                {
                    gioiTinhDisplayColumn.ColumnName = "GioiTinh";
                    gioiTinhDisplayColumn.SetOrdinal(2);
                }
            }

            _employeeGrid.DataSource = displayTable;
        }

        private bool ValidateEmployeeInputs(bool requireEmployeeId)
        {
            if (requireEmployeeId && string.IsNullOrWhiteSpace(_maNVTextBox.Text))
            {
                MessageBox.Show(this, "Vui long chon nhan vien can cap nhat.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_tenNVTextBox.Text))
            {
                MessageBox.Show(this, "Vui long nhap ten nhan vien.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tenNVTextBox.Focus();
                return false;
            }

            var sdt = _sdtTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(sdt) || !(sdt.Length is 10 or 11) || !sdt.All(char.IsDigit))
            {
                MessageBox.Show(this, "So dien thoai phai co 10 hoac 11 chu so.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _sdtTextBox.Focus();
                return false;
            }

            if (_ngaySinhPicker.Value.Date >= DateTime.Today)
            {
                MessageBox.Show(this, "Ngay sinh phai nho hon ngay hien tai.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _ngaySinhPicker.Focus();
                return false;
            }

            if (_ngayVaoLamPicker.Value.Date > DateTime.Today)
            {
                MessageBox.Show(this, "Ngay vao lam khong duoc lon hon ngay hien tai.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _ngayVaoLamPicker.Focus();
                return false;
            }

            return true;
        }

        private bool ReadGender()
        {
            return string.Equals(_gioiTinhComboBox.Text, "Nam", StringComparison.OrdinalIgnoreCase);
        }

        private void ClearInputs()
        {
            _maNVTextBox.Clear();
            _tenNVTextBox.Clear();
            _sdtTextBox.Clear();
            _diaChiTextBox.Clear();
            _keywordTextBox.Clear();
            _gioiTinhComboBox.SelectedIndex = 0;
            _ngaySinhPicker.Value = DateTime.Today.AddYears(-18);
            _ngayVaoLamPicker.Value = DateTime.Today;
            _tuNgayDoanhThuPicker.Value = DateTime.Today;
            _denNgayDoanhThuPicker.Value = DateTime.Today;
            _doanhThuLabel.Text = "Doanh thu: 0 VND";
        }

        private Control CreateInputPanel()
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 4,
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 12, 8, 8),
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            panel.Controls.Add(CreateFieldLabel("Ma NV"), 0, 0);
            panel.Controls.Add(_maNVTextBox, 1, 0);
            panel.Controls.Add(CreateFieldLabel("Ten NV"), 2, 0);
            panel.Controls.Add(_tenNVTextBox, 3, 0);

            panel.Controls.Add(CreateFieldLabel("Ngay sinh"), 0, 1);
            panel.Controls.Add(_ngaySinhPicker, 1, 1);
            panel.Controls.Add(CreateFieldLabel("Gioi tinh"), 2, 1);
            panel.Controls.Add(_gioiTinhComboBox, 3, 1);

            panel.Controls.Add(CreateFieldLabel("SDT"), 0, 2);
            panel.Controls.Add(_sdtTextBox, 1, 2);
            panel.Controls.Add(CreateFieldLabel("Dia chi"), 2, 2);
            panel.Controls.Add(_diaChiTextBox, 3, 2);

            panel.Controls.Add(CreateFieldLabel("Ngay vao lam"), 0, 3);
            panel.Controls.Add(_ngayVaoLamPicker, 1, 3);
            panel.Controls.Add(CreateFieldLabel("Tu khoa"), 2, 3);
            panel.Controls.Add(_keywordTextBox, 3, 3);

            panel.Controls.Add(CreateFieldLabel("Tu ngay"), 0, 4);
            panel.Controls.Add(_tuNgayDoanhThuPicker, 1, 4);
            panel.Controls.Add(CreateFieldLabel("Den ngay"), 2, 4);
            panel.Controls.Add(_denNgayDoanhThuPicker, 3, 4);

            panel.Controls.Add(_doanhThuLabel, 1, 5);
            panel.Controls.Add(_employeeRevenueButton, 3, 5);

            return panel;
        }

        private Control CreateBottomPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 12, 0, 0),
            };

            var closeButton = CreateButton("Dong", (_, _) => Close());
            var refreshButton = CreateButton("Lam moi", RefreshButton_Click);

            panel.Controls.Add(closeButton);
            panel.Controls.Add(refreshButton);
            panel.Controls.Add(_updateButton);
            panel.Controls.Add(_addButton);
            panel.Controls.Add(_searchButton);
            panel.Controls.Add(_loadButton);

            return panel;
        }

        private static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            };
        }

        private static Label CreateTitleLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point),
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter,
            };
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 8, 8, 8),
            };
        }

        private static Button CreateButton(string text, EventHandler onClick, int width = 130)
        {
            var button = new Button
            {
                AutoSize = true,
                Text = text,
                Width = width,
            };
            button.Click += onClick;
            return button;
        }

        private static string GetRowText(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? row[columnName].ToString()!.Trim()
                : string.Empty;
        }

        private static string BuildDatabaseErrorMessage(Exception ex)
        {
            if (ex is SqlException sqlException)
            {
                if (sqlException.Number is 53 or 26 or -1 or 2 or 4060)
                {
                    return "Khong the ket noi den SQL Server." + Environment.NewLine + Environment.NewLine + $"Chi tiet: {sqlException.Message}";
                }

                if (sqlException.Number == 229)
                {
                    return "Tai khoan hien tai khong co quyen thuc hien thao tac nay." + Environment.NewLine + Environment.NewLine + $"Chi tiet: {sqlException.Message}";
                }

                return sqlException.Message;
            }

            return ex.Message;
        }
    }
}
