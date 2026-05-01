using System;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Data;

namespace TasohaDesktopApp.Services
{
    public class AuthService
    {
        private readonly DbConnectionFactory _dbConnectionFactory = new DbConnectionFactory();

        public bool TryLogin(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                errorMessage = "Vui lòng nhập tên đăng nhập";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Vui lòng nhập mật khẩu";
                return false;
            }

            try
            {
                var connectionString = _dbConnectionFactory.BuildConnectionString(username.Trim(), password);

                using var connection = new SqlConnection(connectionString);
                connection.Open();

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public UserRole DetectRole(string username)
        {
            var normalizedUsername = NormalizeUsername(username);

            return normalizedUsername switch
            {
                "admintasoha" => UserRole.Admin,
                "quanlytasoha" => UserRole.QuanLy,
                "nvbanhang" => UserRole.NVBanHang,
                "nvnhaphang" => UserRole.NVNhapHang,
                _ => UserRole.Unknown,
            };
        }

        public string BuildConnectionString(string username, string password)
        {
            return _dbConnectionFactory.BuildConnectionString(username, password);
        }

        private static string NormalizeUsername(string username)
        {
            return username.Replace("_", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Trim()
                .ToLowerInvariant();
        }
    }
}
