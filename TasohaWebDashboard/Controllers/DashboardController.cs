using Microsoft.AspNetCore.Mvc;
using TasohaWebDashboard.Core;
using TasohaWebDashboard.Services;

namespace TasohaWebDashboard.Controllers;

public class DashboardController : Controller
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public IActionResult Index(DateTime? tuNgay, DateTime? denNgay)
    {
        var accessResult = EnsureDashboardAccess();
        if (accessResult != null)
        {
            return accessResult;
        }

        if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
        {
            TempData["ErrorMessage"] = "Từ ngày không được lớn hơn đến ngày. Hệ thống đã hiển thị 7 ngày gần nhất.";
            tuNgay = DateTime.Today.AddDays(-6);
            denNgay = DateTime.Today;
        }

        var model = _dashboardService.GetDashboardSummary(tuNgay, denNgay);
        return View(model);
    }

    private IActionResult? EnsureDashboardAccess()
    {
        var username = HttpContext.Session.GetString(WebSessionKeys.Username);
        var role = HttpContext.Session.GetString(WebSessionKeys.Role);

        if (string.IsNullOrWhiteSpace(username))
        {
            TempData["ErrorMessage"] = "Vui lòng đăng nhập để tiếp tục.";
            return RedirectToAction("Login", "Auth");
        }

        if (role is not nameof(UserRole.Admin) and not nameof(UserRole.QuanLy))
        {
            HttpContext.Session.Clear();
            TempData["ErrorMessage"] = "Tài khoản này không có quyền truy cập Web Dashboard.";
            return RedirectToAction("Login", "Auth");
        }

        return null;
    }
}
