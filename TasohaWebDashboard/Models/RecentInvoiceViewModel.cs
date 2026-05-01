namespace TasohaWebDashboard.Models;

public class RecentInvoiceViewModel
{
    public string MaHD { get; set; } = string.Empty;
    public DateTime NgayBan { get; set; }
    public decimal TongTien { get; set; }
    public string PTThanhToan { get; set; } = string.Empty;
    public decimal ChietKhau { get; set; }
    public string MaNV { get; set; } = string.Empty;
}
