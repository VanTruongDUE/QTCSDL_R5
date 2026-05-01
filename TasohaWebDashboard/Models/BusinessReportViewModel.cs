using System.ComponentModel.DataAnnotations;

namespace TasohaWebDashboard.Models;

public class BusinessReportViewModel
{
    [DataType(DataType.Date)]
    public DateTime NgayBatDau { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime NgayKetThuc { get; set; } = DateTime.Today;

    public decimal DoanhThu { get; set; }
    public decimal ChiPhi { get; set; }
    public decimal LoiNhuan { get; set; }
    public decimal PhanTramLoiNhuan { get; set; }
    public string TongKet { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public bool HasResult { get; set; }
}
