using System;
using System.Drawing;
using System.Windows.Forms;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Forms.Employee;
using TasohaDesktopApp.Forms.Material;
using TasohaDesktopApp.Forms.Product;
using TasohaDesktopApp.Forms.Purchase;
using TasohaDesktopApp.Forms.Report;
using TasohaDesktopApp.Forms.Sales;
using TasohaDesktopApp.Forms.Supplier;

namespace TasohaDesktopApp.Forms.Main
{
    public class MainForm : Form
    {
        private readonly Panel _productCard;
        private readonly Panel _salesCard;
        private readonly Panel _purchaseCard;
        private readonly Panel _reportCard;
        private readonly Panel _employeeCard;
        private readonly Panel _supplierCard;
        private readonly Panel _materialCard;
        private readonly Button _logoutButton;

        public MainForm()
        {
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TASOHA COFFEE MANAGEMENT";
            MinimumSize = new Size(1120, 760);
            BackColor = ColorTranslator.FromHtml("#F5EFE6");

            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var targetWidth = Math.Max(MinimumSize.Width, (int)(workingArea.Width * 0.78));
            var targetHeight = Math.Max(MinimumSize.Height, (int)(workingArea.Height * 0.84));
            ClientSize = new Size(
                Math.Min(targetWidth, Math.Max(MinimumSize.Width, workingArea.Width - 32)),
                Math.Min(targetHeight, Math.Max(MinimumSize.Height, workingArea.Height - 32)));

            _productCard = CreateFeatureCard(
                "☕ Quản lý sản phẩm",
                "Xem danh sách, cập nhật và tra cứu sản phẩm phục vụ bán hàng.",
                "Mở sản phẩm",
                () => new ProductForm().ShowDialog(this));

            _salesCard = CreateFeatureCard(
                "🧾 POS bán hàng / Hóa đơn",
                "Bán hàng tại quầy, quản lý giỏ hàng và thanh toán hóa đơn.",
                "Mở POS",
                () => new SalesForm().ShowDialog(this));

            _purchaseCard = CreateFeatureCard(
                "📦 Nhập nguyên liệu",
                "Tạo phiếu nhập, thêm chi tiết và theo dõi chi phí nhập hàng.",
                "Mở phiếu nhập",
                () => new PurchaseForm().ShowDialog(this));

            _reportCard = CreateFeatureCard(
                "📈 Báo cáo doanh thu",
                "Xem doanh thu, chi phí, lợi nhuận và tổng kết kinh doanh.",
                "Mở báo cáo",
                () => new ReportForm().ShowDialog(this));

            _employeeCard = CreateFeatureCard(
                "👥 Quản lý nhân viên",
                "Tra cứu nhân viên, cập nhật thông tin và xem doanh thu theo nhân viên.",
                "Mở nhân viên",
                () => new EmployeeForm().ShowDialog(this));

            _supplierCard = CreateFeatureCard(
                "🏪 Nhà cung cấp",
                "Quản lý thông tin nhà cung cấp và hỗ trợ tra cứu nhanh.",
                "Mở nhà cung cấp",
                () => new SupplierForm().ShowDialog(this));

            _materialCard = CreateFeatureCard(
                "🌱 Quản lý nguyên liệu",
                "Theo dõi nguyên liệu, lịch sử nhập và nguyên liệu nhập nhiều nhất.",
                "Mở nguyên liệu",
                () => new MaterialForm().ShowDialog(this));

            _logoutButton = new Button
            {
                AutoSize = false,
                Width = 150,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#3E2723"),
                ForeColor = Color.White,
                Text = "Đăng xuất",
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0),
            };
            _logoutButton.FlatAppearance.BorderSize = 0;
            _logoutButton.Click += (_, _) => Logout();

            InitializeLayout();
            ApplyRolePermissions();
        }

        private void InitializeLayout()
        {
            Controls.Clear();

            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = ColorTranslator.FromHtml("#F5EFE6"),
                Padding = new Padding(18)
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 172F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            rootLayout.Controls.Add(CreateHeader(), 0, 0);
            rootLayout.Controls.Add(CreateFeatureArea(), 0, 1);

            Controls.Add(rootLayout);
        }

