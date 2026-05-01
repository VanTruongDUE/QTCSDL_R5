using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using TasohaWebDashboard.Core;
using TasohaWebDashboard.Data;
using TasohaWebDashboard.Models;

namespace TasohaWebDashboard.Services;

public class ProductWebService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly StoredProcedureExecutor _executor;

    public ProductWebService(IHttpContextAccessor httpContextAccessor, StoredProcedureExecutor executor)
    {
        _httpContextAccessor = httpContextAccessor;
        _executor = executor;
    }

    public List<ProductViewModel> GetProducts()
    {
        const string query = @"
SELECT MaSP, TenSP, DonGia
FROM dbo.SANPHAM
ORDER BY MaSP;";

        var table = _executor.ExecuteDataTable(GetConnectionString(), query, CommandType.Text);
        return table.AsEnumerable()
            .Select(row => new ProductViewModel
            {
                MaSP = row["MaSP"].ToString()?.Trim() ?? string.Empty,
                TenSP = row["TenSP"].ToString() ?? string.Empty,
                DonGia = row["DonGia"] == DBNull.Value ? 0m : Convert.ToDecimal(row["DonGia"]),
            })
            .ToList();
    }

    public List<TopProductViewModel> GetTopSellingProducts(int topN)
    {
        var table = _executor.ExecuteDataTable(
            GetConnectionString(),
            "sp_TopSanPhamBanNhieuNhat",
            CommandType.StoredProcedure,
            new SqlParameter("@TopN", SqlDbType.Int) { Value = topN });

        return table.AsEnumerable()
            .Select(row => new TopProductViewModel
            {
                MaSP = row["MaSP"].ToString()?.Trim() ?? string.Empty,
                TenSP = row["TenSP"].ToString() ?? string.Empty,
                DonGia = row["DonGia"] == DBNull.Value ? 0m : Convert.ToDecimal(row["DonGia"]),
                TongSoLuong = row["TongSoLuong"] == DBNull.Value ? 0 : Convert.ToInt32(row["TongSoLuong"]),
                XepHang = row["XepHang"] == DBNull.Value ? 0 : Convert.ToInt32(row["XepHang"]),
            })
            .ToList();
    }

    private string GetConnectionString()
    {
        return _httpContextAccessor.HttpContext?.Session.GetString(WebSessionKeys.ConnectionString) ?? string.Empty;
    }
}
