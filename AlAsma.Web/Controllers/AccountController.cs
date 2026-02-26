using AlAsma.Web.DTOs;
using AlAsma.Web.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AlAsma.Web.Controllers;

public class AccountController(IAuthService authService) : Controller
{
    private readonly IAuthService _authService = authService;

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectByRole();

        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var author = await _authService.ValidateAsync(dto.Code, dto.Password);

        if (author is null)
        {
            ModelState.AddModelError("", "الكود أو كلمة المرور غير صحيحة");
            return View(dto);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, author.Id.ToString()),
            new(ClaimTypes.Name, author.Name),
            new(ClaimTypes.Role, author.IsAdmin ? "Admin" : "Author")
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties { IsPersistent = false }
        );

        return RedirectByRole(author.IsAdmin);
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied() => View();

    // ─── Helper ───────────────────────────────────────
    private IActionResult RedirectByRole(bool? isAdmin = null)
    {
        bool admin = isAdmin ?? User.IsInRole("Admin");
        return admin
            ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
            : RedirectToAction("MySales", "Sales", new { area = "Author" });
    }
    [HttpGet]
    public IActionResult GenerateHash()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("admin123");

        return Content(hash);
    }
}