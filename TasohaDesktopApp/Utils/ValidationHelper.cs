using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace TasohaDesktopApp.Utils
{
    public static class ValidationHelper
    {
        public static bool IsEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static bool IsPositiveDecimal(string value, out decimal result)
        {
            return decimal.TryParse(value?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out result) && result > 0;
        }

        public static bool IsPositiveInt(string value, out int result)
        {
            return int.TryParse(value?.Trim(), out result) && result > 0;
        }

        public static bool IsValidPercent(decimal value)
        {
            return value >= 0m && value <= 100m;
        }

        public static bool IsValidPhone(string value)
        {
            var trimmed = value?.Trim() ?? string.Empty;
            return !string.IsNullOrWhiteSpace(trimmed) &&
                   (trimmed.Length is 10 or 11) &&
                   trimmed.All(char.IsDigit);
        }

        public static bool IsDateRangeValid(DateTime fromDate, DateTime toDate)
        {
            return fromDate.Date <= toDate.Date;
        }

        public static bool IsNotFutureDate(DateTime date)
        {
            return date.Date <= DateTime.Today;
        }

        public static bool HasRequiredText(TextBox textBox, string message)
        {
            if (!IsEmpty(textBox.Text))
            {
                return true;
            }

            MessageBox.Show(
                message,
                "Thong bao",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            textBox.Focus();
            return false;
        }
    }
}
