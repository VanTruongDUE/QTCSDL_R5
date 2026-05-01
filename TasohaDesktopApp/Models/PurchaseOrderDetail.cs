namespace TasohaDesktopApp.Models
{
    public class PurchaseOrderDetail
    {
        public string MaPN { get; set; } = string.Empty;

        public string MaNL { get; set; } = string.Empty;

        public string TenNL { get; set; } = string.Empty;

        public int SoLuong { get; set; }

        public decimal ThanhTien { get; set; }
    }
}
