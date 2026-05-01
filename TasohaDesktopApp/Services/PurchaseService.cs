using System;
using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Data;

namespace TasohaDesktopApp.Services
{
    public class PurchaseService
    {
        private readonly StoredProcedureExecutor _executor = new StoredProcedureExecutor();

        public DataTable LoadMaterials()
        {
            const string query = @"
SELECT MaNL, TenNL, DonGia, DVT
FROM dbo.NGUYENLIEU
ORDER BY TenNL;";

            return _executor.ExecuteDataTable(query, CommandType.Text);
        }

        public DataTable LoadSuppliers()
        {
            const string query = @"
SELECT MaNCC, TenNCC, Sdt, DiaChi
FROM dbo.NHACUNGCAP
ORDER BY TenNCC;";

            return _executor.ExecuteDataTable(query, CommandType.Text);
        }

        public string CreatePurchaseOrder(
            DateTime ngayNhap,
            decimal thueGTGT,
            string ptThanhToan,
            string maNCC,
            string maNV,
            decimal chietKhau)
        {
            var result = _executor.ExecuteDataTable(
                "sp_ThemPhieuNhap",
                CommandType.StoredProcedure,
                new SqlParameter("@NgayNhap", SqlDbType.Date) { Value = ngayNhap.Date },
                new SqlParameter("@ThueGTGT", SqlDbType.Decimal)
                {
                    Precision = 5,
                    Scale = 2,
                    Value = thueGTGT,
                },
                new SqlParameter("@PTThanhToan", SqlDbType.NVarChar, 30) { Value = ptThanhToan },
                new SqlParameter("@MaNCC", SqlDbType.Char, 10) { Value = maNCC.Trim() },
                new SqlParameter("@MaNV", SqlDbType.Char, 10) { Value = maNV.Trim() },
                new SqlParameter("@ChietKhau", SqlDbType.Decimal)
                {
                    Precision = 5,
                    Scale = 2,
                    Value = chietKhau,
                });

            if (!result.Columns.Contains("MaPN"))
            {
                throw new InvalidOperationException("Stored procedure sp_ThemPhieuNhap chưa trả về MaPN.");
            }

            if (result.Rows.Count == 0 || result.Rows[0]["MaPN"] == DBNull.Value)
            {
                throw new InvalidOperationException("Stored procedure sp_ThemPhieuNhap chưa trả về MaPN.");
            }

            return result.Rows[0]["MaPN"].ToString()!.Trim();
        }

        public void AddPurchaseOrderDetail(string maPN, string maNL, int soLuong)
        {
            _executor.ExecuteNonQuery(
                "sp_ThemChiTietPhieuNhap",
                new SqlParameter("@MaPN", SqlDbType.Char, 10) { Value = maPN.Trim() },
                new SqlParameter("@MaNL", SqlDbType.Char, 10) { Value = maNL.Trim() },
                new SqlParameter("@SoLuong", SqlDbType.Int) { Value = soLuong });
        }

        public DataTable GetPurchaseOrderDetails(string maPN)
        {
            const string query = @"
SELECT 
    ctpn.MaPN,
    ctpn.MaNL,
    nl.TenNL,
    ctpn.SoLuong,
    ctpn.ThanhTien
FROM dbo.CHITIETPHIEUNHAP ctpn
JOIN dbo.NGUYENLIEU nl ON ctpn.MaNL = nl.MaNL
WHERE ctpn.MaPN = @MaPN
ORDER BY nl.TenNL;";

            return _executor.ExecuteDataTable(
                query,
                CommandType.Text,
                new SqlParameter("@MaPN", SqlDbType.Char, 10) { Value = maPN.Trim() });
        }

        public decimal GetPurchaseOrderTotal(string maPN)
        {
            try
            {
                var result = _executor.ExecuteScalar(
                    "SELECT dbo.fn_TinhTongTienPhieuNhap(@MaPN);",
                    CommandType.Text,
                    new SqlParameter("@MaPN", SqlDbType.Char, 10) { Value = maPN.Trim() });

                return ConvertToDecimal(result);
            }
            catch
            {
                var fallbackResult = _executor.ExecuteScalar(
                    "SELECT TongTien FROM dbo.PHIEUNHAP WHERE MaPN = @MaPN;",
                    CommandType.Text,
                    new SqlParameter("@MaPN", SqlDbType.Char, 10) { Value = maPN.Trim() });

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
