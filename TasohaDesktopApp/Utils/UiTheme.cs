using System.Drawing;
using System.Windows.Forms;

namespace TasohaDesktopApp.Utils
{
    public static class UiTheme
    {
        public static readonly Color CoffeeDark = ColorTranslator.FromHtml("#3E2723");
        public static readonly Color Coffee = ColorTranslator.FromHtml("#5D4037");
        public static readonly Color CoffeeLight = ColorTranslator.FromHtml("#8D6E63");
        public static readonly Color CreamBackground = ColorTranslator.FromHtml("#F5EFE6");
        public static readonly Color CreamLight = ColorTranslator.FromHtml("#FFF8F0");
        public static readonly Color Caramel = ColorTranslator.FromHtml("#D7A86E");
        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#1F2937");
        public static readonly Color TextSecondary = ColorTranslator.FromHtml("#6B7280");
        public static readonly Color White = Color.White;
        public static readonly Color Danger = ColorTranslator.FromHtml("#A94442");

        public static readonly Font TitleFont = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font HeaderFont = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font NormalFont = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font ButtonFont = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);

        public static void ApplyFormTheme(Form form, string title)
        {
            form.Text = title;
            form.Font = NormalFont;
            form.BackColor = CreamBackground;
            StyleControlsRecursive(form.Controls);
        }

        public static void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Coffee;
            button.ForeColor = White;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = CoffeeLight;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = CreamLight;
            button.ForeColor = CoffeeDark;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleDangerButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Danger;
            button.ForeColor = White;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StylePanel(Panel panel)
        {
            panel.BackColor = CreamLight;
        }

        public static void StyleGroupBox(GroupBox groupBox)
        {
            groupBox.Font = HeaderFont;
            groupBox.ForeColor = CoffeeDark;
            groupBox.BackColor = CreamLight;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = ColorTranslator.FromHtml("#E7D8C7");
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = CoffeeDark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = CoffeeDark;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = White;
            grid.DefaultCellStyle.BackColor = White;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = NormalFont;
            grid.DefaultCellStyle.SelectionBackColor = Caramel;
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FBF5ED");
        }

        public static void StyleTitleLabel(Label label)
        {
            label.Font = TitleFont;
            label.ForeColor = CoffeeDark;
        }

        public static void StyleMoneyLabel(Label label)
        {
            label.Font = HeaderFont;
            label.ForeColor = CoffeeDark;
        }

        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = White;
            textBox.ForeColor = TextPrimary;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = NormalFont;
        }

        public static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = White;
            comboBox.ForeColor = TextPrimary;
            comboBox.Font = NormalFont;
        }

        private static void StyleControlsRecursive(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                switch (control)
                {
                    case Label label:
                        label.ForeColor = TextPrimary;
                        if (label.Font.Size >= 15F)
                        {
                            StyleTitleLabel(label);
                        }
                        break;
                    case Button button:
                        StyleButtonByMeaning(button);
                        break;
                    case TextBox textBox:
                        StyleTextBox(textBox);
                        break;
                    case ComboBox comboBox:
                        StyleComboBox(comboBox);
                        break;
                    case DataGridView grid:
                        StyleDataGridView(grid);
                        break;
                    case GroupBox groupBox:
                        StyleGroupBox(groupBox);
                        break;
                    case FlowLayoutPanel flowPanel:
                        flowPanel.BackColor = CreamLight;
                        break;
                    case TableLayoutPanel table:
                        if (table.Parent is Form)
                        {
                            table.BackColor = CreamBackground;
                        }
                        break;
                    case Panel panel:
                        StylePanel(panel);
                        break;
                }

                if (control.HasChildren)
                {
                    StyleControlsRecursive(control.Controls);
                }
            }
        }

        private static void StyleButtonByMeaning(Button button)
        {
            var text = button.Text.ToLowerInvariant();
            if (text.Contains("đóng") || text.Contains("dang xuat") || text.Contains("đăng xuất"))
            {
                StyleDangerButton(button);
                return;
            }

            if (text.Contains("xóa"))
            {
                StyleDangerButton(button);
                return;
            }

            if (text.Contains("thanh toán") || text.Contains("xem báo cáo") || text.Contains("tạo") || text.Contains("thêm"))
            {
                StylePrimaryButton(button);
                return;
            }

            StyleSecondaryButton(button);
        }
    }
}
