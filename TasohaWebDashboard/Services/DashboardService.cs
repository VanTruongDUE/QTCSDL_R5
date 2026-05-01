using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using TasohaWebDashboard.Core;
using TasohaWebDashboard.Data;
using TasohaWebDashboard.Models;

namespace TasohaWebDashboard.Services;

public class DashboardService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly StoredProcedureExecutor _executor;

    public DashboardService(IHttpContextAccessor httpContextAccessor, StoredProcedureExecutor executor)
    {
        _httpContextAccessor = httpContextAccessor;
        _executor = executor;
    }

    public DashboardViewModel GetDashboardSummary(DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        var fromDate = (tuNgay ?? DateTime.Today.AddDays(-6)).Date;
        var toDate = (denNgay ?? DateTime.Today).Date;

        if (fromDate > toDate)
        {
            fromDate = DateTime.Today.AddDays(-6).Date;
            toDate = DateTime.Today.Date;
        }

        var model = new DashboardViewModel
        {
            Username = GetSessionValue(WebSessionKeys.Username),
            Role = GetSessionValue(WebSessionKeys.Role),
            TuNgay = fromDate,
            DenNgay = toDate,
            TotalProducts = ConvertToInt(_executor.ExecuteScalar(GetConnectionString(), "SELECT COUNT(*) FROM dbo.SANPHAM;", CommandType.Text)),
            TotalInvoices = ConvertToInt(_executor.ExecuteScalar(GetConnectionString(), "SELECT COUNT(*) FROM dbo.HOADON;", CommandType.Text)),
            TotalPurchaseOrders = ConvertToInt(_executor.ExecuteScalar(GetConnectionString(), "SELECT COUNT(*) FROM dbo.PHIEUNHAP;", CommandType.Text)),
            TotalSuppliers = ConvertToInt(_executor.ExecuteScalar(GetConnectionString(), "SELECT COUNT(*) FROM dbo.NHACUNGCAP;", CommandType.Text)),
        };

        try
        {
            model.RevenueChartData = GetRevenueChartData(fromDate, toDate);
            model.TopProducts = GetTopProductsForDashboard(5);
            model.RecentInvoices = GetRecentInvoices();
        }
        catch (SqlException ex)
        {
            model.ErrorMessage = "Không thể tải dữ liệu biểu đồ dashboard. Vui lòng kiểm tra stored procedure và quyền EXECUTE. Chi tiết: " + ex.Message;
        }

        return model;
    }

    public List<DashboardChartPointViewModel> GetRevenueChartData(DateTime tuNgay, DateTime denNgay)
    {
        var table = _executor.ExecuteDataTable(
            GetConnectionString(),
            "sp_Dashboard_DoanhThuChiPhiTheoNgay",
            CommandType.StoredProcedure,
            new SqlParameter("@TuNgay", SqlDbType.Date) { Value = tuNgay.Date },
            new SqlParameter("@DenNgay", SqlDbType.Date) { Value = denNgay.Date });

        return table.AsEnumerable()
            .Select(row => new DashboardChartPointViewModel
            {
                Ngay = Convert.ToDateTime(row["Ngay"]),
                DoanhThu = ConvertToDecimal(row["DoanhThu"]),
                ChiPhi = ConvertToDecimal(row["ChiPhi"]),
                LoiNhuan = ConvertToDecimal(row["LoiNhuan"]),
            })
            .ToList();
    }

    public List<DashboardTopProductViewModel> GetTopProductsForDashboard(int topN)
    {
        var table = _executor.ExecuteDataTable(
            GetConnectionString(),
            "sp_Dashboard_TopSanPham",
            CommandType.StoredProcedure,
            new SqlParameter("@TopN", SqlDbType.Int) { Value = topN <= 0 ? 5 : topN });

        return table.AsEnumerable()
            .Select(row => new DashboardTopProductViewModel
            {
                MaSP = row["MaSP"].ToString()?.Trim() ?? string.Empty,
                TenSP = row["TenSP"].ToString() ?? string.Empty,
                TongSoLuong = ConvertToInt(row["TongSoLuong"]),
                DoanhThu = ConvertToDecimal(row["DoanhThu"]),
            })
            .ToList();
    }

    public List<RecentInvoiceViewModel> GetRecentInvoices()
    {
        var table = _executor.ExecuteDataTable(
            GetConnectionString(),
            "sp_Dashboard_HoaDonGanDay",
            CommandType.StoredProcedure);

        return table.AsEnumerable()
            .Select(row => new RecentInvoiceViewModel
            {
                MaHD = row["MaHD"].ToString()?.Trim() ?? string.Empty,
                NgayBan = Convert.ToDateTime(row["NgayBan"]),
                TongTien = ConvertToDecimal(row["TongTien"]),
                PTThanhToan = row["PTThanhToan"].ToString() ?? string.Empty,
                ChietKhau = ConvertToDecimal(row["ChietKhau"]),
                MaNV = row["MaNV"].ToString()?.Trim() ?? string.Empty,
            })
            .ToList();
    }

    private string GetConnectionString()
    {
        return GetSessionValue(WebSessionKeys.ConnectionString);
    }

    private string GetSessionValue(string key)
    {
        return _httpContextAccessor.HttpContext?.Session.GetString(key) ?? string.Empty;
    }

    private static int ConvertToInt(object? value)
    {
        return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
    }

    private static decimal ConvertToDecimal(object? value)
    {
        return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
    }
}
