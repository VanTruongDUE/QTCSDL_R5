using System;
using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Data;

namespace TasohaDesktopApp.Services
{
    public class SupplierService
    {
        private readonly StoredProcedureExecutor _executor = new StoredProcedureExecutor();

        public DataTable GetAllSuppliers()
        {
            const string query = @"
SELECT MaNCC, TenNCC, Sdt, DiaChi
FROM dbo.NHACUNGCAP
ORDER BY MaNCC;";

            return _executor.ExecuteDataTable(query, CommandType.Text);
        }

        public DataTable SearchSuppliers(string keyword)
        {
            return _executor.ExecuteDataTable(
                "sp_TraCuuNhaCungCap",
                CommandType.StoredProcedure,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100)
                {
                    Value = keyword?.Trim() ?? string.Empty,
                });
        }

        public string AddSupplier(string tenNCC, string sdt, string diaChi)
        {
            var result = _executor.ExecuteDataTable(
                "sp_ThemNhaCungCap",
                CommandType.StoredProcedure,
                new SqlParameter("@TenNCC", SqlDbType.NVarChar, 50) { Value = tenNCC.Trim() },
                new SqlParameter("@Sdt", SqlDbType.VarChar, 11) { Value = sdt.Trim() },
                new SqlParameter("@DiaChi", SqlDbType.NVarChar, 70) { Value = diaChi.Trim() });

            if (!result.Columns.Contains("MaNCC") ||
                result.Rows.Count == 0 ||
                result.Rows[0]["MaNCC"] == DBNull.Value)
            {
                throw new InvalidOperationException("Stored procedure sp_ThemNhaCungCap chưa trả về MaNCC.");
            }

            return result.Rows[0]["MaNCC"].ToString()!.Trim();
        }

        public void UpdateSupplier(string maNCC, string sdtMoi, string diaChiMoi)
        {
            _executor.ExecuteDataTable(
                "sp_CapNhatNhaCungCap",
                CommandType.StoredProcedure,
                new SqlParameter("@MaNCC", SqlDbType.Char, 10) { Value = maNCC.Trim() },
                new SqlParameter("@SdtMoi", SqlDbType.VarChar, 11) { Value = sdtMoi.Trim() },
                new SqlParameter("@DiaChiMoi", SqlDbType.NVarChar, 70) { Value = diaChiMoi.Trim() });
        }
    }
}
