using Microsoft.AspNetCore.Mvc;
using TasohaWebDashboard.Core;
using TasohaWebDashboard.Models;
using TasohaWebDashboard.Services;

namespace TasohaWebDashboard.Controllers;

public class AuthController : Controller
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (IsLoggedInAndAllowed())
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var model = new LoginViewModel
        {
            ErrorMessage = TempData["ErrorMessage"]?.ToString()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!_authService.TryLogin(model.Username, model.Password, out var errorMessage, out var connectionString))
        {
            model.ErrorMessage = "Dang nhap that bai. Vui long kiem tra tai khoan, mat khau hoac quyen truy cap database." +
                                 Environment.NewLine + errorMessage;
            return View(model);
        }

        var role = _authService.DetectRole(model.Username);
        if (!_authService.CanAccessWeb(role))
        {
            HttpContext.Session.Clear();
            model.ErrorMessage = "Tai khoan nay khong co quyen truy cap Web Dashboard.";
            return View(model);
        }

        HttpContext.Session.SetString(WebSessionKeys.Username, model.Username.Trim());
        HttpContext.Session.SetString(WebSessionKeys.Password, model.Password);
        HttpContext.Session.SetString(WebSessionKeys.Role, role.ToString());
        HttpContext.Session.SetString(WebSessionKeys.ConnectionString, connectionString);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["InfoMessage"] = "Da dang xuat khoi Web Dashboard.";
        return RedirectToAction("Login");
    }

    private bool IsLoggedInAndAllowed()
    {
        var username = HttpContext.Session.GetString(WebSessionKeys.Username);
        var role = HttpContext.Session.GetString(WebSessionKeys.Role);

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(role))
        {
            return false;
        }

        return role is nameof(UserRole.Admin) or nameof(UserRole.QuanLy);
    }
}
