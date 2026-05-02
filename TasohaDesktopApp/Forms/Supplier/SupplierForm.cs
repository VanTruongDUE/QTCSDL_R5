using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Services;
using TasohaDesktopApp.Utils;

namespace TasohaDesktopApp.Forms.Supplier
{
    public class SupplierForm : Form
    {
        private readonly SupplierService _supplierService;
        private readonly SecurityService _securityService;
        private readonly TextBox _maNCCTextBox;
        private readonly TextBox _tenNCCTextBox;
        private readonly TextBox _sdtTextBox;
        private readonly TextBox _diaChiTextBox;
        private readonly TextBox _keywordTextBox;
        private readonly DataGridView _supplierGrid;
        private readonly Button _loadButton;
        private readonly Button _searchButton;
        private readonly Button _addButton;
        private readonly Button _updateButton;
        private readonly Button _decryptButton;
        private readonly GroupBox _securityGroup;
        private DataTable _maskedSuppliers = new DataTable();
        private DataTable _fullSuppliers = new DataTable();
        private DataTable _decryptedSuppliers = new DataTable();
        private bool _showingDecryptedSuppliers;

        public SupplierForm()
        {
            _supplierService = new SupplierService();
            _securityService = new SecurityService();

            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1220, (int)(workingArea.Width * 0.74)));
            var formHeight = Math.Min(workingArea.Height - 60, Math.Max(940, (int)(workingArea.Height * 0.84)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhà cung cấp";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1220, 940);

            _maNCCTextBox = new TextBox { Dock = DockStyle.Fill, ReadOnly = true };
            _tenNCCTextBox = new TextBox { Dock = DockStyle.Fill };
            _sdtTextBox = new TextBox { Dock = DockStyle.Fill };
            _diaChiTextBox = new TextBox { Dock = DockStyle.Fill };
            _keywordTextBox = new TextBox { Dock = DockStyle.Fill };

            _supplierGrid = CreateGrid();
            _supplierGrid.SelectionChanged += SupplierGrid_SelectionChanged;

            _loadButton = CreateButton("Tải dữ liệu", LoadButton_Click);
            _searchButton = CreateButton("Tìm kiếm", SearchButton_Click);
            _addButton = CreateButton("Thêm", AddButton_Click);
            _updateButton = CreateButton("Cập nhật", UpdateButton_Click);
            _decryptButton = CreateButton("Xem thông tin giải mã", DecryptButton_Click, 190);

            _securityGroup = CreateSecurityGroup();

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            rootLayout.Controls.Add(CreateTitleLabel("NHÀ CUNG CẤP"), 0, 0);
            rootLayout.Controls.Add(CreateTopPanel(), 0, 1);
            rootLayout.Controls.Add(_supplierGrid, 0, 2);
            rootLayout.Controls.Add(CreateButtonPanel(), 0, 3);

            Controls.Add(rootLayout);
            UiTheme.ApplyFormTheme(this, "Nhà cung cấp");

            Load += SupplierForm_Load;
        }

        private void SupplierForm_Load(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVBanHang)
            {
                MessageBox.Show(
                    this,
                    "Bạn không có quyền sử dụng chức năng nhà cung cấp.",
                    "Không có quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            ConfigureRolePermissions();

            try
            {
                LoadSuppliers();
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
                LoadSuppliers();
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
            ApplySupplierFilter(_keywordTextBox.Text);
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!CanEditSuppliers())
                {
                    ShowPermissionDenied();
                    return;
                }

                if (string.IsNullOrWhiteSpace(_tenNCCTextBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng nhập tên nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _tenNCCTextBox.Focus();
                    return;
                }

                if (!IsPhoneValid(_sdtTextBox.Text))
                {
                    MessageBox.Show(this, "Số điện thoại phải có 10 hoặc 11 chữ số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _sdtTextBox.Focus();
                    return;
                }

                var maNCC = _supplierService.AddSupplier(_tenNCCTextBox.Text, _sdtTextBox.Text, _diaChiTextBox.Text);
                MessageBox.Show(
                    this,
                    $"Thêm nhà cung cấp thành công. Mã nhà cung cấp: {maNCC}",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadSuppliers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi thêm nhà cung cấp",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!CanEditSuppliers())
                {
                    ShowPermissionDenied();
                    return;
                }

                if (string.IsNullOrWhiteSpace(_maNCCTextBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng chọn nhà cung cấp cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!IsPhoneValid(_sdtTextBox.Text))
                {
                    MessageBox.Show(this, "Số điện thoại phải có 10 hoặc 11 chữ số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _sdtTextBox.Focus();
                    return;
                }

                _supplierService.UpdateSupplier(_maNCCTextBox.Text, _sdtTextBox.Text, _diaChiTextBox.Text);
                MessageBox.Show(
                    this,
                    "Cập nhật nhà cung cấp thành công.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi cập nhật nhà cung cấp",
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

                var result = _securityService.DecryptSupplierInfo(passphrase);
                if (result.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Không có dữ liệu nhà cung cấp để hiển thị giải mã.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _decryptedSuppliers = result;
                _showingDecryptedSuppliers = true;
                ApplySupplierFilter(_keywordTextBox.Text);

                MessageBox.Show(
                    this,
                    "Đã hiển thị toàn bộ dữ liệu nhà cung cấp đã giải mã trong bảng.",
                    "Thông tin giải mã",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi giải mã thông tin nhà cung cấp",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            try
            {
                ClearInputs();
                LoadSuppliers();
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

        private void SupplierGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (_supplierGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
            {
                return;
            }

            var row = rowView.Row;
            _maNCCTextBox.Text = GetRowText(row, "MaNCC");
            _tenNCCTextBox.Text = GetRowText(row, "TenNCC");

            if (CanEditSuppliers())
            {
                var fullRow = FindRowByKey(_fullSuppliers, "MaNCC", _maNCCTextBox.Text);
                if (fullRow != null)
                {
                    _tenNCCTextBox.Text = GetRowText(fullRow, "TenNCC");
                    _sdtTextBox.Text = GetRowText(fullRow, "Sdt");
                    _diaChiTextBox.Text = GetRowText(fullRow, "DiaChi");
                    return;
                }
            }

            _sdtTextBox.Text = GetMaskedValue(row, "SDT_Masked", "Sdt");
            _diaChiTextBox.Text = GetMaskedValue(row, "DiaChi_Masked", "DiaChi");
        }

        private void ConfigureRolePermissions()
        {
            var canEdit = CanEditSuppliers();
            var canDecrypt = CanDecrypt();

            _addButton.Visible = canEdit;
            _updateButton.Visible = canEdit;
            _decryptButton.Visible = canDecrypt;
            _tenNCCTextBox.ReadOnly = !canEdit;
            _sdtTextBox.ReadOnly = !canEdit;
            _diaChiTextBox.ReadOnly = !canEdit;
        }

        private bool CanEditSuppliers()
        {
            return Session.Role == UserRole.Admin || Session.Role == UserRole.QuanLy;
        }

        private bool CanDecrypt()
        {
            return Session.Role == UserRole.Admin || Session.Role == UserRole.QuanLy;
        }

        private void LoadSuppliers()
        {
            _maskedSuppliers = _securityService.GetMaskedSuppliers();
            _fullSuppliers = CanEditSuppliers() ? _supplierService.GetAllSuppliers() : new DataTable();
            _decryptedSuppliers = new DataTable();
            _showingDecryptedSuppliers = false;
            ApplySupplierFilter(_keywordTextBox.Text);
        }

        private void ApplySupplierFilter(string keyword)
        {
            var sourceTable = _showingDecryptedSuppliers ? _decryptedSuppliers : _maskedSuppliers;
            if (sourceTable.Columns.Count == 0)
            {
                _supplierGrid.DataSource = sourceTable;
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
                    $"Convert(MaNCC, 'System.String') LIKE '%{escaped}%' OR " +
                    $"Convert(TenNCC, 'System.String') LIKE '%{escaped}%' OR " +
                    $"Convert([{sdtColumn}], 'System.String') LIKE '%{escaped}%' OR " +
                    $"Convert([{diaChiColumn}], 'System.String') LIKE '%{escaped}%'";
            }

            _supplierGrid.DataSource = view;
            ConfigureSupplierGridColumns();
        }

        private void ConfigureSupplierGridColumns()
        {
            if (_supplierGrid.Columns.Count == 0)
            {
                return;
            }

            SetColumnHeader("MaNCC", "Mã nhà cung cấp");
            SetColumnHeader("TenNCC", "Tên nhà cung cấp");
            SetColumnHeader("SDT_Masked", "SĐT");
            SetColumnHeader("SDT_GiaiMa", "SĐT");
            SetColumnHeader("DiaChi_Masked", "Địa chỉ");
            SetColumnHeader("DiaChi_GiaiMa", "Địa chỉ");
            SetColumnHeader("TrangThaiBaoMat", "Trạng thái bảo mật");
        }

        private void ClearInputs()
        {
            _maNCCTextBox.Clear();
            _keywordTextBox.Clear();
            _tenNCCTextBox.Clear();
            _sdtTextBox.Clear();
            _diaChiTextBox.Clear();
        }

        private static bool IsPhoneValid(string sdt)
        {
            var trimmed = sdt.Trim();
            return string.IsNullOrWhiteSpace(trimmed) || (trimmed.Length is 10 or 11 && trimmed.All(char.IsDigit));
        }

        private Control CreateTopPanel()
        {
            var layout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));

            layout.Controls.Add(CreateInputPanel(), 0, 0);
            layout.Controls.Add(_securityGroup, 0, 1);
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
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            for (var i = 0; i < 4; i++)
            {
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            }

            panel.Controls.Add(CreateFieldLabel("Mã nhà cung cấp"), 0, 0);
            panel.Controls.Add(_maNCCTextBox, 1, 0);
            panel.Controls.Add(CreateFieldLabel("Tên nhà cung cấp"), 2, 0);
            panel.Controls.Add(_tenNCCTextBox, 3, 0);
            panel.Controls.Add(CreateFieldLabel("SĐT"), 0, 1);
            panel.Controls.Add(_sdtTextBox, 1, 1);
            panel.Controls.Add(CreateFieldLabel("Địa chỉ"), 2, 1);
            panel.Controls.Add(_diaChiTextBox, 3, 1);
            panel.Controls.Add(CreateFieldLabel("Từ khóa"), 0, 2);
            panel.Controls.Add(_keywordTextBox, 1, 2);
            panel.Controls.Add(new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Text = "Bảng chính hiển thị dữ liệu nhà cung cấp ở dạng đã che.",
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.DimGray,
            }, 2, 2);
            panel.Controls.Add(_searchButton, 3, 2);

            return panel;
        }

        private GroupBox CreateSecurityGroup()
        {
            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Bảo mật dữ liệu nhà cung cấp",
                Padding = new Padding(12, 18, 12, 12),
            };

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(4, 2, 4, 0),
                Margin = new Padding(0),
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));

            var infoLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = "Dữ liệu SĐT và địa chỉ được che trong bảng. Admin/Quản lý có thể giải mã khi cần.",
                Margin = new Padding(0, 6, 16, 0),
                TextAlign = ContentAlignment.MiddleLeft,
            };

            _decryptButton.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            _decryptButton.Margin = new Padding(0, 2, 0, 0);

            content.Controls.Add(infoLabel, 0, 0);
            content.Controls.Add(_decryptButton, 1, 0);
            group.Controls.Add(content);
            return group;
        }

        private FlowLayoutPanel CreateButtonPanel()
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
            if (_supplierGrid.Columns.Contains(columnName))
            {
                _supplierGrid.Columns[columnName].HeaderText = headerText;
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
