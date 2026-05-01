using System;

namespace TasohaDesktopApp.Models
{
    public class Employee
    {
        public string MaNV { get; set; } = string.Empty;

        public string TenNV { get; set; } = string.Empty;

        public bool GioiTinh { get; set; }

        public DateTime NgaySinh { get; set; }

        public string Sdt { get; set; } = string.Empty;

        public string DiaChi { get; set; } = string.Empty;

        public DateTime NgayVaoLam { get; set; }
    }
}
