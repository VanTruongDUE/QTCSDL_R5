using System;
using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Models;

namespace TasohaDesktopApp.Services
{
    public class ReportService
    {
        public BusinessReport GetBusinessReport(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            if (ngayBatDau.Date > ngayKetThuc.Date)
            {
                throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            using var connection = new SqlConnection(Session.ConnectionString);
            using var command = new SqlCommand("sp_TinhDoanhThu_ChiPhi_LoiNhuan", connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.Add(new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = ngayBatDau.Date });
            command.Parameters.Add(new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = ngayKetThuc.Date });

            var doanhThuParameter = new SqlParameter("@DoanhThu", SqlDbType.Money)
            {
                Direction = ParameterDirection.Output,
            };
            var chiPhiParameter = new SqlParameter("@ChiPhi", SqlDbType.Money)
            {
                Direction = ParameterDirection.Output,
            };
            var loiNhuanParameter = new SqlParameter("@LoiNhuan", SqlDbType.Money)
            {
                Direction = ParameterDirection.Output,
            };
            var phanTramLoiNhuanParameter = new SqlParameter("@PhanTramLoiNhuan", SqlDbType.Decimal)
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
            command.Parameters.Add(phanTramLoiNhuanParameter);
            command.Parameters.Add(tongKetParameter);

            connection.Open();
            command.ExecuteNonQuery();

            return new BusinessReport
            {
                DoanhThu = ConvertToDecimal(doanhThuParameter.Value),
                ChiPhi = ConvertToDecimal(chiPhiParameter.Value),
                LoiNhuan = ConvertToDecimal(loiNhuanParameter.Value),
                PhanTramLoiNhuan = ConvertToDecimal(phanTramLoiNhuanParameter.Value),
                TongKet = tongKetParameter.Value == DBNull.Value ? string.Empty : tongKetParameter.Value.ToString() ?? string.Empty,
            };
        }

        private static decimal ConvertToDecimal(object? value)
        {
            if (value == null || value == DBNull.Value)
            {
                return 0m;
            }

            return Convert.ToDecimal(value);
        }
    }
}
