using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Models;
using TasohaDesktopApp.Services;
using TasohaDesktopApp.Utils;
using ProductModel = TasohaDesktopApp.Models.Product;

namespace TasohaDesktopApp.Forms.Sales
{
    public class SalesForm : Form
    {
        private readonly SalesService _salesService;
        private readonly BindingSource _cartBindingSource;
        private readonly List<CartItem> _cartItems;
        private readonly List<ProductModel> _products;
        private readonly Label _headerTitleLabel;
        private readonly Label _headerSubtitleLabel;
        private readonly Label _productSectionTitleLabel;
        private readonly Label _cartSectionTitleLabel;
        private readonly Label _clockLabel;
        private readonly TextBox _searchTextBox;
        private readonly FlowLayoutPanel _productFlowPanel;
        private readonly Label _emptyProductsLabel;
        private readonly DataGridView _cartGrid;
        private readonly Label _emptyCartLabel;
        private readonly TextBox _maHDTextBox;
        private readonly TextBox _maNVTextBox;
        private readonly ComboBox _paymentComboBox;
        private readonly TextBox _chietKhauTextBox;
        private readonly Label _subtotalLabel;
        private readonly Label _totalLabel;
        private readonly System.Windows.Forms.Timer _clockTimer;
        private string? _temporaryInvoiceCode;
        private bool _showingRealInvoiceCode;

        public SalesForm()
        {
            _salesService = new SalesService();
            _cartItems = new List<CartItem>();
            _products = new List<ProductModel>();
            _cartBindingSource = new BindingSource();
            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var targetWidth = Math.Max(1200, (int)(workingArea.Width * 0.7));
            var targetHeight = Math.Max(760, (int)(workingArea.Height * 0.82));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TASOHA COFFEE POS - Bán hàng";
            ClientSize = new Size(
                Math.Min(targetWidth, Math.Max(1200, workingArea.Width - 32)),
                Math.Min(targetHeight, Math.Max(760, workingArea.Height - 32)));
            MinimumSize = new Size(1200, 750);
            BackColor = ColorTranslator.FromHtml("#F5EFE6");

            _headerTitleLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                Text = "TASOHA COFFEE POS",
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, 4)
            };

