using System;
using System.Drawing;
using System.Windows.Forms;

namespace TasohaDesktopApp.Utils
{
    public static class PassphrasePromptDialog
    {
        public static bool ShowPrompt(IWin32Window owner, out string passphrase)
        {
            using var dialog = new Form
            {
                Text = "Xác thực giải mã",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(420, 150),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 1,
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var label = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Nhập mật khẩu giải mã",
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                PasswordChar = '●',
            };

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0),
            };

            var confirmButton = new Button
            {
                Text = "Xác nhận",
                AutoSize = true,
                DialogResult = DialogResult.OK,
            };
            var cancelButton = new Button
            {
                Text = "Hủy",
                AutoSize = true,
                DialogResult = DialogResult.Cancel,
            };

            buttonPanel.Controls.Add(confirmButton);
            buttonPanel.Controls.Add(cancelButton);

            layout.Controls.Add(label, 0, 0);
            layout.Controls.Add(textBox, 0, 1);
            layout.Controls.Add(buttonPanel, 0, 2);

            dialog.AcceptButton = confirmButton;
            dialog.CancelButton = cancelButton;
            dialog.Controls.Add(layout);

            if (dialog.ShowDialog(owner) != DialogResult.OK)
            {
                passphrase = string.Empty;
                return false;
            }

            passphrase = textBox.Text;
            return true;
        }
    }
}
