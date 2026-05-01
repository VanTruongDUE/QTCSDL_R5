using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TasohaDesktopApp.Utils
{
    public static class MessageHelper
    {
        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowDatabaseError(Exception ex)
        {
            ShowError(BuildDatabaseErrorMessage(ex));
        }

        public static void ShowPermissionDenied(string featureName)
        {
            ShowWarning($"Bạn không có quyền sử dụng chức năng {featureName}.");
        }

        public static void ShowPlaceholder(IWin32Window? owner = null)
        {
            MessageBox.Show(
                owner,
                "Chức năng này sẽ được kết nối database ở bước sau.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static string BuildDatabaseErrorMessage(Exception ex)
        {
            if (ex is SqlException sqlException)
            {
                if (sqlException.Number is 53 or 26 or -1 or 2 or 4060)
                {
                    return "Không thể kết nối đến SQL Server."
                           + Environment.NewLine + Environment.NewLine
                           + $"Chi tiết: {sqlException.Message}";
                }

                if (sqlException.Number == 229)
                {
                    return "Tài khoản hiện tại không có quyền thực hiện thao tác này."
                           + Environment.NewLine + Environment.NewLine
                           + $"Chi tiết: {sqlException.Message}";
                }

                return sqlException.Message;
            }

            return ex.Message;
        }
    }
}