        private Control CreateHeader()
        {
            var headerContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#5D4037"),
                Padding = new Padding(32, 18, 32, 18),
                Margin = new Padding(0, 0, 0, 16)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            var titleLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            titleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            titleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            titleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            titleLayout.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                Text = "TASOHA COFFEE MANAGEMENT",
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            }, 0, 0);

            titleLayout.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#FFF8F0"),
                Text = $"Xin chào: {Session.Username}",
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0, 2, 0, 0)
            }, 0, 1);

            titleLayout.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#F5EFE6"),
                Text = $"Vai trò: {GetRoleDisplayName(Session.Role)}",
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0)
            }, 0, 2);

            var rightLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            rightLayout.Controls.Add(_logoutButton, 0, 1);

            layout.Controls.Add(titleLayout, 0, 0);
            layout.Controls.Add(rightLayout, 1, 0);

            headerContainer.Controls.Add(layout);
            return headerContainer;
        }

        private Control CreateFeatureArea()
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#FFF8F0"),
                Padding = new Padding(18),
                Margin = new Padding(0)
            };

            container.Controls.Add(CreateFeatureCards());
            return container;
        }

        private Control CreateFeatureCards()
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Padding = new Padding(4),
            };

            flow.Controls.Add(_salesCard);
            flow.Controls.Add(_purchaseCard);
            flow.Controls.Add(_productCard);
            flow.Controls.Add(_reportCard);
            flow.Controls.Add(_employeeCard);
            flow.Controls.Add(_supplierCard);
            flow.Controls.Add(_materialCard);
            return flow;
        }

        private Panel CreateFeatureCard(string title, string description, string buttonText, Action onClick)
        {
            var card = new Panel
            {
                Width = 328,
                Height = 180,
                BackColor = Color.White,
                Margin = new Padding(12),
                Padding = new Padding(18),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            var titleLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#3E2723"),
                Text = title,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };

            var descriptionLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColorTranslator.FromHtml("#6B7280"),
                Text = description,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0)
            };

            var openButton = new Button
            {
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#D7A86E"),
                ForeColor = ColorTranslator.FromHtml("#1F2937"),
                Text = buttonText,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
                Cursor = Cursors.Hand,
                Margin = new Padding(0)
            };
            openButton.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#8D6E63");
            openButton.FlatAppearance.BorderSize = 1;

            openButton.Click += (_, _) => onClick();
            card.Click += (_, _) => onClick();
            titleLabel.Click += (_, _) => onClick();
            descriptionLabel.Click += (_, _) => onClick();

            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(descriptionLabel, 0, 1);
            layout.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(0) }, 0, 2);
            layout.Controls.Add(openButton, 0, 3);

            card.Controls.Add(layout);
            return card;
        }

        private void ApplyRolePermissions()
        {
            _productCard.Visible = false;
            _salesCard.Visible = false;
            _purchaseCard.Visible = false;
            _reportCard.Visible = false;
            _employeeCard.Visible = false;
            _supplierCard.Visible = false;
            _materialCard.Visible = false;
            _logoutButton.Visible = true;

            switch (Session.Role)
            {
                case UserRole.Admin:
                case UserRole.QuanLy:
                    _productCard.Visible = true;
                    _salesCard.Visible = true;
                    _purchaseCard.Visible = true;
                    _reportCard.Visible = true;
                    _employeeCard.Visible = true;
                    _supplierCard.Visible = true;
                    _materialCard.Visible = true;
                    break;

                case UserRole.NVBanHang:
                    _productCard.Visible = true;
                    _salesCard.Visible = true;
                    break;

                case UserRole.NVNhapHang:
                    _purchaseCard.Visible = true;
                    _supplierCard.Visible = true;
                    _materialCard.Visible = true;
                    break;
            }
        }

        private void Logout()
        {
            Session.Clear();
            DialogResult = DialogResult.Retry;
            Close();
        }

        private static string GetRoleDisplayName(UserRole role)
        {
            return role switch
            {
                UserRole.Admin => "Admin",
                UserRole.QuanLy => "Quản lý",
                UserRole.NVBanHang => "Nhân viên bán hàng",
                UserRole.NVNhapHang => "Nhân viên nhập hàng",
                _ => "Unknown",
            };
        }
    }
}
