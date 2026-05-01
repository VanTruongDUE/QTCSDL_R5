using System;
using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Data;

namespace TasohaDesktopApp.Services
{
    public class ProductService
    {
        private readonly StoredProcedureExecutor _executor = new StoredProcedureExecutor();

        public DataTable GetAllProducts()
        {
            const string query = @"
SELECT MaSP, TenSP, DonGia
FROM dbo.SANPHAM
ORDER BY MaSP;";

            return _executor.ExecuteDataTable(query, CommandType.Text);
        }

        public string AddProduct(string tenSP, decimal donGia)
        {
            var result = _executor.ExecuteDataTable(
                "sp_ThemSanPham",
                CommandType.StoredProcedure,
                new SqlParameter("@TenSP", SqlDbType.NVarChar, 50) { Value = tenSP.Trim() },
                new SqlParameter("@DonGia", SqlDbType.Decimal)
                {
                    Precision = 12,
                    Scale = 2,
                    Value = donGia,
                });

            if (!result.Columns.Contains("MaSP") ||
                result.Rows.Count == 0 ||
                result.Rows[0]["MaSP"] == DBNull.Value)
            {
                throw new InvalidOperationException("Stored procedure sp_ThemSanPham chưa trả về MaSP.");
            }

            return result.Rows[0]["MaSP"].ToString()!.Trim();
        }

        public void UpdateProductPrice(string maSP, decimal donGiaMoi)
        {
            _executor.ExecuteDataTable(
                "sp_CapNhatDonGiaSanPham",
                CommandType.StoredProcedure,
                new SqlParameter("@MaSP", SqlDbType.Char, 10) { Value = maSP.Trim() },
                new SqlParameter("@DonGiaMoi", SqlDbType.Decimal)
                {
                    Precision = 12,
                    Scale = 2,
                    Value = donGiaMoi,
                });
        }

        public DataTable GetTopSellingProducts(int topN)
        {
            return _executor.ExecuteDataTable(
                "sp_TopSanPhamBanNhieuNhat",
                CommandType.StoredProcedure,
                new SqlParameter("@TopN", SqlDbType.Int) { Value = topN });
        }

        public DataTable GetProductRevenue()
        {
            return _executor.ExecuteDataTable(
                "sp_ThongKeDoanhThuTungSanPham",
                CommandType.StoredProcedure);
        }
    }
}
