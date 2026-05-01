using System;
using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Data;

namespace TasohaDesktopApp.Services
{
    public class SalesService
    {
        private readonly StoredProcedureExecutor _executor = new StoredProcedureExecutor();

        public DataTable LoadProducts()
        {
            const string query = @"
SELECT MaSP, TenSP, DonGia
FROM dbo.SANPHAM
ORDER BY TenSP;";

            return _executor.ExecuteDataTable(query, CommandType.Text);
        }

        public string CreateInvoice(DateTime ngayBan, string ptThanhToan, decimal chietKhau, string maNV)
        {
            var result = _executor.ExecuteDataTable(
                "sp_ThemHoaDon",
                CommandType.StoredProcedure,
                new SqlParameter("@NgayBan", SqlDbType.Date) { Value = ngayBan.Date },
                new SqlParameter("@PTThanhToan", SqlDbType.NVarChar, 20) { Value = ptThanhToan },
                new SqlParameter("@ChietKhau", SqlDbType.Decimal)
                {
                    Precision = 5,
                    Scale = 2,
                    Value = chietKhau,
                },
                new SqlParameter("@MaNV", SqlDbType.Char, 10) { Value = maNV.Trim() });

            if (!result.Columns.Contains("MaHD"))
            {
                throw new InvalidOperationException("Stored procedure sp_ThemHoaDon chưa trả về MaHD.");
            }

            if (result.Rows.Count == 0 || result.Rows[0]["MaHD"] == DBNull.Value)
            {
                throw new InvalidOperationException("Stored procedure sp_ThemHoaDon chưa trả về MaHD.");
            }

            return result.Rows[0]["MaHD"].ToString()!.Trim();
        }

        public void AddInvoiceDetail(string maHD, string maSP, int soLuong)
        {
            _executor.ExecuteNonQuery(
                "sp_ThemChiTietHoaDon",
                new SqlParameter("@MaHD", SqlDbType.Char, 10) { Value = maHD.Trim() },
                new SqlParameter("@MaSP", SqlDbType.Char, 10) { Value = maSP.Trim() },
                new SqlParameter("@SoLuong", SqlDbType.Int) { Value = soLuong });
        }

        public DataTable GetInvoiceDetails(string maHD)
        {
            const string query = @"
SELECT 
    cthd.MaHD,
    cthd.MaSP,
    sp.TenSP,
    cthd.SoLuong,
    cthd.ThanhTien
FROM dbo.CHITIETHOADON cthd
JOIN dbo.SANPHAM sp ON cthd.MaSP = sp.MaSP
WHERE cthd.MaHD = @MaHD
ORDER BY sp.TenSP;";

            return _executor.ExecuteDataTable(
                query,
                CommandType.Text,
                new SqlParameter("@MaHD", SqlDbType.Char, 10) { Value = maHD.Trim() });
        }

        public decimal GetInvoiceTotal(string maHD)
        {
            try
            {
                var result = _executor.ExecuteScalar(
                    "SELECT dbo.fn_TinhTongTienHoaDon(@MaHD);",
                    CommandType.Text,
                    new SqlParameter("@MaHD", SqlDbType.Char, 10) { Value = maHD.Trim() });

                return ConvertToDecimal(result);
            }
            catch
            {
                var fallbackResult = _executor.ExecuteScalar(
                    "SELECT TongTien FROM dbo.HOADON WHERE MaHD = @MaHD;",
                    CommandType.Text,
                    new SqlParameter("@MaHD", SqlDbType.Char, 10) { Value = maHD.Trim() });

                return ConvertToDecimal(fallbackResult);
            }
        }

        private static decimal ConvertToDecimal(object? result)
        {
            if (result == null || result == DBNull.Value)
            {
                return 0m;
            }

            return Convert.ToDecimal(result);
        }
    }
}
