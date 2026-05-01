using System;
using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Data;

namespace TasohaDesktopApp.Services
{
    public class EmployeeService
    {
        private readonly StoredProcedureExecutor _executor = new StoredProcedureExecutor();

        public DataTable GetAllEmployees()
        {
            const string query = @"
SELECT MaNV, TenNV, GioiTinh, NgaySinh, Sdt, DiaChi, NgayVaoLam
FROM dbo.NHANVIEN
ORDER BY MaNV;";

            return _executor.ExecuteDataTable(query, CommandType.Text);
        }

        public DataTable SearchEmployees(string keyword)
        {
            return _executor.ExecuteDataTable(
                "sp_TraCuuNhanVien",
                CommandType.StoredProcedure,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100)
                {
                    Value = keyword?.Trim() ?? string.Empty,
                });
        }

        public string AddEmployee(string tenNV, bool gioiTinh, DateTime ngaySinh, string sdt, string diaChi, DateTime ngayVaoLam)
        {
            var result = _executor.ExecuteDataTable(
                "sp_ThemNhanVien",
                CommandType.StoredProcedure,
                new SqlParameter("@TenNV", SqlDbType.NVarChar, 50) { Value = tenNV.Trim() },
                new SqlParameter("@GioiTinh", SqlDbType.Bit) { Value = gioiTinh },
                new SqlParameter("@NgaySinh", SqlDbType.Date) { Value = ngaySinh.Date },
                new SqlParameter("@Sdt", SqlDbType.VarChar, 11) { Value = sdt.Trim() },
                new SqlParameter("@DiaChi", SqlDbType.NVarChar, 70) { Value = diaChi.Trim() },
                new SqlParameter("@NgayVaoLam", SqlDbType.Date) { Value = ngayVaoLam.Date });

            if (!result.Columns.Contains("MaNV") ||
                result.Rows.Count == 0 ||
                result.Rows[0]["MaNV"] == DBNull.Value)
            {
                throw new InvalidOperationException("Stored procedure sp_ThemNhanVien chưa trả về MaNV.");
            }

            return result.Rows[0]["MaNV"].ToString()!.Trim();
        }

        public void UpdateEmployee(string maNV, string tenNV, bool gioiTinh, DateTime ngaySinh, string sdt, string diaChi, DateTime ngayVaoLam)
        {
            _executor.ExecuteDataTable(
                "sp_CapNhatNhanVien",
                CommandType.StoredProcedure,
                new SqlParameter("@MaNV", SqlDbType.Char, 10) { Value = maNV.Trim() },
                new SqlParameter("@TenNV", SqlDbType.NVarChar, 50) { Value = tenNV.Trim() },
                new SqlParameter("@GioiTinh", SqlDbType.Bit) { Value = gioiTinh },
                new SqlParameter("@NgaySinh", SqlDbType.Date) { Value = ngaySinh.Date },
                new SqlParameter("@Sdt", SqlDbType.VarChar, 11) { Value = sdt.Trim() },
                new SqlParameter("@DiaChi", SqlDbType.NVarChar, 70) { Value = diaChi.Trim() },
                new SqlParameter("@NgayVaoLam", SqlDbType.Date) { Value = ngayVaoLam.Date });
        }

        public DataTable GetEmployeeRevenueByDateRange(string maNV, DateTime tuNgay, DateTime denNgay)
        {
            return _executor.ExecuteDataTable(
                "sp_TinhDoanhThuNhanVien_TheoKhoangNgay",
                CommandType.StoredProcedure,
                new SqlParameter("@MaNV", SqlDbType.Char, 10) { Value = maNV.Trim() },
                new SqlParameter("@TuNgay", SqlDbType.Date) { Value = tuNgay.Date },
                new SqlParameter("@DenNgay", SqlDbType.Date) { Value = denNgay.Date });
        }
    }
}
