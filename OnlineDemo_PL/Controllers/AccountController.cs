using System.Security.Claims;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineDemo_PL.ViewModels.Account;

namespace OnlineDemo_PL.Controllers;

[Route("Account")]
public sealed class AccountController(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    IWebHostEnvironment environment) : Controller
{
    [HttpGet("SignIn")]
    public IActionResult SignIn(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new SignInViewModel());
    }

    [HttpPost("SignIn")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignIn(SignInViewModel model, string? returnUrl = null, CancellationToken ct = default)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email, ct);
        if (user is null || !user.IsPlatformAdmin || user.Status != "Active")
        {
            ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
            return View(model);
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
            return View(model);
        }
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = passwordHasher.HashPassword(user, model.Password);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new("IsPlatformAdmin", "true")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            await db.SaveChangesAsync(ct);

        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Applications", "Admin");
    }

    [HttpGet("AccessDenied")]
    public IActionResult AccessDenied() => View();

    // First-admin setup is deliberately available only while running locally in Development.
    [HttpGet("SetupAdmin")]
    public async Task<IActionResult> SetupAdmin(CancellationToken ct)
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (await db.Users.AnyAsync(x => x.IsPlatformAdmin, ct)) return Conflict("A Platform Admin already exists.");
        return View(new SetupAdminViewModel());
    }

    [HttpPost("SetupAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetupAdmin(SetupAdminViewModel model, CancellationToken ct)
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (await db.Users.AnyAsync(x => x.IsPlatformAdmin, ct)) return Conflict("A Platform Admin already exists.");
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email, ct))
        {
            ModelState.AddModelError(nameof(model.Email), "هذا البريد الإلكتروني مستخدم بالفعل.");
            return View(model);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FullName = model.FullName.Trim(),
            EmailConfirmed = true,
            IsPlatformAdmin = true,
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, model.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        TempData["SetupSuccess"] = "تم إنشاء حساب المدير. سجّل الدخول الآن.";
        return RedirectToAction(nameof(SignIn));
    }

    [HttpPost("SignOut")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignOutUser()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(SignIn));
    }
}
