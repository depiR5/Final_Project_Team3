using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Security;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers
{
    /// <summary>"My account": personal information and password.</summary>
    [Route("owner/account")]
    public class OwnerAccountController : OwnerControllerBase
    {
        private readonly IOwnerAccountService _accounts;

        public OwnerAccountController(IStoreService stores, IOwnerAccountService accounts) : base(stores)
        {
            _accounts = accounts;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var profile = await _accounts.GetProfileAsync(UserId, cancellationToken);
            if (profile is null)
                return RedirectToAction("SignIn", "Account");

            ViewData["Active"] = "account";
            return View(new AccountProfileViewModel { FullName = profile.FullName, Phone = profile.Phone, Email = profile.Email });
        }

        [HttpPost("profile")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(AccountProfileViewModel model, CancellationToken cancellationToken)
        {
            var result = await _accounts.UpdateProfileAsync(
                UserId,
                new UpdateOwnerProfileRequest(model.FullName, model.Phone, model.Email),
                cancellationToken);

            if (!result.Succeeded)
            {
                foreach (var (key, message) in result.Errors)
                    ModelState.AddModelError(key, message);
                ViewData["Active"] = "account";
                return View("Index", model);
            }

            // Name / email are stored in the sign-in cookie, so refresh it.
            await OwnerSignIn.SignInAsync(HttpContext, result.Owner!);
            TempData["Notice"] = "Account details saved";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken cancellationToken)
        {
            var result = await _accounts.ChangePasswordAsync(
                UserId,
                new ChangePasswordRequest(model.CurrentPassword, model.NewPassword),
                cancellationToken);

            if (!result.Succeeded)
            {
                ModelState.AddErrors(result);
                var profile = await _accounts.GetProfileAsync(UserId, cancellationToken);
                ViewData["Active"] = "account";
                return View("Index", new AccountProfileViewModel
                {
                    FullName = profile?.FullName,
                    Phone = profile?.Phone,
                    Email = profile?.Email
                });
            }

            TempData["Notice"] = "Password updated";
            return RedirectToAction(nameof(Index));
        }
    }
}
