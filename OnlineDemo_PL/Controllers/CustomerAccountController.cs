using Demo_BLL.DTOs.Customers;
using Demo_BLL.DTOs.Stores;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Security;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers;

[Route("{slug}/account")]
public class CustomerAccountController : Controller
{
    private readonly ICustomerAuthService _customers;
    private readonly IStoreLookupService _stores;

    public CustomerAccountController(ICustomerAuthService customers, IStoreLookupService stores)
    {
        _customers = customers;
        _stores = stores;
    }

    [HttpGet("register")]
    public async Task<IActionResult> Register(string slug, string? returnUrl, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        if (User.Identity?.IsAuthenticated == true) return RedirectAfterAuth(store.Slug, returnUrl);

        FillStore(store);
        return View(new CustomerRegisterViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string slug, CustomerRegisterViewModel model, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        FillStore(store);

        if (!ModelState.IsValid) return View(model);

        var result = await _customers.RegisterAsync(
            store.Id,
            new CustomerRegisterRequest(model.FullName, model.Email, model.Phone, model.Password),
            ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        await SignInAsync(result, isPersistent: false);
        return RedirectAfterAuth(store.Slug, model.ReturnUrl);
    }

    [HttpGet("login")]
    public async Task<IActionResult> Login(string slug, string? returnUrl, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        if (User.Identity?.IsAuthenticated == true) return RedirectAfterAuth(store.Slug, returnUrl);

        FillStore(store);
        return View(new CustomerLoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string slug, CustomerLoginViewModel model, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        FillStore(store);

        if (!ModelState.IsValid) return View(model);

        var result = await _customers.LoginAsync(store.Id, model.Email, model.Password, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        await SignInAsync(result, model.RememberMe);
        return RedirectAfterAuth(store.Slug, model.ReturnUrl);
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(string slug)
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToStore(slug);
    }

    private Task SignInAsync(CustomerAuthResult result, bool isPersistent) =>
        HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            PrincipalFactory.Create(result.User!),
            new AuthenticationProperties { IsPersistent = isPersistent });

    private void FillStore(StoreInfo store)
    {
        ViewData["Slug"] = store.Slug;
        ViewData["StoreName"] = store.Name;
    }

    // The shop front is owned by the shop-front owner; until it exists "/{slug}" may 404.
    private IActionResult RedirectToStore(string slug) => Redirect("/" + slug);

    private IActionResult RedirectAfterAuth(string slug, string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToStore(slug);
}
