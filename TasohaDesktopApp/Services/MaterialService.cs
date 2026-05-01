using System;
using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Data;

namespace TasohaDesktopApp.Services
{
    public class MaterialService
    {
        private readonly StoredProcedureExecutor _executor = new StoredProcedureExecutor();

        public DataTable GetAllMaterials()
        {
            const string query = @"
SELECT MaNL, TenNL, DonGia, DVT
FROM dbo.NGUYENLIEU
ORDER BY MaNL;";

            return _executor.ExecuteDataTable(query, CommandType.Text);
        }

        public DataTable SearchMaterials(string keyword)
        {
            return _executor.ExecuteDataTable(
                "sp_TraCuuNguyenLieu",
                CommandType.StoredProcedure,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100)
                {
                    Value = keyword?.Trim() ?? string.Empty,
                });
        }

        public string AddMaterial(string tenNL, decimal donGia, string dvt)
        {
            var result = _executor.ExecuteDataTable(
                "sp_ThemNguyenLieu",
                CommandType.StoredProcedure,
                new SqlParameter("@TenNL", SqlDbType.NVarChar, 50) { Value = tenNL.Trim() },
                new SqlParameter("@DonGia", SqlDbType.Decimal)
                {
                    Precision = 12,
                    Scale = 2,
                    Value = donGia,
                },
                new SqlParameter("@DVT", SqlDbType.NVarChar, 20) { Value = dvt.Trim() });

            if (!result.Columns.Contains("MaNL") ||
                result.Rows.Count == 0 ||
                result.Rows[0]["MaNL"] == DBNull.Value)
            {
                throw new InvalidOperationException("Stored procedure sp_ThemNguyenLieu chưa trả về MaNL.");
            }

            return result.Rows[0]["MaNL"].ToString()!.Trim();
        }

        public void UpdateMaterialPrice(string maNL, decimal giaMoi)
        {
            _executor.ExecuteDataTable(
                "sp_CapNhatGiaNguyenLieu",
                CommandType.StoredProcedure,
                new SqlParameter("@MaNL", SqlDbType.Char, 10) { Value = maNL.Trim() },
                new SqlParameter("@GiaMoi", SqlDbType.Decimal)
                {
                    Precision = 12,
                    Scale = 2,
                    Value = giaMoi,
                });
        }

        public DataTable GetMaterialImportHistory(string maNL, DateTime? fromDate, DateTime? toDate)
        {
            return _executor.ExecuteDataTable(
                "sp_LichSuNhapNguyenLieu",
                CommandType.StoredProcedure,
                new SqlParameter("@MaNL", SqlDbType.Char, 10)
                {
                    Value = string.IsNullOrWhiteSpace(maNL) ? DBNull.Value : maNL.Trim(),
                },
                new SqlParameter("@FromDate", SqlDbType.Date)
                {
                    Value = fromDate.HasValue ? fromDate.Value.Date : DBNull.Value,
                },
                new SqlParameter("@ToDate", SqlDbType.Date)
                {
                    Value = toDate.HasValue ? toDate.Value.Date : DBNull.Value,
                });
        }

        public DataTable GetMostImportedMaterials()
        {
            return _executor.ExecuteDataTable(
                "sp_NguyenLieuNhapNhieuNhat",
                CommandType.StoredProcedure);
        }
    }
}
