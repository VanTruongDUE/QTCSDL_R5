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

        public SupplierForm()
        {
            _supplierService = new SupplierService();
            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1220, (int)(workingArea.Width * 0.74)));
            var formHeight = Math.Min(workingArea.Height - 80, Math.Max(900, (int)(workingArea.Height * 0.8)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhà cung cấp";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1220, 900);

            _maNCCTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
            };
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

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            rootLayout.Controls.Add(CreateTitleLabel("NHÀ CUNG CẤP"), 0, 0);
            rootLayout.Controls.Add(CreateInputPanel(), 0, 1);
            rootLayout.Controls.Add(_supplierGrid, 0, 2);
            rootLayout.Controls.Add(CreateButtonPanel(), 0, 3);

            Controls.Add(rootLayout);
            UiTheme.ApplyFormTheme(this, "Nhà cung cấp");

            Load += SupplierForm_Load;
            Shown += SupplierForm_Shown;
        }

        private void SupplierForm_Shown(object? sender, EventArgs e)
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
            }
        }

        private void SupplierForm_Load(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVBanHang)
            {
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
            try
            {
                _supplierGrid.DataSource = _supplierService.SearchSuppliers(_keywordTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi tìm kiếm nhà cung cấp",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_tenNCCTextBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng nhập tên nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _tenNCCTextBox.Focus();
                    return;
                }

                if (!IsPhoneValid(_sdtTextBox.Text))
                {
                    MessageBox.Show(this, "Số điện thoại phải có 10 hoặc 11 ký tự.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                if (string.IsNullOrWhiteSpace(_maNCCTextBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng chọn nhà cung cấp cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!IsPhoneValid(_sdtTextBox.Text))
                {
                    MessageBox.Show(this, "Số điện thoại phải có 10 hoặc 11 ký tự.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (_supplierGrid.CurrentRow == null || _supplierGrid.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            var rowView = _supplierGrid.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                return;
            }

            var row = rowView.Row;

            _maNCCTextBox.Text = GetRowText(row, "MaNCC");
            _tenNCCTextBox.Text = GetRowText(row, "TenNCC");
            _sdtTextBox.Text = GetRowText(row, "Sdt");
            _diaChiTextBox.Text = GetRowText(row, "DiaChi");
        }

        private void ConfigureRolePermissions()
        {
            var canEdit = Session.Role == UserRole.Admin || Session.Role == UserRole.QuanLy;

            _addButton.Visible = canEdit;
            _updateButton.Visible = canEdit;

            if (Session.Role == UserRole.NVNhapHang)
            {
                _tenNCCTextBox.ReadOnly = true;
                _sdtTextBox.ReadOnly = true;
                _diaChiTextBox.ReadOnly = true;
            }
        }

        private void LoadSuppliers()
        {
            _supplierGrid.DataSource = _supplierService.GetAllSuppliers();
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

        private Control CreateInputPanel()
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 4,
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 12, 8, 8),
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            panel.Controls.Add(CreateFieldLabel("Mã NCC"), 0, 0);
            panel.Controls.Add(_maNCCTextBox, 1, 0);
            panel.Controls.Add(CreateFieldLabel("Tên NCC"), 2, 0);
            panel.Controls.Add(_tenNCCTextBox, 3, 0);
            panel.Controls.Add(CreateFieldLabel("SĐT"), 0, 1);
            panel.Controls.Add(_sdtTextBox, 1, 1);
            panel.Controls.Add(CreateFieldLabel("Địa chỉ"), 2, 1);
            panel.Controls.Add(_diaChiTextBox, 3, 1);
            panel.Controls.Add(CreateFieldLabel("Từ khóa"), 0, 2);
            panel.Controls.Add(_keywordTextBox, 1, 2);
            panel.Controls.Add(_searchButton, 3, 2);

            return panel;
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
