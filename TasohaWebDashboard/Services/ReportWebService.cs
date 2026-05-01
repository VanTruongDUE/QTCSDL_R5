using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using TasohaWebDashboard.Core;
using TasohaWebDashboard.Models;

namespace TasohaWebDashboard.Services;

public class ReportWebService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ReportWebService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public BusinessReportViewModel GetBusinessReport(DateTime ngayBatDau, DateTime ngayKetThuc)
    {
        if (ngayBatDau.Date > ngayKetThuc.Date)
        {
            throw new ArgumentException("Tu ngay khong duoc lon hon den ngay.");
        }

        using var connection = new SqlConnection(GetConnectionString());
        using var command = new SqlCommand("sp_TinhDoanhThu_ChiPhi_LoiNhuan", connection)
        {
            CommandType = CommandType.StoredProcedure,
        };

        command.Parameters.Add(new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = ngayBatDau.Date });
        command.Parameters.Add(new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = ngayKetThuc.Date });

        var doanhThuParameter = new SqlParameter("@DoanhThu", SqlDbType.Money) { Direction = ParameterDirection.Output };
        var chiPhiParameter = new SqlParameter("@ChiPhi", SqlDbType.Money) { Direction = ParameterDirection.Output };
        var loiNhuanParameter = new SqlParameter("@LoiNhuan", SqlDbType.Money) { Direction = ParameterDirection.Output };
        var phanTramParameter = new SqlParameter("@PhanTramLoiNhuan", SqlDbType.Decimal)
        {
            Direction = ParameterDirection.Output,
            Precision = 5,
            Scale = 2,
        };
        var tongKetParameter = new SqlParameter("@TongKet", SqlDbType.NVarChar, 100)
        {
            Direction = ParameterDirection.Output,
        };

        command.Parameters.Add(doanhThuParameter);
        command.Parameters.Add(chiPhiParameter);
        command.Parameters.Add(loiNhuanParameter);
        command.Parameters.Add(phanTramParameter);
        command.Parameters.Add(tongKetParameter);

        connection.Open();
        command.ExecuteNonQuery();

        return new BusinessReportViewModel
        {
            NgayBatDau = ngayBatDau.Date,
            NgayKetThuc = ngayKetThuc.Date,
            DoanhThu = ConvertToDecimal(doanhThuParameter.Value),
            ChiPhi = ConvertToDecimal(chiPhiParameter.Value),
            LoiNhuan = ConvertToDecimal(loiNhuanParameter.Value),
            PhanTramLoiNhuan = ConvertToDecimal(phanTramParameter.Value),
            TongKet = tongKetParameter.Value == DBNull.Value ? string.Empty : tongKetParameter.Value.ToString() ?? string.Empty,
            HasResult = true,
        };
    }

    private string GetConnectionString()
    {
        return _httpContextAccessor.HttpContext?.Session.GetString(WebSessionKeys.ConnectionString) ?? string.Empty;
    }

    private static decimal ConvertToDecimal(object? value)
    {
        return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
    }
}
