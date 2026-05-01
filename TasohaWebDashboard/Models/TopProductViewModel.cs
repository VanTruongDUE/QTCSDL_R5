namespace TasohaWebDashboard.Models;

public class TopProductViewModel
{
    public string MaSP { get; set; } = string.Empty;
    public string TenSP { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
    public int TongSoLuong { get; set; }
    public int XepHang { get; set; }
}
