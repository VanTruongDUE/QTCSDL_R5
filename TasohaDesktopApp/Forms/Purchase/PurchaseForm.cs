using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Services;
using TasohaDesktopApp.Utils;

namespace TasohaDesktopApp.Forms.Purchase
{
    public class PurchaseForm : Form
    {
        private readonly PurchaseService _purchaseService;
        private readonly TextBox _maPNTextBox;
        private readonly DateTimePicker _ngayNhapPicker;
        private readonly ComboBox _maNCCComboBox;
        private readonly TextBox _maNVTextBox;
        private readonly ComboBox _paymentComboBox;
        private readonly TextBox _thueGTGTTextBox;
        private readonly TextBox _chietKhauTextBox;
        private readonly ComboBox _maNLComboBox;
        private readonly TextBox _soLuongTextBox;
        private readonly DataGridView _purchaseDetailsGrid;
        private readonly Label _totalLabel;
        private readonly Button _createPurchaseOrderButton;

        public PurchaseForm()
        {
            _purchaseService = new PurchaseService();
            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1180, (int)(workingArea.Width * 0.7)));
            var formHeight = Math.Min(workingArea.Height - 80, Math.Max(900, (int)(workingArea.Height * 0.82)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhập nguyên liệu";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1180, 900);

            _maPNTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
            };
            _ngayNhapPicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
            };
            _maNCCComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
            };
            _maNVTextBox = new TextBox { Dock = DockStyle.Fill };
            _paymentComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
            };
            _paymentComboBox.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            _paymentComboBox.SelectedIndex = 0;

            _thueGTGTTextBox = new TextBox { Dock = DockStyle.Fill, Text = "0" };
            _chietKhauTextBox = new TextBox { Dock = DockStyle.Fill, Text = "0" };
            _maNLComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
            };
            _soLuongTextBox = new TextBox { Dock = DockStyle.Fill };

            _createPurchaseOrderButton = new Button
            {
                AutoSize = true,
                Text = "Tạo PN / Lấy mã PN",
                Width = 170,
                Anchor = AnchorStyles.Right,
            };
            _createPurchaseOrderButton.Click += CreatePurchaseOrderButton_Click;

            _purchaseDetailsGrid = CreateGrid();
            _totalLabel = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point),
                Text = "Tổng tiền: 0 VNĐ",
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 460F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            rootLayout.Controls.Add(CreateTitleLabel("NHẬP NGUYÊN LIỆU"), 0, 0);
            rootLayout.Controls.Add(CreateTopSection(), 0, 1);
            rootLayout.Controls.Add(_purchaseDetailsGrid, 0, 2);
            rootLayout.Controls.Add(CreateBottomSection(), 0, 3);

            Controls.Add(rootLayout);
            UiTheme.ApplyFormTheme(this, "Nhập nguyên liệu");
            UiTheme.StyleMoneyLabel(_totalLabel);

            Load += PurchaseForm_Load;
            Shown += PurchaseForm_Shown;
        }

        private void PurchaseForm_Shown(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVBanHang)
            {
                MessageBox.Show(
                    this,
                    "Bạn không có quyền sử dụng chức năng nhập nguyên liệu.",
                    "Không có quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
            }
        }

        private void PurchaseForm_Load(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVBanHang)
            {
                return;
            }

            try
            {
                LoadMaterials();
                LoadSuppliers();
                RefreshPurchaseOrderDetails();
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

        private void CreatePurchaseOrderButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var maNCC = _maNCCComboBox.SelectedValue?.ToString()?.Trim() ?? string.Empty;
                var maNV = _maNVTextBox.Text.Trim();
                var ptThanhToan = _paymentComboBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(maNCC))
                {
                    MessageBox.Show(this, "Vui lòng chọn nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _maNCCComboBox.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(maNV))
                {
                    MessageBox.Show(this, "Vui lòng nhập mã nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _maNVTextBox.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(ptThanhToan))
                {
                    MessageBox.Show(this, "Vui lòng chọn phương thức thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _paymentComboBox.Focus();
                    return;
                }

                if (_ngayNhapPicker.Value.Date > DateTime.Today)
                {
                    MessageBox.Show(this, "Ngày nhập không được lớn hơn ngày hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _ngayNhapPicker.Focus();
                    return;
                }

                if (!decimal.TryParse(_thueGTGTTextBox.Text.Trim(), out var thueGTGT) || thueGTGT < 0 || thueGTGT > 100)
                {
                    MessageBox.Show(this, "Thuế GTGT phải là số từ 0 đến 100.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _thueGTGTTextBox.Focus();
                    return;
                }

                if (!decimal.TryParse(_chietKhauTextBox.Text.Trim(), out var chietKhau) || chietKhau < 0 || chietKhau > 100)
                {
                    MessageBox.Show(this, "Chiết khấu phải là số từ 0 đến 100.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _chietKhauTextBox.Focus();
                    return;
                }

                var maPN = _purchaseService.CreatePurchaseOrder(
                    _ngayNhapPicker.Value.Date,
                    thueGTGT,
                    ptThanhToan,
                    maNCC,
                    maNV,
                    chietKhau);

                _maPNTextBox.Text = maPN;
                SetPurchaseOrderInputsEnabled(false);
                RefreshPurchaseOrderDetails();
                UpdateTotalLabel();

                MessageBox.Show(
                    this,
                    $"Tạo phiếu nhập thành công. Mã phiếu nhập: {maPN}",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi tạo phiếu nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddDetailButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var maPN = _maPNTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(maPN))
                {
                    MessageBox.Show(this, "Vui lòng tạo hoặc nhập mã phiếu nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_maNLComboBox.SelectedValue == null || string.IsNullOrWhiteSpace(_maNLComboBox.SelectedValue.ToString()))
                {
                    MessageBox.Show(this, "Vui lòng chọn nguyên liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _maNLComboBox.Focus();
                    return;
                }

                if (!int.TryParse(_soLuongTextBox.Text.Trim(), out var soLuong) || soLuong <= 0)
                {
                    MessageBox.Show(this, "Số lượng phải là số nguyên lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _soLuongTextBox.Focus();
                    return;
                }

                var maNL = _maNLComboBox.SelectedValue.ToString()!;
                _purchaseService.AddPurchaseOrderDetail(maPN, maNL, soLuong);

                RefreshPurchaseOrderDetails();
                UpdateTotalLabel();
                _soLuongTextBox.Clear();

                MessageBox.Show(
                    this,
                    "Thêm chi tiết phiếu nhập thành công.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi thêm chi tiết phiếu nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CalculateTotalButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maPNTextBox.Text))
            {
                MessageBox.Show(this, "Vui lòng tạo hoặc nhập mã phiếu nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UpdateTotalLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi tính tổng tiền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            _maPNTextBox.Clear();
            _maNVTextBox.Clear();
            _thueGTGTTextBox.Text = "0";
            _chietKhauTextBox.Text = "0";
            _soLuongTextBox.Clear();
            _ngayNhapPicker.Value = DateTime.Today;

            if (_paymentComboBox.Items.Count > 0)
            {
                _paymentComboBox.SelectedIndex = 0;
            }

            if (_maNCCComboBox.Items.Count > 0)
            {
                _maNCCComboBox.SelectedIndex = 0;
            }

            if (_maNLComboBox.Items.Count > 0)
            {
                _maNLComboBox.SelectedIndex = 0;
            }

            _purchaseDetailsGrid.DataSource = null;
            _totalLabel.Text = "Tổng tiền: 0 VNĐ";
            SetPurchaseOrderInputsEnabled(true);
        }

        private void LoadMaterials()
        {
            var materials = _purchaseService.LoadMaterials();
            _maNLComboBox.DataSource = materials;
            _maNLComboBox.DisplayMember = "TenNL";
            _maNLComboBox.ValueMember = "MaNL";
            _maNLComboBox.SelectedIndex = materials.Rows.Count > 0 ? 0 : -1;
        }

        private void LoadSuppliers()
        {
            var suppliers = _purchaseService.LoadSuppliers();
            var uniqueSuppliers = suppliers.DefaultView.ToTable(true, "MaNCC", "TenNCC", "Sdt", "DiaChi");
            uniqueSuppliers.Columns.Add("SupplierDisplay", typeof(string), "MaNCC + ' - ' + TenNCC");

            _maNCCComboBox.DataSource = uniqueSuppliers;
            _maNCCComboBox.DisplayMember = "SupplierDisplay";
            _maNCCComboBox.ValueMember = "MaNCC";
            _maNCCComboBox.SelectedIndex = uniqueSuppliers.Rows.Count > 0 ? 0 : -1;
        }

        private void RefreshPurchaseOrderDetails()
        {
            if (string.IsNullOrWhiteSpace(_maPNTextBox.Text))
            {
                _purchaseDetailsGrid.DataSource = null;
                return;
            }

            var details = _purchaseService.GetPurchaseOrderDetails(_maPNTextBox.Text.Trim());
            _purchaseDetailsGrid.DataSource = details;
        }

        private void UpdateTotalLabel()
        {
            var total = _purchaseService.GetPurchaseOrderTotal(_maPNTextBox.Text.Trim());
            _totalLabel.Text = $"Tổng tiền: {total.ToString("N0", CultureInfo.InvariantCulture)} VNĐ";
        }

        private void SetPurchaseOrderInputsEnabled(bool enabled)
        {
            _ngayNhapPicker.Enabled = enabled;
            _maNCCComboBox.Enabled = enabled;
            _maNVTextBox.ReadOnly = !enabled;
            _paymentComboBox.Enabled = enabled;
            _thueGTGTTextBox.ReadOnly = !enabled;
            _chietKhauTextBox.ReadOnly = !enabled;
            _createPurchaseOrderButton.Enabled = enabled;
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

        private Control CreateTopSection()
        {
            var layout = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            layout.Controls.Add(CreatePurchaseGroup(), 0, 0);
            layout.Controls.Add(CreateDetailGroup(), 1, 0);
            return layout;
        }

        private Control CreatePurchaseGroup()
        {
            var groupBox = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Thông tin phiếu nhập",
            };

            var layout = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            layout.Controls.Add(CreateFieldLabel("Mã PN"), 0, 0);
            layout.Controls.Add(_maPNTextBox, 1, 0);
            layout.Controls.Add(CreateFieldLabel("Ngày nhập"), 0, 1);
            layout.Controls.Add(_ngayNhapPicker, 1, 1);
            layout.Controls.Add(CreateFieldLabel("Nhà cung cấp"), 0, 2);
            layout.Controls.Add(_maNCCComboBox, 1, 2);
            layout.Controls.Add(CreateFieldLabel("Mã NV"), 0, 3);
            layout.Controls.Add(_maNVTextBox, 1, 3);
            layout.Controls.Add(CreateFieldLabel("PT thanh toán"), 0, 4);
            layout.Controls.Add(_paymentComboBox, 1, 4);
            layout.Controls.Add(CreateFieldLabel("Thuế GTGT"), 0, 5);
            layout.Controls.Add(_thueGTGTTextBox, 1, 5);
            layout.Controls.Add(CreateFieldLabel("Chiết khấu"), 0, 6);
            layout.Controls.Add(_chietKhauTextBox, 1, 6);
            layout.Controls.Add(_createPurchaseOrderButton, 1, 7);

            groupBox.Controls.Add(layout);
            return groupBox;
        }

        private Control CreateDetailGroup()
        {
            var groupBox = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Chi tiết phiếu nhập",
            };

            var layout = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            var addButton = new Button
            {
                AutoSize = true,
                Text = "Thêm chi tiết",
                Width = 140,
                Anchor = AnchorStyles.Right,
            };
            addButton.Click += AddDetailButton_Click;

            layout.Controls.Add(CreateFieldLabel("Mã NL"), 0, 0);
            layout.Controls.Add(_maNLComboBox, 1, 0);
            layout.Controls.Add(CreateFieldLabel("Số lượng"), 0, 1);
            layout.Controls.Add(_soLuongTextBox, 1, 1);
            layout.Controls.Add(addButton, 1, 2);

            groupBox.Controls.Add(layout);
            return groupBox;
        }

        private static DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
            };

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaPN",
                HeaderText = "MaPN",
                Name = "MaPN",
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaNL",
                HeaderText = "MaNL",
                Name = "MaNL",
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenNL",
                HeaderText = "TenNL",
                Name = "TenNL",
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuong",
                HeaderText = "SoLuong",
                Name = "SoLuong",
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThanhTien",
                HeaderText = "ThanhTien",
                Name = "ThanhTien",
            });

            return grid;
        }

        private Control CreateBottomSection()
        {
            var layout = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
            };

            var closeButton = new Button
            {
                AutoSize = true,
                Text = "Đóng",
                Width = 130,
            };
            closeButton.Click += (_, _) => Close();

            var refreshButton = new Button
            {
                AutoSize = true,
                Text = "Làm mới",
                Width = 130,
            };
            refreshButton.Click += RefreshButton_Click;

            var calculateTotalButton = new Button
            {
                AutoSize = true,
                Text = "Tính tổng tiền",
                Width = 130,
            };
            calculateTotalButton.Click += CalculateTotalButton_Click;

            buttonPanel.Controls.Add(closeButton);
            buttonPanel.Controls.Add(refreshButton);
            buttonPanel.Controls.Add(calculateTotalButton);

            layout.Controls.Add(_totalLabel, 0, 0);
            layout.Controls.Add(buttonPanel, 1, 0);
            return layout;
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
