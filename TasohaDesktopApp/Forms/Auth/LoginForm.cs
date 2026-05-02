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
            Text = "Đăng nhập - TASOHA COFFEE";
            ClientSize = new Size(700, 500);
            MinimumSize = new Size(700, 500);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = UiTheme.CreamBackground;

            _usernameTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Nhập tên đăng nhập",
                Margin = new Padding(0),
            };

            _passwordTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Nhập mật khẩu",
                PasswordChar = '●',
                Margin = new Padding(0),
            };

            var loginButton = new Button
            {
                AutoSize = false,
                Width = 150,
                Height = 40,
                Text = "Đăng nhập",
                Margin = new Padding(0),
            };
            loginButton.Click += LoginButton_Click;

            var exitButton = new Button
            {
                AutoSize = false,
                Width = 120,
                Height = 40,
                Text = "Thoát",
                Margin = new Padding(0),
            };
            exitButton.Click += (_, _) => Close();

            AcceptButton = loginButton;
            CancelButton = exitButton;

            var rootPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(28),
                BackColor = UiTheme.CreamBackground,
            };

            var loginCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CreamLight,
                Padding = new Padding(32, 28, 32, 28),
                BorderStyle = BorderStyle.FixedSingle,
            };

            var cardLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                BackColor = Color.Transparent,
            };
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));

            var titleLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = UiTheme.CoffeeDark,
                Text = "TASOHA COFFEE",
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0),
            };

            var subtitleLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = UiTheme.TextSecondary,
                Text = "Hệ thống quản lý quán cà phê",
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0),
            };

            var noteLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = UiTheme.TextSecondary,
                Text = "Đăng nhập bằng tài khoản SQL Server đã được phân quyền.",
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0),
            };

            var inputCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(18, 16, 18, 16),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(24, 0, 24, 0),
            };

            var inputLayout = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
            };
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            inputLayout.Controls.Add(CreateFieldLabel("Tên đăng nhập"), 0, 0);
            inputLayout.Controls.Add(_usernameTextBox, 1, 0);
            inputLayout.Controls.Add(CreateFieldLabel("Mật khẩu"), 0, 1);
            inputLayout.Controls.Add(_passwordTextBox, 1, 1);
            inputCard.Controls.Add(inputLayout);

            var spacer = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 1,
                BackColor = Color.Transparent,
            };

            var buttonPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                Margin = new Padding(24, 0, 24, 0),
                BackColor = Color.Transparent,
            };
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));

            UiTheme.StylePrimaryButton(loginButton);
            UiTheme.StyleSecondaryButton(exitButton);

            exitButton.Anchor = AnchorStyles.Right;
            loginButton.Anchor = AnchorStyles.Right;

            buttonPanel.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 0);
            buttonPanel.Controls.Add(exitButton, 1, 0);
            buttonPanel.Controls.Add(loginButton, 2, 0);

            cardLayout.Controls.Add(titleLabel, 0, 0);
            cardLayout.Controls.Add(subtitleLabel, 0, 1);
            cardLayout.Controls.Add(spacer, 0, 2);
            cardLayout.Controls.Add(inputCard, 0, 3);
            cardLayout.Controls.Add(noteLabel, 0, 4);
            cardLayout.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 5);
            cardLayout.Controls.Add(buttonPanel, 0, 6);

            loginCard.Controls.Add(cardLayout);
            rootPanel.Controls.Add(loginCard);
            Controls.Add(rootPanel);

            UiTheme.StyleTextBox(_usernameTextBox);
            UiTheme.StyleTextBox(_passwordTextBox);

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
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 12, 0),
                ForeColor = UiTheme.TextPrimary,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point),
            };
        }
    }
}
