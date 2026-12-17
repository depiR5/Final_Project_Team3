using System.Security.Claims;
using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using OnlineDemo_PL.Security;
using OnlineDemo_PL.ViewModels;
using OnlineDemo_PL.ViewModels.Account;

namespace OnlineDemo_PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IOwnerAccountService _accounts;
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IWebHostEnvironment _environment;

        public AccountController(
            IOwnerAccountService accounts,
            AppDbContext db,
            IPasswordHasher<User> passwordHasher,
            IWebHostEnvironment environment)
        {
            _accounts = accounts;
            _db = db;
            _passwordHasher = passwordHasher;
            _environment = environment;
        }

        // Store owner ------------------------------------------------------

        [HttpGet("owner/sign-up")]
        public IActionResult SignUp()
        {
            // Only owners skip the form; a signed-in Platform Admin has no access to the owner area.
            if (User.IsInRole(AuthRoles.Owner))
                return RedirectToAction("Index", "Owner");

            return View(new OwnerSignUpViewModel());
        }

        [HttpPost("owner/sign-up")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> SignUp(OwnerSignUpViewModel model, CancellationToken cancellationToken)
        {
            var result = await _accounts.SignUpAsync(
                new OwnerSignUpRequest(model.FullName, model.Phone, model.Email, model.ConfirmEmail, model.Password, model.AcceptedTerms),
                cancellationToken);

            if (!result.Succeeded)
            {
                AddErrors(result);
                model.Password = null; // never send the password back to the browser
                return View(model);
            }

            await SignInCookieAsync(result.Owner!);
            TempData["Welcome"] = "Account created. Add your store details to request review.";
            return RedirectToAction("Index", "Owner");
        }

        [HttpGet("owner/sign-in")]
        public IActionResult SignIn(string? returnUrl = null)
        {
            if (User.IsInRole(AuthRoles.Owner))
                return RedirectToAction("Index", "Owner");

            return View(new OwnerSignInViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost("owner/sign-in")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> SignIn(OwnerSignInViewModel model, CancellationToken cancellationToken)
        {
            var result = await _accounts.SignInAsync(
                new OwnerSignInRequest(model.Email, model.Password),
                cancellationToken);

            if (!result.Succeeded)
            {
                AddErrors(result);
                model.Password = null;
                return View(model);
            }

            await SignInCookieAsync(result.Owner!);

            // Only follow local return URLs (prevents open-redirect attacks).
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            return RedirectToAction("Index", "Owner");
        }

        [HttpPost("owner/sign-out")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignOutOwner()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(SignIn));
        }

        // Platform Admin ---------------------------------------------------

        [HttpGet("Account/SignIn")]
        public IActionResult AdminSignIn(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new SignInViewModel());
        }

        [HttpPost("Account/SignIn")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> AdminSignIn(SignInViewModel model, string? returnUrl = null, CancellationToken cancellationToken = default)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var email = model.Email.Trim().ToLowerInvariant();
            var user = await _db.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken);
            if (user is null || !user.IsPlatformAdmin || user.Status != "Active")
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return View(model);
            }

            var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
            if (verification == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return View(model);
            }
            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
                user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, AuthRoles.Admin),
                new("IsPlatformAdmin", "true")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
                await _db.SaveChangesAsync(cancellationToken);

            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction("Index", "Home");
        }

        // First-admin setup is deliberately available only while running locally in Development.
        [HttpGet("Account/SetupAdmin")]
        public async Task<IActionResult> SetupAdmin(CancellationToken cancellationToken)
        {
            if (!_environment.IsDevelopment()) return NotFound();
            if (await _db.Users.AnyAsync(x => x.IsPlatformAdmin, cancellationToken)) return Conflict("A Platform Admin already exists.");
            return View(new SetupAdminViewModel());
        }

        [HttpPost("Account/SetupAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetupAdmin(SetupAdminViewModel model, CancellationToken cancellationToken)
        {
            if (!_environment.IsDevelopment()) return NotFound();
            if (await _db.Users.AnyAsync(x => x.IsPlatformAdmin, cancellationToken)) return Conflict("A Platform Admin already exists.");
            if (!ModelState.IsValid) return View(model);

            var email = model.Email.Trim().ToLowerInvariant();
            if (await _db.Users.AnyAsync(x => x.Email == email, cancellationToken))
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
            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);
            _db.Users.Add(user);
            await _db.SaveChangesAsync(cancellationToken);
            TempData["SetupSuccess"] = "تم إنشاء حساب المدير. سجّل الدخول الآن.";
            return RedirectToAction(nameof(AdminSignIn));
        }

        [HttpPost("Account/SignOut")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignOutUser()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(AdminSignIn));
        }

        // Shared -----------------------------------------------------------

        [HttpGet("owner/access-denied")]
        [HttpGet("Account/AccessDenied")]
        public IActionResult AccessDenied() => View();

        private void AddErrors(AuthResult result)
        {
            foreach (var (key, message) in result.Errors)
                ModelState.AddModelError(key, message);
        }

        private Task SignInCookieAsync(AuthenticatedOwner owner)
            => OwnerSignIn.SignInAsync(HttpContext, owner);
    }
}
