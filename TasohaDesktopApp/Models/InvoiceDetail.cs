namespace TasohaDesktopApp.Models
{
    public class InvoiceDetail
    {
        public string MaHD { get; set; } = string.Empty;

        public string MaSP { get; set; } = string.Empty;

        public string TenSP { get; set; } = string.Empty;

        public int SoLuong { get; set; }

        public decimal ThanhTien { get; set; }
    }
}
