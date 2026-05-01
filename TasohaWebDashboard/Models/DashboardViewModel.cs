namespace TasohaWebDashboard.Models;

public class DashboardViewModel
{
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int TotalProducts { get; set; }
    public int TotalInvoices { get; set; }
    public int TotalPurchaseOrders { get; set; }
    public int TotalSuppliers { get; set; }
    public DateTime TuNgay { get; set; }
    public DateTime DenNgay { get; set; }
    public string? ErrorMessage { get; set; }
    public List<DashboardChartPointViewModel> RevenueChartData { get; set; } = new();
    public List<DashboardTopProductViewModel> TopProducts { get; set; } = new();
    public List<RecentInvoiceViewModel> RecentInvoices { get; set; } = new();
}
