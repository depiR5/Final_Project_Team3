using System.Security.Claims;
using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OnlineDemo_PL.Security;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IOwnerAccountService _accounts;

        public AccountController(IOwnerAccountService accounts)
        {
            _accounts = accounts;
        }

        [HttpGet("owner/sign-up")]
        public IActionResult SignUp()
        {
            if (User.Identity?.IsAuthenticated == true)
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
            if (User.Identity?.IsAuthenticated == true)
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
            return RedirectToAction("SignIn");
        }

        [HttpGet("owner/access-denied")]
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
