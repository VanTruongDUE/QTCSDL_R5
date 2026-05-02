using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Data;

namespace TasohaDesktopApp.Services
{
    public class SecurityService
    {
        private readonly StoredProcedureExecutor _executor = new StoredProcedureExecutor();

        public DataTable GetMaskedEmployees()
        {
            return _executor.ExecuteDataTable(
                "sp_App_XemNhanVien_Masked",
                CommandType.StoredProcedure);
        }

        public DataTable GetMaskedSuppliers()
        {
            return _executor.ExecuteDataTable(
                "sp_App_XemNhaCungCap_Masked",
                CommandType.StoredProcedure);
        }

        public DataTable DecryptEmployeeInfo(string passphrase)
        {
            return _executor.ExecuteDataTable(
                "sp_App_GiaiMaThongTinNhanVien",
                CommandType.StoredProcedure,
                new SqlParameter("@Passphrase", SqlDbType.NVarChar, 200) { Value = passphrase });
        }

        public DataTable DecryptSupplierInfo(string passphrase)
        {
            return _executor.ExecuteDataTable(
                "sp_App_GiaiMaThongTinNhaCungCap",
                CommandType.StoredProcedure,
                new SqlParameter("@Passphrase", SqlDbType.NVarChar, 200) { Value = passphrase });
        }

        public void SyncEmployeeEncryption()
        {
            _executor.ExecuteNonQuery("sp_App_DongBoMaHoaNhanVien");
        }

        public void SyncSupplierEncryption()
        {
            _executor.ExecuteNonQuery("sp_App_DongBoMaHoaNhaCungCap");
        }
    }
}
