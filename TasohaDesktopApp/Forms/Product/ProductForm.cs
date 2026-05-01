using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Services;
using TasohaDesktopApp.Utils;

namespace TasohaDesktopApp.Forms.Product
{
    public class ProductForm : Form
    {
        private readonly ProductService _productService;
        private readonly TextBox _maSPTextBox;
        private readonly TextBox _tenSPTextBox;
        private readonly TextBox _donGiaTextBox;
        private readonly DataGridView _productGrid;
        private readonly Button _loadButton;
        private readonly Button _addButton;
        private readonly Button _updateButton;
        private readonly Button _topSellingButton;
        private readonly Button _revenueButton;

        public ProductForm()
        {
            _productService = new ProductService();
            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1180, (int)(workingArea.Width * 0.7)));
            var formHeight = Math.Min(workingArea.Height - 80, Math.Max(860, (int)(workingArea.Height * 0.78)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sản phẩm";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1180, 860);

            _maSPTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
            };
            _tenSPTextBox = new TextBox { Dock = DockStyle.Fill };
            _donGiaTextBox = new TextBox { Dock = DockStyle.Fill };
            _productGrid = CreateGrid();
            _productGrid.SelectionChanged += ProductGrid_SelectionChanged;

            _loadButton = CreateButton("Tải dữ liệu", LoadButton_Click);
            _addButton = CreateButton("Thêm sản phẩm", AddButton_Click);
            _updateButton = CreateButton("Cập nhật giá", UpdateButton_Click);
            _topSellingButton = CreateButton("Top bán chạy", TopSellingButton_Click);
            _revenueButton = CreateButton("Doanh thu sản phẩm", RevenueButton_Click, 170);

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            rootLayout.Controls.Add(CreateTitleLabel("QUẢN LÝ SẢN PHẨM"), 0, 0);
            rootLayout.Controls.Add(CreateInputPanel(), 0, 1);
            rootLayout.Controls.Add(_productGrid, 0, 2);
            rootLayout.Controls.Add(CreateButtonPanel(), 0, 3);

            Controls.Add(rootLayout);
            UiTheme.ApplyFormTheme(this, "Quản lý sản phẩm");

            Load += ProductForm_Load;
            Shown += ProductForm_Shown;
        }

        private void ProductForm_Shown(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVNhapHang)
            {
                MessageBox.Show(
                    this,
                    "Bạn không có quyền sử dụng chức năng quản lý sản phẩm.",
                    "Không có quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
            }
        }

        private void ProductForm_Load(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVNhapHang)
            {
                return;
            }

            ConfigureRolePermissions();

            try
            {
                LoadProducts();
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
                LoadProducts();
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

        private void AddButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_tenSPTextBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng nhập tên sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _tenSPTextBox.Focus();
                    return;
                }

                if (!TryReadPrice(out var donGia))
                {
                    return;
                }

                var maSP = _productService.AddProduct(_tenSPTextBox.Text.Trim(), donGia);
                MessageBox.Show(
                    this,
                    $"Thêm sản phẩm thành công. Mã sản phẩm: {maSP}",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadProducts();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi thêm sản phẩm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_maSPTextBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng chọn sản phẩm cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryReadPrice(out var donGiaMoi))
                {
                    return;
                }

                _productService.UpdateProductPrice(_maSPTextBox.Text.Trim(), donGiaMoi);
                MessageBox.Show(
                    this,
                    "Cập nhật giá sản phẩm thành công.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi cập nhật giá",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TopSellingButton_Click(object? sender, EventArgs e)
        {
            try
            {
                _productGrid.DataSource = _productService.GetTopSellingProducts(10);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi tải top bán chạy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RevenueButton_Click(object? sender, EventArgs e)
        {
            try
            {
                _productGrid.DataSource = _productService.GetProductRevenue();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi tải doanh thu sản phẩm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            try
            {
                ClearInputs();
                LoadProducts();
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

        private void ProductGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (_productGrid.CurrentRow == null || _productGrid.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            var rowView = _productGrid.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                return;
            }

            var row = rowView.Row;

            _maSPTextBox.Text = row.Table.Columns.Contains("MaSP") && row["MaSP"] != DBNull.Value
                ? row["MaSP"].ToString()!.Trim()
                : string.Empty;

            _tenSPTextBox.Text = row.Table.Columns.Contains("TenSP") && row["TenSP"] != DBNull.Value
                ? row["TenSP"].ToString() ?? string.Empty
                : string.Empty;

            _donGiaTextBox.Text = row.Table.Columns.Contains("DonGia") && row["DonGia"] != DBNull.Value
                ? Convert.ToDecimal(row["DonGia"]).ToString("N2", CultureInfo.InvariantCulture)
                : string.Empty;
        }

        private void ConfigureRolePermissions()
        {
            var canEdit = Session.Role == UserRole.Admin || Session.Role == UserRole.QuanLy;

            _addButton.Visible = canEdit;
            _updateButton.Visible = canEdit;

            if (Session.Role == UserRole.NVBanHang)
            {
                _tenSPTextBox.ReadOnly = true;
                _donGiaTextBox.ReadOnly = true;
            }
        }

        private void LoadProducts()
        {
            _productGrid.DataSource = _productService.GetAllProducts();
        }

        private bool TryReadPrice(out decimal donGia)
        {
            if (!decimal.TryParse(_donGiaTextBox.Text.Trim(), out donGia) || donGia <= 0)
            {
                MessageBox.Show(this, "Đơn giá phải là số lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _donGiaTextBox.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            _maSPTextBox.Clear();
            if (Session.Role != UserRole.NVBanHang)
            {
                _tenSPTextBox.Clear();
                _donGiaTextBox.Clear();
            }
        }

        private Control CreateInputPanel()
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 6,
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 12, 8, 8),
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            panel.Controls.Add(CreateFieldLabel("Mã SP"), 0, 0);
            panel.Controls.Add(_maSPTextBox, 1, 0);
            panel.Controls.Add(CreateFieldLabel("Tên SP"), 2, 0);
            panel.Controls.Add(_tenSPTextBox, 3, 0);
            panel.Controls.Add(CreateFieldLabel("Đơn giá"), 4, 0);
            panel.Controls.Add(_donGiaTextBox, 5, 0);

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
            panel.Controls.Add(_revenueButton);
            panel.Controls.Add(_topSellingButton);
            panel.Controls.Add(_updateButton);
            panel.Controls.Add(_addButton);
            panel.Controls.Add(_loadButton);

            return panel;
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

        private static DataGridView CreateGrid()
        {
            var grid = new DataGridView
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
            return grid;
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
