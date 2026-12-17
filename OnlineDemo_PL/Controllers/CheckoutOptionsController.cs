using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers;

/// <summary>
/// "Sign in or continue as guest" step before the Checkout.
/// The cart sends the buyer here with ?returnUrl=/{slug}/checkout (the Checkout page itself belongs to the Checkout owner).
/// </summary>
[Route("{slug}/account/checkout-options")]
public class CheckoutOptionsController : Controller
{
    private readonly IStoreLookupService _stores;

    public CheckoutOptionsController(IStoreLookupService stores) => _stores = stores;

    [HttpGet("")]
    public async Task<IActionResult> Index(string slug, string? returnUrl, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();

        var target = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : $"/{store.Slug}/checkout";

        // Already signed in: nothing to choose.
        if (User.Identity?.IsAuthenticated == true) return LocalRedirect(target);

        return View(new CheckoutOptionsViewModel
        {
            Slug = store.Slug,
            StoreName = store.Name,
            AllowGuest = store.AllowGuestCheckout,
            ReturnUrl = target
        });
    }
}
