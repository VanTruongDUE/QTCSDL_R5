using System.Drawing;
using System.Windows.Forms;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Forms.Main;
using TasohaDesktopApp.Services;
using TasohaDesktopApp.Utils;

namespace TasohaDesktopApp.Forms.Auth
{
    public class LoginForm : Form
    {
        private readonly TextBox _usernameTextBox;
        private readonly TextBox _passwordTextBox;
        private readonly AuthService _authService;
        private bool _autoLoginAttempted;

        public LoginForm()
        {
            _authService = new AuthService();

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Tasoha Desktop App";
            ClientSize = new Size(520, 340);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var titleLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point),
                Text = "TASOHA COFFEE",
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
            };

            var subtitleLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                Text = "Hệ thống quản lý quán cà phê",
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
            };

            _usernameTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Nhập tên đăng nhập",
            };

            _passwordTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Nhập mật khẩu",
                PasswordChar = '*',
            };

            var loginButton = new Button
            {
                AutoSize = true,
                Text = "Đăng nhập",
                Width = 120,
            };
            loginButton.Click += LoginButton_Click;

            var exitButton = new Button
            {
                AutoSize = true,
                Text = "Thoát",
                Width = 120,
            };
            exitButton.Click += (_, _) => Close();

            AcceptButton = loginButton;
            CancelButton = exitButton;

            var inputLayout = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                AutoSize = true,
                Padding = new Padding(20, 10, 20, 10),
            };
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            inputLayout.Controls.Add(CreateFieldLabel("Tên đăng nhập"), 0, 0);
            inputLayout.Controls.Add(_usernameTextBox, 1, 0);
            inputLayout.Controls.Add(CreateFieldLabel("Mật khẩu"), 0, 1);
            inputLayout.Controls.Add(_passwordTextBox, 1, 1);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(20, 10, 20, 20),
            };
            buttonPanel.Controls.Add(exitButton);
            buttonPanel.Controls.Add(loginButton);

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            rootLayout.Controls.Add(titleLabel, 0, 0);
            rootLayout.Controls.Add(subtitleLabel, 0, 1);
            rootLayout.Controls.Add(inputLayout, 0, 2);
            rootLayout.Controls.Add(buttonPanel, 0, 3);

            Controls.Add(rootLayout);
            Shown += LoginForm_Shown;
        }

        private void LoginForm_Shown(object? sender, System.EventArgs e)
        {
            if (!AppConfig.AutoLoginEnabled || _autoLoginAttempted)
            {
                return;
            }

            _autoLoginAttempted = true;
            _usernameTextBox.Text = AppConfig.AutoLoginUsername;
            _passwordTextBox.Text = AppConfig.AutoLoginPassword;

            PerformLogin(AppConfig.AutoLoginUsername, AppConfig.AutoLoginPassword, false);
        }

        private void LoginButton_Click(object? sender, System.EventArgs e)
        {
            var username = _usernameTextBox.Text.Trim();
            var password = _passwordTextBox.Text;

            if (!ValidationHelper.HasRequiredText(_usernameTextBox, "Vui lòng nhập tên đăng nhập"))
            {
                return;
            }

            if (!ValidationHelper.HasRequiredText(_passwordTextBox, "Vui lòng nhập mật khẩu"))
            {
                return;
            }

            PerformLogin(username, password, true);
        }

        private void PerformLogin(string username, string password, bool showFailureMessage)
        {
            if (!_authService.TryLogin(username, password, out var errorMessage))
            {
                if (showFailureMessage)
                {
                    MessageBox.Show(
                        this,
                        "Đăng nhập thất bại. Vui lòng kiểm tra tài khoản, mật khẩu hoặc quyền truy cập database."
                        + System.Environment.NewLine
                        + System.Environment.NewLine
                        + $"Chi tiết lỗi: {errorMessage}",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                return;
            }

            var role = _authService.DetectRole(username);
            if (role == UserRole.Unknown)
            {
                MessageBox.Show(
                    this,
                    "Tài khoản đăng nhập được SQL Server nhưng chưa được khai báo vai trò trong ứng dụng.",
                    "Chưa xác định vai trò",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Session.Username = username;
            Session.Password = password;
            Session.Role = role;
            Session.ConnectionString = _authService.BuildConnectionString(username, password);

            Hide();

            using var mainForm = new MainForm();
            var result = mainForm.ShowDialog(this);

            if (result == DialogResult.Retry)
            {
                _passwordTextBox.Clear();
                Show();
                Activate();
                _usernameTextBox.Focus();
                return;
            }

            Close();
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 8, 12, 8),
            };
        }
    }
}
