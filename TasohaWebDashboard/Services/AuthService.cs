using Microsoft.Data.SqlClient;
using TasohaWebDashboard.Core;
using TasohaWebDashboard.Data;

namespace TasohaWebDashboard.Services;

public class AuthService
{
    private readonly DbConnectionFactory _dbConnectionFactory;

    public AuthService(DbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public bool TryLogin(string username, string password, out string errorMessage, out string connectionString)
    {
        errorMessage = string.Empty;
        connectionString = string.Empty;

        if (string.IsNullOrWhiteSpace(username))
        {
            errorMessage = "Vui long nhap ten dang nhap.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            errorMessage = "Vui long nhap mat khau.";
            return false;
        }

        try
        {
            connectionString = _dbConnectionFactory.BuildConnectionString(username.Trim(), password);
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            connectionString = string.Empty;
            return false;
        }
    }

    public UserRole DetectRole(string username)
    {
        var normalized = (username ?? string.Empty).Replace("_", string.Empty).Trim().ToLowerInvariant();

        return normalized switch
        {
            "admintasoha" => UserRole.Admin,
            "quanlytasoha" => UserRole.QuanLy,
            "nvbanhang" => UserRole.NVBanHang,
            "nvnhaphang" => UserRole.NVNhapHang,
            _ => UserRole.Unknown
        };
    }

    public bool CanAccessWeb(UserRole role)
    {
        return role is UserRole.Admin or UserRole.QuanLy;
    }
}
