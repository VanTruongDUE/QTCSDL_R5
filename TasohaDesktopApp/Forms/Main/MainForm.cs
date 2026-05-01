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
using TasohaDesktopApp.Utils;

namespace TasohaDesktopApp.Forms.Main
{
    public class MainForm : Form
    {
        private readonly Button _productButton;
        private readonly Button _salesButton;
        private readonly Button _purchaseButton;
        private readonly Button _reportButton;
        private readonly Button _employeeButton;
        private readonly Button _supplierButton;
        private readonly Button _materialButton;
        private readonly Button _logoutButton;

        public MainForm()
        {
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(980, 680);
            MinimumSize = new Size(940, 640);

            UiTheme.ApplyFormTheme(this, "TASOHA COFFEE MANAGEMENT");

            _productButton = CreateMenuButton("☕ Quản lý sản phẩm", () => new ProductForm().ShowDialog(this));
            _salesButton = CreateMenuButton("🧾 POS bán hàng / Hóa đơn", () => new SalesForm().ShowDialog(this));
            _purchaseButton = CreateMenuButton("📦 Nhập nguyên liệu", () => new PurchaseForm().ShowDialog(this));
            _reportButton = CreateMenuButton("📈 Báo cáo doanh thu", () => new ReportForm().ShowDialog(this));
            _employeeButton = CreateMenuButton("👥 Quản lý nhân viên", () => new EmployeeForm().ShowDialog(this));
            _supplierButton = CreateMenuButton("🏪 Nhà cung cấp", () => new SupplierForm().ShowDialog(this));
            _materialButton = CreateMenuButton("🧪 Quản lý nguyên liệu", () => new MaterialForm().ShowDialog(this));
            _logoutButton = CreateMenuButton("Đăng xuất", Logout, true);

            Controls.Add(BuildRootLayout());
            ApplyRolePermissions();
        }

        private Control BuildRootLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                Padding = new Padding(0),
                BackColor = UiTheme.CreamBackground
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildMenuGrid(), 0, 1);
            root.Controls.Add(BuildFooter(), 0, 2);

            return root;
        }

        private Control BuildHeader()
        {
            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CoffeeDark,
                Padding = new Padding(28, 22, 28, 18)
            };

            var title = new Label
            {
                Dock = DockStyle.Top,
                Height = 42,
                Text = "TASOHA COFFEE MANAGEMENT",
                Font = UiTheme.TitleFont,
                ForeColor = UiTheme.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var subtitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Text = $"Xin chào {Session.Username} | Vai trò: {GetRoleDisplayName(Session.Role)}",
                Font = UiTheme.NormalFont,
                ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleLeft
            };

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            return header;
        }

        private Control BuildMenuGrid()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(24),
                BackColor = UiTheme.CreamBackground
            };

            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            for (var i = 0; i < 4; i++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            }

            grid.Controls.Add(WrapCard(_productButton), 0, 0);
            grid.Controls.Add(WrapCard(_salesButton), 1, 0);
            grid.Controls.Add(WrapCard(_purchaseButton), 0, 1);
            grid.Controls.Add(WrapCard(_reportButton), 1, 1);
            grid.Controls.Add(WrapCard(_employeeButton), 0, 2);
            grid.Controls.Add(WrapCard(_supplierButton), 1, 2);
            grid.Controls.Add(WrapCard(_materialButton), 0, 3);
            grid.Controls.Add(WrapCard(_logoutButton), 1, 3);

            return grid;
        }

        private Control BuildFooter()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CreamBackground
            };
        }

        private static Panel WrapCard(Button button)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(12),
                Padding = new Padding(0),
                BackColor = UiTheme.CreamBackground
            };

            button.Dock = DockStyle.Fill;
            button.Height = 92;
            panel.Controls.Add(button);
            return panel;
        }

        private Button CreateMenuButton(string text, System.Action onClick, bool isLogout = false)
        {
            var button = new Button
            {
                Text = text,
                Margin = new Padding(0),
                Padding = new Padding(18, 12, 18, 12),
                TextAlign = ContentAlignment.MiddleLeft
            };

            if (isLogout)
            {
                UiTheme.StyleDangerButton(button);
            }
            else
            {
                UiTheme.StyleSecondaryButton(button);
            }

            button.Click += (_, _) => onClick();
            return button;
        }

        private void ApplyRolePermissions()
        {
            _productButton.Visible = false;
            _salesButton.Visible = false;
            _purchaseButton.Visible = false;
            _reportButton.Visible = false;
            _employeeButton.Visible = false;
            _supplierButton.Visible = false;
            _materialButton.Visible = false;
            _logoutButton.Visible = true;

            switch (Session.Role)
            {
                case UserRole.Admin:
                case UserRole.QuanLy:
                    _productButton.Visible = true;
                    _salesButton.Visible = true;
                    _purchaseButton.Visible = true;
                    _reportButton.Visible = true;
                    _employeeButton.Visible = true;
                    _supplierButton.Visible = true;
                    _materialButton.Visible = true;
                    break;
                case UserRole.NVBanHang:
                    _productButton.Visible = true;
                    _salesButton.Visible = true;
                    break;
                case UserRole.NVNhapHang:
                    _purchaseButton.Visible = true;
                    _supplierButton.Visible = true;
                    _materialButton.Visible = true;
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
                _ => "Không xác định",
            };
        }
    }
}
