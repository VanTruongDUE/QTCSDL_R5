using Microsoft.AspNetCore.Mvc;
using TasohaWebDashboard.Core;
using TasohaWebDashboard.Models;
using TasohaWebDashboard.Services;

namespace TasohaWebDashboard.Controllers;

public class ReportController : Controller
{
    private readonly ReportWebService _reportWebService;

    public ReportController(ReportWebService reportWebService)
    {
        _reportWebService = reportWebService;
    }

    [HttpGet]
    public IActionResult BusinessReport(DateTime? ngayBatDau, DateTime? ngayKetThuc)
    {
        var accessResult = EnsureDashboardAccess();
        if (accessResult != null)
        {
            return accessResult;
        }

        var model = new BusinessReportViewModel
        {
            NgayBatDau = ngayBatDau?.Date ?? DateTime.Today,
            NgayKetThuc = ngayKetThuc?.Date ?? DateTime.Today,
        };

        if (!ngayBatDau.HasValue || !ngayKetThuc.HasValue)
        {
            return View(model);
        }

        try
        {
            return View(_reportWebService.GetBusinessReport(model.NgayBatDau, model.NgayKetThuc));
        }
        catch (Exception ex)
        {
            model.ErrorMessage = ex.Message;
            return View(model);
        }
    }

    private IActionResult? EnsureDashboardAccess()
    {
        var username = HttpContext.Session.GetString(WebSessionKeys.Username);
        var role = HttpContext.Session.GetString(WebSessionKeys.Role);

        if (string.IsNullOrWhiteSpace(username))
        {
            TempData["ErrorMessage"] = "Vui long dang nhap de tiep tuc.";
            return RedirectToAction("Login", "Auth");
        }

        if (role is not nameof(UserRole.Admin) and not nameof(UserRole.QuanLy))
        {
            HttpContext.Session.Clear();
            TempData["ErrorMessage"] = "Tai khoan nay khong co quyen truy cap Web Dashboard.";
            return RedirectToAction("Login", "Auth");
        }

        return null;
    }
}
