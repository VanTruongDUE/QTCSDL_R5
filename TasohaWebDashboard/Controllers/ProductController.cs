using Microsoft.AspNetCore.Mvc;
using TasohaWebDashboard.Core;
using TasohaWebDashboard.Services;

namespace TasohaWebDashboard.Controllers;

public class ProductController : Controller
{
    private readonly ProductWebService _productWebService;

    public ProductController(ProductWebService productWebService)
    {
        _productWebService = productWebService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var accessResult = EnsureDashboardAccess();
        if (accessResult != null)
        {
            return accessResult;
        }

        var products = _productWebService.GetProducts();
        return View(products);
    }

    [HttpGet]
    public IActionResult TopSelling(int topN = 10)
    {
        var accessResult = EnsureDashboardAccess();
        if (accessResult != null)
        {
            return accessResult;
        }

        if (topN <= 0)
        {
            TempData["ErrorMessage"] = "TopN phai lon hon 0.";
            topN = 10;
        }

        ViewBag.TopN = topN;
        var products = _productWebService.GetTopSellingProducts(topN);
        return View(products);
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