            _headerSubtitleLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.WhiteSmoke,
                Text = $"Người dùng: {Session.Username} - Vai trò: {GetRoleDisplayName()}",
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };

            _productSectionTitleLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#1F2937"),
                Text = "Danh sách sản phẩm",
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(8, 0, 0, 8)
            };

            _cartSectionTitleLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#1F2937"),
                Text = "Hóa đơn hiện tại",
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(8, 0, 0, 8)
            };

            _clockLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleRight,
                Margin = new Padding(0),
            };

            _searchTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Tìm sản phẩm theo tên...",
            };
            _searchTextBox.TextChanged += (_, _) => RenderProductCards();

            _productFlowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = ColorTranslator.FromHtml("#FFF8F0"),
                Padding = new Padding(8),
                WrapContents = true,
            };

            _emptyProductsLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#6B7280"),
                Text = "Chưa có sản phẩm",
                Visible = false,
                Margin = new Padding(12),
            };
            _productFlowPanel.Controls.Add(_emptyProductsLabel);

            _cartGrid = CreateCartGrid();
            _emptyCartLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#6B7280"),
                Text = "Chưa có sản phẩm trong hóa đơn." + Environment.NewLine + "Hãy chọn món từ danh sách bên trái.",
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White,
                Visible = true
            };
            _maHDTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Text = "Chưa tạo"
            };
            _maNVTextBox = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Ví dụ: NV00000001" };
            _maNVTextBox.TextChanged += (_, _) => UpdateInvoiceCodePreview();
            _paymentComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _paymentComboBox.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            _paymentComboBox.SelectedIndex = 0;

            _chietKhauTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = "0"
            };

            _subtotalLabel = CreateSummaryLabel("Tạm tính: 0 VNĐ");
            _totalLabel = CreateSummaryLabel("Tổng tiền: 0 VNĐ");

            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (_, _) => UpdateClock();

            InitializeUI();
            UiTheme.ApplyFormTheme(this, "TASOHA COFFEE POS - Bán hàng");
            UiTheme.StyleMoneyLabel(_subtotalLabel);
            UiTheme.StyleMoneyLabel(_totalLabel);
            ApplyPosVisualPolish();

            Load += SalesForm_Load;
            Shown += SalesForm_Shown;
            FormClosed += (_, _) => _clockTimer.Stop();
        }

        private void InitializeUI()
        {
            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                Padding = new Padding(0)
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            rootLayout.Controls.Add(CreateHeader(), 0, 0);
            rootLayout.Controls.Add(CreateBody(), 0, 1);

            Controls.Add(rootLayout);
        }

        private Control CreateHeader()
        {
            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                BackColor = ColorTranslator.FromHtml("#5D4037"),
                Padding = new Padding(28, 18, 28, 18),
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 74F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));

            var titlePanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            titlePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            titlePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            titlePanel.Controls.Add(_headerTitleLabel, 0, 0);
            titlePanel.Controls.Add(_headerSubtitleLabel, 0, 1);

            header.Controls.Add(titlePanel, 0, 0);
            header.Controls.Add(_clockLabel, 1, 0);

            return header;
        }

        private Control CreateBody()
        {
            var bodyLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(16),
                BackColor = ColorTranslator.FromHtml("#F5EFE6")
            };
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));

            bodyLayout.Controls.Add(CreateProductsPanel(), 0, 0);
            bodyLayout.Controls.Add(CreateCartPanel(), 1, 0);
            return bodyLayout;
        }

        private Control CreateProductsPanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                BackColor = ColorTranslator.FromHtml("#FFF8F0"),
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(18, 18, 18, 16)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            panel.Controls.Add(_productSectionTitleLabel, 0, 0);

            panel.Controls.Add(_searchTextBox, 0, 1);
            panel.Controls.Add(_productFlowPanel, 0, 2);
            return panel;
        }

        private Control CreateCartPanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 10,
                BackColor = Color.White,
                Padding = new Padding(18, 18, 18, 16)
            };

            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));   // title
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // cart grid
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));   // quantity buttons below cart grid
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));   // invoice code
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));   // staff id
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));   // payment method
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));   // discount
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));   // subtotal
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));   // total
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));   // checkout

            panel.Controls.Add(_cartSectionTitleLabel, 0, 0);
            panel.Controls.Add(CreateCartGridHost(), 0, 1);
            panel.Controls.Add(CreateCartActions(), 0, 2);
            panel.Controls.Add(CreateLabeledInput("Mã hóa đơn", _maHDTextBox), 0, 3);
            panel.Controls.Add(CreateLabeledInput("Mã NV", _maNVTextBox), 0, 4);
            panel.Controls.Add(CreateLabeledInput("PT thanh toán", _paymentComboBox), 0, 5);
            panel.Controls.Add(CreateLabeledInput("Chiết khấu (%)", _chietKhauTextBox), 0, 6);
            panel.Controls.Add(_subtotalLabel, 0, 7);
            panel.Controls.Add(_totalLabel, 0, 8);
            panel.Controls.Add(CreateCheckoutActions(), 0, 9);

            return panel;
        }

        private Control CreateCartGridHost()
        {
            var host = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 4, 0, 8)
            };

            host.Controls.Add(_cartGrid);
            host.Controls.Add(_emptyCartLabel);
            _emptyCartLabel.BringToFront();

            return host;
        }

        private Control CreateCartActions()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(0, 8, 0, 6),
                BackColor = Color.White
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            var increaseButton = CreateActionButton("+ Tăng SL", (_, _) => IncreaseSelectedItem(), 0, ColorTranslator.FromHtml("#D7A86E"), ColorTranslator.FromHtml("#1F2937"));
            var decreaseButton = CreateActionButton("- Giảm SL", (_, _) => DecreaseSelectedItem(), 0, ColorTranslator.FromHtml("#FFF8F0"), ColorTranslator.FromHtml("#3E2723"));
            var removeButton = CreateActionButton("Xóa món", (_, _) => RemoveSelectedItem(), 0, ColorTranslator.FromHtml("#B44A46"), Color.White);

            foreach (var button in new[] { increaseButton, decreaseButton, removeButton })
            {
                button.Dock = DockStyle.Fill;
                button.Height = 42;
                button.MinimumSize = new Size(0, 40);
                button.Margin = new Padding(6, 0, 6, 0);
            }

            panel.Controls.Add(increaseButton, 0, 0);
            panel.Controls.Add(decreaseButton, 1, 0);
            panel.Controls.Add(removeButton, 2, 0);

            return panel;
        }

        private Control CreateCheckoutActions()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 10, 0, 0),
                Padding = new Padding(8, 8, 8, 0)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var checkoutButton = CreateActionButton("Thanh toán", (_, _) => Checkout(), 0, ColorTranslator.FromHtml("#5D4037"), Color.White);
            var clearButton = CreateActionButton("Làm mới giỏ", (_, _) => ClearCart(), 0);
            var closeButton = CreateActionButton("Đóng", (_, _) => Close(), 0, ColorTranslator.FromHtml("#B44A46"), Color.White);

            foreach (var button in new[] { checkoutButton, clearButton, closeButton })
            {
                button.Dock = DockStyle.Fill;
                button.Margin = new Padding(6, 0, 6, 0);
                button.Height = 42;
                button.MinimumSize = new Size(0, 42);
            }

            panel.Controls.Add(checkoutButton, 0, 0);
            panel.Controls.Add(clearButton, 1, 0);
            panel.Controls.Add(closeButton, 2, 0);

            return panel;
        }

        private Control CreateLabeledInput(string labelText, Control inputControl)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Margin = new Padding(0, 6, 0, 6),
                Padding = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            layout.Controls.Add(new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                ForeColor = ColorTranslator.FromHtml("#1F2937"),
                Text = labelText,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(4, 0, 10, 0)
            }, 0, 0);
            inputControl.Margin = new Padding(0);
            layout.Controls.Add(inputControl, 1, 0);

            return layout;
        }

        private DataGridView CreateCartGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenSP",
                HeaderText = "Sản phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuong",
                HeaderText = "SL",
                Width = 55
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGia",
                HeaderText = "Đơn giá",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            grid.CellFormatting += (_, e) =>
            {
                if (e.Value == null)
                {
                    return;
                }

                var propertyName = grid.Columns[e.ColumnIndex].DataPropertyName;
                if ((propertyName == "DonGia" || propertyName == "ThanhTien") && decimal.TryParse(e.Value.ToString(), out var money))
                {
                    e.Value = FormatHelper.FormatMoney(money);
                    e.FormattingApplied = true;
                }
            };

            return grid;
        }

        private Button CreateActionButton(string text, EventHandler onClick, int width, Color? backColor = null, Color? foreColor = null)
        {
            var button = new Button
            {
                Text = text,
                Width = width > 0 ? width : 0,
                Height = 40,
                Dock = width > 0 ? DockStyle.None : DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor ?? ColorTranslator.FromHtml("#FFF8F0"),
                ForeColor = foreColor ?? ColorTranslator.FromHtml("#3E2723"),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 0, 6, 0),
                Anchor = AnchorStyles.None
            };
            button.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#8D6E63");
            button.Click += onClick;
            return button;
        }

        private void ApplyPosVisualPolish()
        {
            _headerTitleLabel.ForeColor = Color.White;
            _headerTitleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            _headerSubtitleLabel.ForeColor = Color.WhiteSmoke;
            _headerSubtitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            _clockLabel.ForeColor = Color.WhiteSmoke;
            _clockLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            _clockLabel.Padding = new Padding(0, 14, 0, 0);

            _productSectionTitleLabel.ForeColor = UiTheme.CoffeeDark;
            _cartSectionTitleLabel.ForeColor = UiTheme.CoffeeDark;
            _productSectionTitleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            _cartSectionTitleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);

            _cartGrid.Margin = new Padding(0, 4, 0, 0);
            _cartGrid.ColumnHeadersHeight = 40;
            _cartGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _cartGrid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            _cartGrid.RowTemplate.Height = 32;
        }

        private void SalesForm_Shown(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVNhapHang)
            {
                MessageBox.Show(this, "Bạn không có quyền sử dụng chức năng bán hàng.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private void SalesForm_Load(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVNhapHang)
            {
                return;
            }

            try
            {
                LoadProducts();
                RefreshCart();
                UpdateClock();
                _clockTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            _products.Clear();
            var productTable = _salesService.LoadProducts();
            foreach (DataRow row in productTable.Rows)
            {
                _products.Add(new ProductModel
                {
                    MaSP = row["MaSP"].ToString()?.Trim() ?? string.Empty,
                    TenSP = row["TenSP"].ToString() ?? string.Empty,
                    DonGia = row["DonGia"] == DBNull.Value ? 0m : Convert.ToDecimal(row["DonGia"])
                });
            }

            RenderProductCards();
        }

        private void RenderProductCards()
        {
            _productFlowPanel.SuspendLayout();
            _productFlowPanel.Controls.Clear();

            var keyword = _searchTextBox.Text.Trim();
            var visibleProducts = string.IsNullOrWhiteSpace(keyword)
                ? _products
                : _products.Where(p => p.TenSP.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

            if (visibleProducts.Count == 0)
            {
                _emptyProductsLabel.Visible = true;
                _productFlowPanel.Controls.Add(_emptyProductsLabel);
            }
            else
            {
                _emptyProductsLabel.Visible = false;
                foreach (var product in visibleProducts)
                {
                    _productFlowPanel.Controls.Add(CreateProductCard(product));
                }
            }

            _productFlowPanel.ResumeLayout();
        }

        private Control CreateProductCard(ProductModel product)
        {
            var card = new Panel
            {
                Width = 200,
                Height = 122,
                Margin = new Padding(10),
                Padding = new Padding(12),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = product
            };

            var nameLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#1F2937"),
                Text = product.TenSP
            };

            var priceLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#5D4037"),
                Text = FormatHelper.FormatMoney(product.DonGia)
            };

            var hintLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 22,
                ForeColor = ColorTranslator.FromHtml("#6B7280"),
                Text = "Click để thêm vào giỏ"
            };

            void AddProductHandler(object? sender, EventArgs e) => AddProductToCart(product);

            card.Click += AddProductHandler;
            nameLabel.Click += AddProductHandler;
            priceLabel.Click += AddProductHandler;
            hintLabel.Click += AddProductHandler;

            void MouseEnterHandler(object? sender, EventArgs e)
            {
                card.BackColor = ColorTranslator.FromHtml("#FFF8F0");
            }

            void MouseLeaveHandler(object? sender, EventArgs e)
            {
                card.BackColor = Color.White;
            }

            card.MouseEnter += MouseEnterHandler;
            card.MouseLeave += MouseLeaveHandler;
            nameLabel.MouseEnter += MouseEnterHandler;
            priceLabel.MouseEnter += MouseEnterHandler;
            hintLabel.MouseEnter += MouseEnterHandler;

            card.Controls.Add(hintLabel);
            card.Controls.Add(priceLabel);
            card.Controls.Add(nameLabel);

            return card;
        }

        private void AddProductToCart(ProductModel product)
        {
            var existingItem = _cartItems.FirstOrDefault(item => item.MaSP == product.MaSP);
            if (existingItem == null)
            {
                _cartItems.Add(new CartItem
                {
                    MaSP = product.MaSP,
                    TenSP = product.TenSP,
                    DonGia = product.DonGia,
                    SoLuong = 1
                });
            }
            else
            {
                existingItem.SoLuong += 1;
            }

            RefreshCart();
        }

        private void IncreaseSelectedItem()
        {
            var item = GetSelectedCartItem();
            if (item == null)
            {
                return;
            }

            item.SoLuong += 1;
            RefreshCart();
            ReselectItem(item.MaSP);
        }

        private void DecreaseSelectedItem()
        {
            var item = GetSelectedCartItem();
            if (item == null)
            {
                return;
            }

            item.SoLuong -= 1;
            if (item.SoLuong <= 0)
            {
                _cartItems.Remove(item);
            }

            RefreshCart();
        }

        private void RemoveSelectedItem()
        {
            var item = GetSelectedCartItem();
            if (item == null)
            {
                return;
            }

            _cartItems.Remove(item);
            RefreshCart();
        }

        private CartItem? GetSelectedCartItem()
        {
            var selectedItem = _cartGrid.CurrentRow?.DataBoundItem as CartItem;
            if (selectedItem == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một món trong hóa đơn trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            return _cartItems.FirstOrDefault(item => item.MaSP == selectedItem.MaSP);
        }

        private void RefreshCart()
        {
            _cartBindingSource.DataSource = null;
            _cartBindingSource.DataSource = _cartItems.Select(item => new CartItem
            {
                MaSP = item.MaSP,
                TenSP = item.TenSP,
                DonGia = item.DonGia,
                SoLuong = item.SoLuong
            }).ToList();

            _cartGrid.DataSource = _cartBindingSource;
            _emptyCartLabel.Visible = _cartItems.Count == 0;
            if (_emptyCartLabel.Visible)
            {
                _emptyCartLabel.BringToFront();
            }
            else
            {
                _cartGrid.BringToFront();
            }

            _subtotalLabel.Text = $"Tạm tính: {FormatHelper.FormatMoney(CalculateSubtotal())}";
            _totalLabel.Text = $"Tổng tiền: {FormatHelper.FormatMoney(CalculateTotal())}";
        }

        private decimal CalculateSubtotal()
        {
            return _cartItems.Sum(item => item.ThanhTien);
        }

        private decimal CalculateTotal()
        {
            var subtotal = CalculateSubtotal();
            if (!decimal.TryParse(_chietKhauTextBox.Text.Trim(), out var discountPercent) || discountPercent < 0 || discountPercent > 100)
            {
                discountPercent = 0;
            }

            var discountAmount = subtotal * (discountPercent / 100m);
            return subtotal - discountAmount;
        }

        private void Checkout()
        {
            try
            {
                if (_cartItems.Count == 0)
                {
                    MessageBox.Show(this, "Vui lòng chọn ít nhất một sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(_maNVTextBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng nhập mã nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _maNVTextBox.Focus();
                    return;
                }

                var discountText = _chietKhauTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(discountText))
                {
                    discountText = "0";
                    _chietKhauTextBox.Text = "0";
                }

                if (!decimal.TryParse(discountText, out var chietKhau) || chietKhau < 0 || chietKhau > 100)
                {
                    MessageBox.Show(this, "Chiết khấu phải nằm trong khoảng từ 0 đến 100.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _chietKhauTextBox.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(_paymentComboBox.Text))
                {
                    MessageBox.Show(this, "Vui lòng chọn phương thức thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _paymentComboBox.Focus();
                    return;
                }

                var maHD = _salesService.CreateInvoice(DateTime.Today, _paymentComboBox.Text.Trim(), chietKhau, _maNVTextBox.Text.Trim());
                _showingRealInvoiceCode = true;
                _maHDTextBox.Text = maHD;

                foreach (var item in _cartItems)
                {
                    _salesService.AddInvoiceDetail(maHD, item.MaSP, item.SoLuong);
                }

                var total = _salesService.GetInvoiceTotal(maHD);

                MessageBox.Show(
                    this,
                    $"Thanh toán thành công.{Environment.NewLine}Mã hóa đơn: {maHD}{Environment.NewLine}Tổng tiền: {FormatHelper.FormatMoney(total)}",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearCart(resetInvoiceCode: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearCart(bool resetInvoiceCode = true)
        {
            _cartItems.Clear();
            _maNVTextBox.Clear();
            _chietKhauTextBox.Text = "0";
            if (resetInvoiceCode)
            {
                _temporaryInvoiceCode = null;
                _showingRealInvoiceCode = false;
                _maHDTextBox.Text = "Chưa tạo";
            }
            if (_paymentComboBox.Items.Count > 0)
            {
                _paymentComboBox.SelectedIndex = 0;
            }

            RefreshCart();
        }

        private void UpdateInvoiceCodePreview()
        {
            if (_showingRealInvoiceCode)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(_maNVTextBox.Text))
            {
                _temporaryInvoiceCode = null;
                _maHDTextBox.Text = "Chưa tạo";
                return;
            }

            _temporaryInvoiceCode ??= _salesService.GetNextInvoiceCodePreview();
            _maHDTextBox.Text = _temporaryInvoiceCode;
        }

        private void ReselectItem(string maSP)
        {
            foreach (DataGridViewRow row in _cartGrid.Rows)
            {
                if (row.DataBoundItem is CartItem item && item.MaSP == maSP)
                {
                    row.Selected = true;
                    _cartGrid.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void UpdateClock()
        {
            _clockLabel.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
        }

        private Label CreateSummaryLabel(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#1F2937"),
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private string GetRoleDisplayName()
        {
            return Session.Role switch
            {
                UserRole.Admin => "Admin",
                UserRole.QuanLy => "Quản lý",
                UserRole.NVBanHang => "Nhân viên bán hàng",
                UserRole.NVNhapHang => "Nhân viên nhập hàng",
                _ => "Không xác định"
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
