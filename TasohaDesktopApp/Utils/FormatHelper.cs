using System;
using System.Globalization;

namespace TasohaDesktopApp.Utils
{
    public static class FormatHelper
    {
        public static string FormatMoney(decimal value)
        {
            return $"{value.ToString("N0", CultureInfo.InvariantCulture)} VNĐ";
        }

        public static string FormatNumber(int value)
        {
            return value.ToString("N0", CultureInfo.InvariantCulture);
        }

        public static string FormatDecimal(decimal value)
        {
            return value.ToString("N0", CultureInfo.InvariantCulture);
        }

        public static string FormatPercent(decimal value)
        {
            return $"{value.ToString("N2", CultureInfo.InvariantCulture)}%";
        }

        public static string FormatDate(DateTime value)
        {
            return value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
    }
}
