namespace TasohaDesktopApp.Models
{
    public class CartItem
    {
        public string MaSP { get; set; } = string.Empty;

        public string TenSP { get; set; } = string.Empty;

        public decimal DonGia { get; set; }

        public int SoLuong { get; set; }

        public decimal ThanhTien => DonGia * SoLuong;
    }
}
