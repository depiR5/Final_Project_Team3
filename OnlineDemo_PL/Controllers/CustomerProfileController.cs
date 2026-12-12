using Demo_BLL.DTOs.Customers;
using Demo_BLL.DTOs.Stores;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Security;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers;

[Authorize]
[Route("{slug}/account")]
public class CustomerProfileController : Controller
{
    private readonly ICustomerProfileService _profiles;
    private readonly IUserAuthService _users;
    private readonly IStoreLookupService _stores;

    public CustomerProfileController(ICustomerProfileService profiles, IUserAuthService users, IStoreLookupService stores)
    {
        _profiles = profiles;
        _users = users;
        _stores = stores;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> Profile(string slug, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();

        var profile = await _profiles.GetAsync(store.Id, User.GetUserId()!.Value, ct);
        if (profile is null) return await ForceSignOutAsync(store.Slug);

        FillStore(store);
        return View(new CustomerProfileViewModel
        {
            Email = profile.Email,
            FullName = profile.FullName,
            Phone = profile.Phone ?? string.Empty
        });
    }

    [HttpPost("profile")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(string slug, CustomerProfileViewModel model, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        FillStore(store);

        var userId = User.GetUserId()!.Value;
        var profile = await _profiles.GetAsync(store.Id, userId, ct);
        if (profile is null) return await ForceSignOutAsync(store.Slug);
        model.Email = profile.Email; // never taken from the form

        if (!ModelState.IsValid) return View(model);

        var result = await _profiles.UpdateAsync(store.Id, userId, new UpdateProfileRequest(model.FullName, model.Phone), ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        // The display name lives in the cookie: refresh it, keeping "remember me".
        var updated = await _users.GetByIdAsync(userId, ct);
        if (updated is not null)
        {
            var current = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                PrincipalFactory.Create(updated),
                current.Properties);
        }

        TempData["Success"] = "تم حفظ بياناتك.";
        return RedirectToAction(nameof(Profile), new { slug = store.Slug });
    }

    [HttpGet("password")]
    public async Task<IActionResult> ChangePassword(string slug, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();

        FillStore(store);
        return View(new CustomerChangePasswordViewModel());
    }

    [HttpPost("password")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string slug, CustomerChangePasswordViewModel model, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        FillStore(store);

        if (!ModelState.IsValid) return View(model);

        var result = await _users.ChangePasswordAsync(User.GetUserId()!.Value, model.CurrentPassword, model.NewPassword, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(new CustomerChangePasswordViewModel());
        }

        TempData["Success"] = "تم تغيير كلمة المرور.";
        return RedirectToAction(nameof(ChangePassword), new { slug = store.Slug });
    }

    private void FillStore(StoreInfo store)
    {
        ViewData["Slug"] = store.Slug;
        ViewData["StoreName"] = store.Name;
    }

    private async Task<IActionResult> ForceSignOutAsync(string slug)
    {
        // Account was suspended or deleted while the cookie was still valid.
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/" + slug);
    }
}
