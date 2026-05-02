using System;
using System.Drawing;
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
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1180, (int)(workingArea.Width * 0.72)));
            var formHeight = Math.Min(workingArea.Height - 80, Math.Max(860, (int)(workingArea.Height * 0.84)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhập nguyên liệu";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1180, 860);
            BackColor = ColorTranslator.FromHtml("#F5EFE6");

            _maPNTextBox = CreateTextBox(true);
            _ngayNhapPicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Value = DateTime.Today,
                Margin = new Padding(0)
            };
            _maNCCComboBox = CreateComboBox();
            _maNVTextBox = CreateTextBox();
            _paymentComboBox = CreateComboBox();
            _paymentComboBox.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            _paymentComboBox.SelectedIndex = 0;

            _thueGTGTTextBox = CreateTextBox();
            _thueGTGTTextBox.Text = "0";
            _chietKhauTextBox = CreateTextBox();
            _chietKhauTextBox.Text = "0";
            _maNLComboBox = CreateComboBox();
            _soLuongTextBox = CreateTextBox();

            _createPurchaseOrderButton = CreateActionButton("Tạo phiếu nhập", CreatePurchaseOrderButton_Click, "#5D4037", Color.White);
            _purchaseDetailsGrid = CreateGrid();
            _totalLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#3E2723"),
                Text = "Tổng tiền phiếu nhập: 0 VNĐ",
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };

            InitializeLayout();

            Load += PurchaseForm_Load;
            Shown += PurchaseForm_Shown;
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
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 270F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 98F));

            rootLayout.Controls.Add(CreateHeader(), 0, 0);
            rootLayout.Controls.Add(CreatePurchaseInfoSection(), 0, 1);
            rootLayout.Controls.Add(CreateDetailSection(), 0, 2);
            rootLayout.Controls.Add(CreateGridSection(), 0, 3);
            rootLayout.Controls.Add(CreateBottomSection(), 0, 4);

            Controls.Add(rootLayout);
        }

        private Control CreateHeader()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#5D4037"),
                Padding = new Padding(24, 14, 24, 12),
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
                Text = "NHẬP NGUYÊN LIỆU",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            }, 0, 0);

            layout.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Lập phiếu nhập nguyên liệu từ nhà cung cấp",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#F5EFE6"),
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0, 2, 0, 0)
            }, 0, 1);

            panel.Controls.Add(layout);
            return panel;
        }

        private Control CreatePurchaseInfoSection()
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

            root.Controls.Add(CreateSectionTitle("1. Thông tin phiếu nhập"), 0, 0);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 5,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 0)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 172F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (var i = 0; i < 4; i++)
            {
                content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            }
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            content.Controls.Add(CreateFieldLabel("Mã phiếu nhập"), 0, 0);
            content.Controls.Add(_maPNTextBox, 1, 0);
            content.Controls.Add(CreateFieldLabel("Ngày nhập", 18), 2, 0);
            content.Controls.Add(_ngayNhapPicker, 3, 0);

            content.Controls.Add(CreateFieldLabel("Nhà cung cấp"), 0, 1);
            content.Controls.Add(_maNCCComboBox, 1, 1);
            content.Controls.Add(CreateFieldLabel("Mã nhân viên", 18), 2, 1);
            content.Controls.Add(_maNVTextBox, 3, 1);

            content.Controls.Add(CreateFieldLabel("Phương thức thanh toán"), 0, 2);
            content.Controls.Add(_paymentComboBox, 1, 2);
            content.Controls.Add(CreateFieldLabel("Thuế GTGT", 18), 2, 2);
            content.Controls.Add(_thueGTGTTextBox, 3, 2);

            content.Controls.Add(CreateFieldLabel("Chiết khấu"), 0, 3);
            content.Controls.Add(_chietKhauTextBox, 1, 3);

            var noteLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Tạo phiếu nhập trước, sau đó mới thêm chi tiết nguyên liệu.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#6B7280"),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };
            content.Controls.Add(noteLabel, 0, 4);
            content.SetColumnSpan(noteLabel, 3);
            content.Controls.Add(_createPurchaseOrderButton, 3, 4);

            root.Controls.Add(content, 0, 1);
            panel.Controls.Add(root);
            return panel;
        }

        private Control CreateDetailSection()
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

            root.Controls.Add(CreateSectionTitle("2. Chi tiết phiếu nhập"), 0, 0);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 0)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));

            content.Controls.Add(CreateFieldLabel("Nguyên liệu"), 0, 0);
            content.Controls.Add(_maNLComboBox, 1, 0);
            content.Controls.Add(CreateFieldLabel("Số lượng", 12), 2, 0);
            content.Controls.Add(_soLuongTextBox, 3, 0);

            var addButtonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };

            var addButton = CreateActionButton("Thêm chi tiết", AddDetailButton_Click, "#D7A86E", ColorTranslator.FromHtml("#1F2937"));
            addButton.Width = 150;
            addButtonPanel.Controls.Add(addButton);

            content.Controls.Add(addButtonPanel, 4, 0);
            content.SetRowSpan(addButtonPanel, 2);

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

            root.Controls.Add(CreateSectionTitle("3. Bảng chi tiết phiếu nhập"), 0, 0);
            root.Controls.Add(_purchaseDetailsGrid, 0, 1);

            panel.Controls.Add(root);
            return panel;
        }

        private Control CreateBottomSection()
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
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var bottomTitle = CreateSectionTitle("4. Tổng tiền và thao tác cuối");
            layout.Controls.Add(bottomTitle, 0, 0);
            layout.SetColumnSpan(bottomTitle, 2);
            layout.Controls.Add(_totalLabel, 0, 1);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 0),
                Margin = new Padding(0, 0, 0, 0)
            };

            var closeButton = CreateActionButton("Đóng", (_, _) => Close(), "#D7A86E", ColorTranslator.FromHtml("#1F2937"));
            var refreshButton = CreateActionButton("Làm mới", RefreshButton_Click, "#FFF8F0", ColorTranslator.FromHtml("#3E2723"));
            var calculateTotalButton = CreateActionButton("Tính tổng tiền", CalculateTotalButton_Click, "#5D4037", Color.White);

            calculateTotalButton.Width = 150;
            refreshButton.Width = 150;
            closeButton.Width = 150;

            buttonPanel.Controls.Add(closeButton);
            buttonPanel.Controls.Add(refreshButton);
            buttonPanel.Controls.Add(calculateTotalButton);

            layout.Controls.Add(buttonPanel, 1, 1);

            panel.Controls.Add(layout);
            return panel;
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
                LoadInitialData();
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

        private void LoadInitialData()
        {
            LoadMaterials();
            LoadSuppliers();
            LoadPurchaseOrderDetails();
            UpdateTotal();
        }

        private void CreatePurchaseOrderButton_Click(object? sender, EventArgs e)
        {
            CreatePurchaseOrder();
        }

        private void CreatePurchaseOrder()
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
                LoadPurchaseOrderDetails();
                UpdateTotal();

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
            AddPurchaseOrderDetail();
        }

        private void AddPurchaseOrderDetail()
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

                LoadPurchaseOrderDetails();
                UpdateTotal();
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
                UpdateTotal();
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
            ResetForm();
        }

        private void ResetForm()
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
            _totalLabel.Text = "Tổng tiền phiếu nhập: 0 VNĐ";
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

        private void LoadPurchaseOrderDetails()
        {
            if (string.IsNullOrWhiteSpace(_maPNTextBox.Text))
            {
                _purchaseDetailsGrid.DataSource = null;
                return;
            }

            var details = _purchaseService.GetPurchaseOrderDetails(_maPNTextBox.Text.Trim());
            _purchaseDetailsGrid.DataSource = details;
        }

        private void UpdateTotal()
        {
            if (string.IsNullOrWhiteSpace(_maPNTextBox.Text))
            {
                _totalLabel.Text = "Tổng tiền phiếu nhập: 0 VNĐ";
                return;
            }

            var total = _purchaseService.GetPurchaseOrderTotal(_maPNTextBox.Text.Trim());
            _totalLabel.Text = $"Tổng tiền phiếu nhập: {FormatMoney(total)}";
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

        private static ComboBox CreateComboBox()
        {
            return new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0)
            };
        }

        private static Button CreateActionButton(string text, EventHandler onClick, string backColorHex, Color foreColor)
        {
            var button = new Button
            {
                AutoSize = false,
                Width = 150,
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
                AutoGenerateColumns = false,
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

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaPN",
                HeaderText = "Mã phiếu nhập",
                Name = "MaPN",
                FillWeight = 18F
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaNL",
                HeaderText = "Mã nguyên liệu",
                Name = "MaNL",
                FillWeight = 18F
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenNL",
                HeaderText = "Tên nguyên liệu",
                Name = "TenNL",
                FillWeight = 28F
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuong",
                HeaderText = "Số lượng",
                Name = "SoLuong",
                FillWeight = 16F,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền",
                Name = "ThanhTien",
                FillWeight = 20F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            return grid;
        }

        private static string FormatMoney(decimal value)
        {
            return FormatHelper.FormatMoney(value);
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
