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
        private readonly TextBox _keywordTextBox;
        private readonly DataGridView _productGrid;
        private readonly Button _loadButton;
        private readonly Button _addButton;
        private readonly Button _updateButton;
        private readonly Button _topSellingButton;
        private readonly Button _revenueButton;
        private readonly Button _refreshButton;
        private readonly Label _statusLabel;

        public ProductForm()
        {
            _productService = new ProductService();
            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1180, (int)(workingArea.Width * 0.74)));
            var formHeight = Math.Min(workingArea.Height - 80, Math.Max(860, (int)(workingArea.Height * 0.82)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sản phẩm";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1180, 860);
            BackColor = ColorTranslator.FromHtml("#F5EFE6");

            _maSPTextBox = CreateTextBox(readOnly: true);
            _tenSPTextBox = CreateTextBox();
            _donGiaTextBox = CreateTextBox();
            _keywordTextBox = CreateTextBox();
            _keywordTextBox.PlaceholderText = "Nhập mã hoặc tên sản phẩm để lọc nhanh trên danh sách hiện tại...";

            _productGrid = CreateGrid();
            _productGrid.SelectionChanged += ProductGrid_SelectionChanged;
            _productGrid.DataBindingComplete += ProductGrid_DataBindingComplete;

            _loadButton = CreateActionButton("Tải dữ liệu", LoadButton_Click, "#5D4037", Color.White);
            _addButton = CreateActionButton("Thêm sản phẩm", AddButton_Click, "#D7A86E", ColorTranslator.FromHtml("#1F2937"), 150);
            _updateButton = CreateActionButton("Cập nhật giá", UpdateButton_Click, "#FFF8F0", ColorTranslator.FromHtml("#3E2723"), 150);
            _topSellingButton = CreateActionButton("Top bán chạy", TopSellingButton_Click, "#D7A86E", ColorTranslator.FromHtml("#1F2937"), 150);
            _revenueButton = CreateActionButton("Doanh thu sản phẩm", RevenueButton_Click, "#FFF8F0", ColorTranslator.FromHtml("#3E2723"), 180);
            _refreshButton = CreateActionButton("Làm mới", RefreshButton_Click, "#FFF8F0", ColorTranslator.FromHtml("#3E2723"), 140);

            _statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Danh sách sản phẩm đang được lấy từ database TASOHA Coffee.",
                Font = new Font("Segoe UI", 10F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#6B7280"),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };

            InitializeLayout();

            Load += ProductForm_Load;
            Shown += ProductForm_Shown;
        }

        private void InitializeLayout()
        {
            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = ColorTranslator.FromHtml("#F5EFE6"),
                Padding = new Padding(18)
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 122F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));

            rootLayout.Controls.Add(CreateHeader(), 0, 0);
            rootLayout.Controls.Add(CreateProductInfoSection(), 0, 1);
            rootLayout.Controls.Add(CreateSearchAndActionsSection(), 0, 2);
            rootLayout.Controls.Add(CreateGridSection(), 0, 3);
            rootLayout.Controls.Add(CreateAnalysisSection(), 0, 4);

            Controls.Add(rootLayout);
        }

        private Control CreateHeader()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#5D4037"),
                Padding = new Padding(24, 16, 24, 12),
                Margin = new Padding(0, 0, 0, 12)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));

            layout.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "QUẢN LÝ SẢN PHẨM",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            }, 0, 0);

            layout.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Quản lý danh mục sản phẩm bán tại TASOHA Coffee",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#F5EFE6"),
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0, 2, 0, 0)
            }, 0, 1);

            panel.Controls.Add(layout);
            return panel;
        }

        private Control CreateProductInfoSection()
        {
            var panel = CreateCardPanel(new Padding(18));

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.Controls.Add(CreateSectionTitle("1. Thông tin sản phẩm"), 0, 0);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 3,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));

            content.Controls.Add(CreateFieldLabel("Mã sản phẩm"), 0, 0);
            content.Controls.Add(_maSPTextBox, 1, 0);
            content.Controls.Add(CreateFieldLabel("Đơn giá", 14), 2, 0);
            content.Controls.Add(_donGiaTextBox, 3, 0);

            content.Controls.Add(CreateFieldLabel("Tên sản phẩm"), 0, 1);
            content.Controls.Add(_tenSPTextBox, 1, 1);
            content.SetColumnSpan(_tenSPTextBox, 3);

            var helperLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Thêm sản phẩm bằng tên và đơn giá. Muốn cập nhật giá, hãy chọn sản phẩm trong bảng rồi sửa đơn giá.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#6B7280"),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };
            content.Controls.Add(helperLabel, 0, 2);
            content.SetColumnSpan(helperLabel, 2);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            buttonPanel.Controls.Add(_addButton);
            buttonPanel.Controls.Add(_updateButton);
            buttonPanel.Controls.Add(_refreshButton);
            content.Controls.Add(buttonPanel, 2, 2);
            content.SetColumnSpan(buttonPanel, 2);

            root.Controls.Add(content, 0, 1);
            panel.Controls.Add(root);
            return panel;
        }

        private Control CreateSearchAndActionsSection()
        {
            var panel = CreateCardPanel(new Padding(18));

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.Controls.Add(CreateSectionTitle("2. Tìm kiếm / tải dữ liệu"), 0, 0);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            _keywordTextBox.TextChanged += KeywordTextBox_TextChanged;
            content.Controls.Add(_keywordTextBox, 0, 0);
            content.Controls.Add(_loadButton, 1, 0);

            var analyticsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 4),
                Padding = new Padding(0)
            };
            analyticsPanel.Controls.Add(_topSellingButton);
            analyticsPanel.Controls.Add(_revenueButton);
            content.Controls.Add(analyticsPanel, 2, 0);

            content.Controls.Add(_statusLabel, 0, 1);
            content.SetColumnSpan(_statusLabel, 3);

            root.Controls.Add(content, 0, 1);
            panel.Controls.Add(root);
            return panel;
        }

        private Control CreateGridSection()
        {
            var panel = CreateCardPanel(new Padding(16));

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(CreateSectionTitle("3. Bảng danh sách sản phẩm"), 0, 0);
            root.Controls.Add(_productGrid, 0, 1);

            panel.Controls.Add(root);
            return panel;
        }

        private Control CreateAnalysisSection()
        {
            var panel = CreateCardPanel(new Padding(18, 14, 18, 14));
            panel.Margin = new Padding(0);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var titleLabel = CreateSectionTitle("4. Chức năng phân tích sản phẩm");
            layout.Controls.Add(titleLabel, 0, 0);
            layout.SetColumnSpan(titleLabel, 2);

            var noteLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Bạn có thể xem top bán chạy hoặc doanh thu từng sản phẩm. Kết quả sẽ hiển thị trực tiếp trên bảng phía trên.",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#3E2723"),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };
            layout.Controls.Add(noteLabel, 0, 1);

            var rightButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            var closeButton = CreateActionButton("Đóng", (_, _) => Close(), "#D7A86E", ColorTranslator.FromHtml("#1F2937"), 150);
            rightButtons.Controls.Add(closeButton);
            layout.Controls.Add(rightButtons, 1, 1);

            panel.Controls.Add(layout);
            return panel;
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
                _statusLabel.Text = "Đang hiển thị top 10 sản phẩm bán chạy nhất.";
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
                _statusLabel.Text = "Đang hiển thị doanh thu từng sản phẩm.";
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
                ResetForm();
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
            BindSelectedRowToInput();
        }

        private void ProductGrid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            ApplyGridFormatting();
            BindSelectedRowToInput();
        }

        private void KeywordTextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_productGrid.DataSource is not DataTable table)
            {
                return;
            }

            var keyword = _keywordTextBox.Text.Trim().Replace("'", "''");
            table.DefaultView.RowFilter = string.IsNullOrWhiteSpace(keyword)
                ? string.Empty
                : $"Convert(MaSP, 'System.String') LIKE '%{keyword}%' OR Convert(TenSP, 'System.String') LIKE '%{keyword}%'";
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
                _statusLabel.Text = "Tài khoản bán hàng chỉ được xem danh sách sản phẩm để hỗ trợ thao tác POS.";
            }
        }

        private void LoadProducts()
        {
            _productGrid.DataSource = _productService.GetAllProducts();
            _statusLabel.Text = "Đang hiển thị toàn bộ danh sách sản phẩm.";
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

        private void ResetForm()
        {
            ClearInputs();
            _keywordTextBox.Clear();
            LoadProducts();
        }

        private void BindSelectedRowToInput()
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

        private void ApplyGridFormatting()
        {
            foreach (DataGridViewColumn column in _productGrid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            SetHeaderIfExists("MaSP", "Mã sản phẩm");
            SetHeaderIfExists("TenSP", "Tên sản phẩm");
            SetHeaderIfExists("DonGia", "Đơn giá");
            SetHeaderIfExists("TongSoLuong", "Tổng số lượng");
            SetHeaderIfExists("XepHang", "Xếp hạng");
            SetHeaderIfExists("DoanhThu", "Doanh thu");
            SetHeaderIfExists("TyLeDoanhThu", "Tỷ lệ doanh thu");

            FormatMoneyColumnIfExists("DonGia");
            FormatMoneyColumnIfExists("DoanhThu");
            FormatNumberColumnIfExists("TongSoLuong");
            FormatPercentColumnIfExists("TyLeDoanhThu");
        }

        private void SetHeaderIfExists(string columnName, string headerText)
        {
            if (_productGrid.Columns.Contains(columnName))
            {
                _productGrid.Columns[columnName].HeaderText = headerText;
            }
        }

        private void FormatMoneyColumnIfExists(string columnName)
        {
            if (_productGrid.Columns.Contains(columnName))
            {
                _productGrid.Columns[columnName].DefaultCellStyle.Format = "N0";
                _productGrid.Columns[columnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void FormatNumberColumnIfExists(string columnName)
        {
            if (_productGrid.Columns.Contains(columnName))
            {
                _productGrid.Columns[columnName].DefaultCellStyle.Format = "N0";
                _productGrid.Columns[columnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void FormatPercentColumnIfExists(string columnName)
        {
            if (_productGrid.Columns.Contains(columnName))
            {
                _productGrid.Columns[columnName].DefaultCellStyle.Format = "N2";
                _productGrid.Columns[columnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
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

        private static Panel CreateCardPanel(Padding padding)
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = padding,
                Margin = new Padding(0, 0, 0, 12),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private static Label CreateSectionTitle(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#3E2723"),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };
        }

        private static Label CreateFieldLabel(string text, int leftMargin = 0, int rightMargin = 10)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#3E2723"),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(leftMargin, 0, rightMargin, 0)
            };
        }

        private static TextBox CreateTextBox(bool readOnly = false)
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = readOnly,
                Margin = new Padding(0)
            };
        }

        private static Button CreateActionButton(string text, EventHandler onClick, string backColorHex, Color foreColor, int width = 140)
        {
            var button = new Button
            {
                AutoSize = false,
                Width = width,
                Height = 38,
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml(backColorHex),
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 0, 0, 0),
                Anchor = AnchorStyles.Right
            };
            button.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#8D6E63");
            button.FlatAppearance.BorderSize = backColorHex == "#5D4037" ? 0 : 1;
            button.Click += onClick;
            return button;
        }

        private static DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#5D4037");
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#E8D9C5");
            grid.DefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#1F2937");
            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFF8F0");
            grid.RowTemplate.Height = 34;

            return grid;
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
