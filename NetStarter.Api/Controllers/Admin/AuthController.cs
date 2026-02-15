using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NetStarter.Api.ViewModels.Admin;
using NetStarter.Application.DTOs.Auth;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Admin;

[Area("Admin")]
[Route("admin/[controller]")]
[EnableRateLimiting("auth")]
public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("login")]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true &&
            User.HasClaim(c => c.Type == "AuthScheme" && c.Value == "AdminScheme"))
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

        return View(new AdminLoginViewModel());
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _authService.LoginAsync(new LoginRequest
        {
            Email = model.Email,
            Password = model.Password
        });

        if (!result.Success)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, model.Email),
            new(ClaimTypes.Email, model.Email),
            new("AuthScheme", "AdminScheme")
        };

        if (result.Data?.Roles != null)
        {
            foreach (var role in result.Data.Roles)
                claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, "AdminScheme");
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync("AdminScheme", principal, new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
        });

        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("AdminScheme");
        return RedirectToAction("Login", "Auth", new { area = "Admin" });
    }
}
