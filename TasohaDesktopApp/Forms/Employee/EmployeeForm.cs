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
        private readonly SecurityService _securityService;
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
        private readonly Button _decryptButton;
        private readonly GroupBox _securityGroup;
        private readonly TableLayoutPanel _revenuePanel;
        private DataTable _maskedEmployees = new DataTable();
        private DataTable _fullEmployees = new DataTable();
        private DataTable _decryptedEmployees = new DataTable();
        private bool _showingDecryptedEmployees;

        public EmployeeForm()
        {
            _employeeService = new EmployeeService();
            _securityService = new SecurityService();

            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1280, (int)(workingArea.Width * 0.78)));
            var formHeight = Math.Min(workingArea.Height - 60, Math.Max(980, (int)(workingArea.Height * 0.88)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý nhân viên";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1280, 980);

            _maNVTextBox = new TextBox { Dock = DockStyle.Fill, ReadOnly = true };
            _tenNVTextBox = new TextBox { Dock = DockStyle.Fill };
            _gioiTinhComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
            };
            _gioiTinhComboBox.Items.AddRange(new object[] { "Nam", "Nữ" });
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
                Text = "Doanh thu: 0 VNĐ",
                TextAlign = ContentAlignment.MiddleLeft,
            };

            _employeeGrid = CreateGrid();
            _employeeGrid.SelectionChanged += EmployeeGrid_SelectionChanged;

            _loadButton = CreateButton("Tải dữ liệu", LoadButton_Click);
            _searchButton = CreateButton("Tìm kiếm", SearchButton_Click);
            _addButton = CreateButton("Thêm", AddButton_Click);
            _updateButton = CreateButton("Cập nhật", UpdateButton_Click);
            _employeeRevenueButton = CreateButton("Tính doanh thu NV", EmployeeRevenueButton_Click, 160);
            _decryptButton = CreateButton("Xem thông tin giải mã", DecryptButton_Click, 190);

            _securityGroup = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Bảo mật dữ liệu nhân viên",
                Padding = new Padding(12, 18, 12, 12),
            };
            _securityGroup.Controls.Add(CreateSecurityPanel());

            _revenuePanel = CreateRevenuePanel();

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 430F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            rootLayout.Controls.Add(CreateTitleLabel("QUẢN LÝ NHÂN VIÊN"), 0, 0);
            rootLayout.Controls.Add(CreateTopPanel(), 0, 1);
            rootLayout.Controls.Add(_employeeGrid, 0, 2);
            rootLayout.Controls.Add(CreateBottomPanel(), 0, 3);

            Controls.Add(rootLayout);
            UiTheme.ApplyFormTheme(this, "Quản lý nhân viên");
            UiTheme.StyleMoneyLabel(_doanhThuLabel);

            Load += EmployeeForm_Load;
        }

        private void EmployeeForm_Load(object? sender, EventArgs e)
        {
            ConfigureRolePermissions();

            try
            {
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi tải dữ liệu",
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
                    "Lỗi tải dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SearchButton_Click(object? sender, EventArgs e)
        {
            ApplyEmployeeFilter(_keywordTextBox.Text);
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!CanEditEmployees())
                {
                    ShowPermissionDenied();
                    return;
                }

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
                    $"Thêm nhân viên thành công. Mã nhân viên: {maNV}",
                    "Thành công",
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
                    "Lỗi thêm nhân viên",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!CanEditEmployees())
                {
                    ShowPermissionDenied();
                    return;
                }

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
                    "Cập nhật nhân viên thành công.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi cập nhật nhân viên",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EmployeeRevenueButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!CanEditEmployees())
                {
                    ShowPermissionDenied();
                    return;
                }

                if (string.IsNullOrWhiteSpace(_maNVTextBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng chọn hoặc nhập mã nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var tuNgay = _tuNgayDoanhThuPicker.Value.Date;
                var denNgay = _denNgayDoanhThuPicker.Value.Date;
                if (tuNgay > denNgay)
                {
                    MessageBox.Show(this, "Từ ngày không được lớn hơn đến ngày.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = _employeeService.GetEmployeeRevenueByDateRange(_maNVTextBox.Text, tuNgay, denNgay);
                _employeeGrid.DataSource = result;

                if (result.Rows.Count == 0)
                {
                    _doanhThuLabel.Text = $"Doanh thu từ {tuNgay:dd/MM/yyyy} đến {denNgay:dd/MM/yyyy}: 0 VNĐ";
                    return;
                }

                var doanhThu = result.Columns.Contains("DoanhThu") && result.Rows[0]["DoanhThu"] != DBNull.Value
                    ? Convert.ToDecimal(result.Rows[0]["DoanhThu"])
                    : 0m;

                _doanhThuLabel.Text =
                    $"Doanh thu từ {tuNgay:dd/MM/yyyy} đến {denNgay:dd/MM/yyyy}: {doanhThu.ToString("N0", CultureInfo.InvariantCulture)} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi tính doanh thu nhân viên",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DecryptButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!CanDecrypt())
                {
                    ShowPermissionDenied();
                    return;
                }

                if (!PassphrasePromptDialog.ShowPrompt(this, out var passphrase))
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(passphrase))
                {
                    MessageBox.Show(this, "Vui lòng nhập mật khẩu giải mã.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = _securityService.DecryptEmployeeInfo(passphrase);
                if (result.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Không có dữ liệu nhân viên để hiển thị giải mã.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _decryptedEmployees = result;
                _showingDecryptedEmployees = true;
                ApplyEmployeeFilter(_keywordTextBox.Text);

                MessageBox.Show(
                    this,
                    "Đã hiển thị toàn bộ dữ liệu nhân viên đã giải mã trong bảng.",
                    "Thông tin giải mã",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi giải mã thông tin nhân viên",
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
                    "Lỗi làm mới dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EmployeeGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (_employeeGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
            {
                return;
            }

            var row = rowView.Row;
            _maNVTextBox.Text = GetRowText(row, "MaNV");
            _tenNVTextBox.Text = GetRowText(row, "TenNV");

            if (CanEditEmployees())
            {
                var fullRow = FindRowByKey(_fullEmployees, "MaNV", _maNVTextBox.Text);
                if (fullRow != null)
                {
                    _tenNVTextBox.Text = GetRowText(fullRow, "TenNV");
                    _sdtTextBox.Text = GetRowText(fullRow, "Sdt");
                    _diaChiTextBox.Text = GetRowText(fullRow, "DiaChi");

                    if (fullRow.Table.Columns.Contains("GioiTinh") && fullRow["GioiTinh"] != DBNull.Value)
                    {
                        _gioiTinhComboBox.SelectedItem = Convert.ToBoolean(fullRow["GioiTinh"]) ? "Nam" : "Nữ";
                    }

                    if (fullRow.Table.Columns.Contains("NgaySinh") && fullRow["NgaySinh"] != DBNull.Value)
                    {
                        _ngaySinhPicker.Value = Convert.ToDateTime(fullRow["NgaySinh"]);
                    }

                    if (fullRow.Table.Columns.Contains("NgayVaoLam") && fullRow["NgayVaoLam"] != DBNull.Value)
                    {
                        _ngayVaoLamPicker.Value = Convert.ToDateTime(fullRow["NgayVaoLam"]);
                    }

                    return;
                }
            }

            _sdtTextBox.Text = GetMaskedValue(row, "SDT_Masked", "Sdt");
            _diaChiTextBox.Text = GetMaskedValue(row, "DiaChi_Masked", "DiaChi");
        }

        private void ConfigureRolePermissions()
        {
            var canEdit = CanEditEmployees();
            var canDecrypt = CanDecrypt();

            _addButton.Visible = canEdit;
            _updateButton.Visible = canEdit;
            _decryptButton.Visible = canDecrypt;
            _revenuePanel.Visible = canEdit;
            _securityGroup.Visible = true;

            _tenNVTextBox.ReadOnly = !canEdit;
            _sdtTextBox.ReadOnly = !canEdit;
            _diaChiTextBox.ReadOnly = !canEdit;
            _gioiTinhComboBox.Enabled = canEdit;
            _ngaySinhPicker.Enabled = canEdit;
            _ngayVaoLamPicker.Enabled = canEdit;
        }

        private bool CanEditEmployees()
        {
            return Session.Role == UserRole.Admin || Session.Role == UserRole.QuanLy;
        }

        private bool CanDecrypt()
        {
            return Session.Role == UserRole.Admin || Session.Role == UserRole.QuanLy;
        }

        private void LoadEmployees()
        {
            _maskedEmployees = _securityService.GetMaskedEmployees();
            _fullEmployees = CanEditEmployees() ? _employeeService.GetAllEmployees() : new DataTable();
            _decryptedEmployees = new DataTable();
            _showingDecryptedEmployees = false;
            ApplyEmployeeFilter(_keywordTextBox.Text);
            _doanhThuLabel.Text = "Doanh thu: 0 VNĐ";
        }

        private void ApplyEmployeeFilter(string keyword)
        {
            var sourceTable = _showingDecryptedEmployees ? _decryptedEmployees : _maskedEmployees;
            if (sourceTable.Columns.Count == 0)
            {
                _employeeGrid.DataSource = sourceTable;
                return;
            }

            var view = new DataView(sourceTable);
            var trimmed = keyword?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(trimmed))
            {
                var escaped = trimmed.Replace("'", "''");
                var sdtColumn = sourceTable.Columns.Contains("SDT_GiaiMa") ? "SDT_GiaiMa" : "SDT_Masked";
                var diaChiColumn = sourceTable.Columns.Contains("DiaChi_GiaiMa") ? "DiaChi_GiaiMa" : "DiaChi_Masked";

                view.RowFilter =
                    $"Convert(MaNV, 'System.String') LIKE '%{escaped}%' OR " +
                    $"Convert(TenNV, 'System.String') LIKE '%{escaped}%' OR " +
                    $"Convert([{sdtColumn}], 'System.String') LIKE '%{escaped}%' OR " +
                    $"Convert([{diaChiColumn}], 'System.String') LIKE '%{escaped}%'";
            }

            _employeeGrid.DataSource = view;
            ConfigureEmployeeGridColumns();
        }

        private void ConfigureEmployeeGridColumns()
        {
            if (_employeeGrid.Columns.Count == 0)
            {
                return;
            }

            SetColumnHeader("MaNV", "Mã nhân viên");
            SetColumnHeader("TenNV", "Tên nhân viên");
            SetColumnHeader("SDT_Masked", "SĐT");
            SetColumnHeader("SDT_GiaiMa", "SĐT");
            SetColumnHeader("DiaChi_Masked", "Địa chỉ");
            SetColumnHeader("DiaChi_GiaiMa", "Địa chỉ");
            SetColumnHeader("TrangThaiBaoMat", "Trạng thái bảo mật");
        }

        private bool ValidateEmployeeInputs(bool requireEmployeeId)
        {
            if (requireEmployeeId && string.IsNullOrWhiteSpace(_maNVTextBox.Text))
            {
                MessageBox.Show(this, "Vui lòng chọn nhân viên cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_tenNVTextBox.Text))
            {
                MessageBox.Show(this, "Vui lòng nhập tên nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tenNVTextBox.Focus();
                return false;
            }

            var sdt = _sdtTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(sdt) || !(sdt.Length is 10 or 11) || !sdt.All(char.IsDigit))
            {
                MessageBox.Show(this, "Số điện thoại phải có 10 hoặc 11 chữ số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _sdtTextBox.Focus();
                return false;
            }

            if (_ngaySinhPicker.Value.Date >= DateTime.Today)
            {
                MessageBox.Show(this, "Ngày sinh phải nhỏ hơn ngày hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _ngaySinhPicker.Focus();
                return false;
            }

            if (_ngayVaoLamPicker.Value.Date > DateTime.Today)
            {
                MessageBox.Show(this, "Ngày vào làm không được lớn hơn ngày hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            _doanhThuLabel.Text = "Doanh thu: 0 VNĐ";
        }

        private Control CreateTopPanel()
        {
            var layout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));

            layout.Controls.Add(CreateInputPanel(), 0, 0);
            layout.Controls.Add(_securityGroup, 0, 1);
            layout.Controls.Add(_revenuePanel, 0, 2);

            return layout;
        }

        private Control CreateInputPanel()
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 4,
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 12, 8, 8),
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            for (var i = 0; i < 4; i++)
            {
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            }

            panel.Controls.Add(CreateFieldLabel("Mã nhân viên"), 0, 0);
            panel.Controls.Add(_maNVTextBox, 1, 0);
            panel.Controls.Add(CreateFieldLabel("Tên nhân viên"), 2, 0);
            panel.Controls.Add(_tenNVTextBox, 3, 0);

            panel.Controls.Add(CreateFieldLabel("Ngày sinh"), 0, 1);
            panel.Controls.Add(_ngaySinhPicker, 1, 1);
            panel.Controls.Add(CreateFieldLabel("Giới tính"), 2, 1);
            panel.Controls.Add(_gioiTinhComboBox, 3, 1);

            panel.Controls.Add(CreateFieldLabel("SĐT"), 0, 2);
            panel.Controls.Add(_sdtTextBox, 1, 2);
            panel.Controls.Add(CreateFieldLabel("Địa chỉ"), 2, 2);
            panel.Controls.Add(_diaChiTextBox, 3, 2);

            panel.Controls.Add(CreateFieldLabel("Ngày vào làm"), 0, 3);
            panel.Controls.Add(_ngayVaoLamPicker, 1, 3);
            panel.Controls.Add(CreateFieldLabel("Từ khóa"), 2, 3);
            panel.Controls.Add(_keywordTextBox, 3, 3);

            return panel;
        }

        private Control CreateSecurityPanel()
        {
            var content = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 6, 8, 8),
                Margin = new Padding(0),
                BackColor = Color.Transparent,
            };

            var infoLabel = new Label
            {
                AutoSize = false,
                Left = 0,
                Top = 4,
                Width = 760,
                Height = 28,
                Text = "SĐT và địa chỉ trong bảng đã được che. Admin/Quản lý có thể giải mã khi cần.",
                TextAlign = ContentAlignment.MiddleLeft,
            };

            _decryptButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _decryptButton.Width = 190;
            _decryptButton.Height = 34;
            _decryptButton.Top = 0;

            void RepositionSecurityControls()
            {
                _decryptButton.Left = Math.Max(0, content.ClientSize.Width - _decryptButton.Width - 8);
                infoLabel.Width = Math.Max(240, _decryptButton.Left - 16);
            }

            content.Resize += (_, _) => RepositionSecurityControls();
            content.Controls.Add(infoLabel);
            content.Controls.Add(_decryptButton);
            RepositionSecurityControls();
            return content;
        }

        private TableLayoutPanel CreateRevenuePanel()
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 6,
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 4, 8, 0),
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            panel.Controls.Add(CreateFieldLabel("Từ ngày"), 0, 0);
            panel.Controls.Add(_tuNgayDoanhThuPicker, 1, 0);
            panel.Controls.Add(CreateFieldLabel("Đến ngày"), 2, 0);
            panel.Controls.Add(_denNgayDoanhThuPicker, 3, 0);
            panel.Controls.Add(_employeeRevenueButton, 5, 0);
            panel.Controls.Add(_doanhThuLabel, 1, 1);
            panel.SetColumnSpan(_doanhThuLabel, 5);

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

            var closeButton = CreateButton("Đóng", (_, _) => Close());
            var refreshButton = CreateButton("Làm mới", RefreshButton_Click);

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

        private void SetColumnHeader(string columnName, string headerText)
        {
            if (_employeeGrid.Columns.Contains(columnName))
            {
                _employeeGrid.Columns[columnName].HeaderText = headerText;
            }
        }

        private void ShowPermissionDenied()
        {
            MessageBox.Show(this, "Tài khoản hiện tại không có quyền thực hiện thao tác này.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static DataRow? FindRowByKey(DataTable table, string columnName, string key)
        {
            if (table.Columns.Count == 0 || string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            return table.AsEnumerable().FirstOrDefault(row =>
                string.Equals(row.Field<string>(columnName)?.Trim(), key.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static string GetRowText(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? row[columnName].ToString()!.Trim()
                : string.Empty;
        }

        private static string GetMaskedValue(DataRow row, string maskedColumn, string fallbackColumn)
        {
            var decryptedColumn = maskedColumn.Replace("_Masked", "_GiaiMa");
            if (row.Table.Columns.Contains(decryptedColumn) && row[decryptedColumn] != DBNull.Value)
            {
                return row[decryptedColumn].ToString()!.Trim();
            }

            if (row.Table.Columns.Contains(maskedColumn) && row[maskedColumn] != DBNull.Value)
            {
                return row[maskedColumn].ToString()!.Trim();
            }

            if (row.Table.Columns.Contains(fallbackColumn) && row[fallbackColumn] != DBNull.Value)
            {
                return row[fallbackColumn].ToString()!.Trim();
            }

            return string.Empty;
        }

        private static string BuildDatabaseErrorMessage(Exception ex)
        {
            if (ex is SqlException sqlException)
            {
                if (sqlException.Number is 53 or 26 or -1 or 2 or 4060)
                {
                    return "Không thể kết nối đến SQL Server." + Environment.NewLine + Environment.NewLine + $"Chi tiết: {sqlException.Message}";
                }

                if (sqlException.Number == 229)
                {
                    return "Tài khoản hiện tại không có quyền thực hiện thao tác này." + Environment.NewLine + Environment.NewLine + $"Chi tiết: {sqlException.Message}";
                }

                return sqlException.Message;
            }

            return ex.Message;
        }
    }
}
