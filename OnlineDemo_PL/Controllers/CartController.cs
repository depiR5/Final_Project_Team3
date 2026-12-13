using Demo_BLL.Services;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Services;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers;

// السلة: /{slug}/cart. كل متجر له سلة منفصلة، ومربوطة بحساب الزبون لو مسجل (غير كده بالضيف)
public class CartController : StorefrontControllerBase
{
    public CartController(IStorefrontService storefront, ICartService carts, ICurrentCustomerService currentCustomer)
        : base(storefront, carts, currentCustomer) { }

    public async Task<IActionResult> Index(string slug)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();

        var cart = await Carts.GetCartAsync(store.Id, await GetCartOwnerAsync(store.Id));
        return View(new CartViewModel
        {
            Store = store,
            Cart = cart,
            CanOrder = store.IsOpen,
            CodeInput = cart.RequestedCode
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(string slug, Guid productId, int qty = 1)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();

        var r = await Carts.AddItemAsync(store.Id, await GetCartOwnerAsync(store.Id), productId, qty);
        Toast(r.Message);
        return RedirectToAction("Product", "Store", new { slug, id = productId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Change(string slug, Guid productId, int delta)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();
        await Carts.ChangeQuantityAsync(store.Id, await GetCartOwnerAsync(store.Id), productId, delta);
        return RedirectToAction(nameof(Index), new { slug });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(string slug, Guid productId)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();
        var r = await Carts.RemoveItemAsync(store.Id, await GetCartOwnerAsync(store.Id), productId);
        Toast(r.Message);
        return RedirectToAction(nameof(Index), new { slug });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyCode(string slug, string? code)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();
        await Carts.ApplyCodeAsync(store.Id, await GetCartOwnerAsync(store.Id), code);
        return RedirectToAction(nameof(Index), new { slug });
    }

    // "Continue to checkout": الزبون شاف الأسعار الجديدة ووافق، وبعدها نسلّم السلة لـ Checkout بتاع طلعت
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(string slug)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();
        if (!store.IsOpen) return RedirectToAction(nameof(Index), new { slug });

        var owner = await GetCartOwnerAsync(store.Id);
        var cart = await Carts.GetCartAsync(store.Id, owner);
        if (cart.Lines.Count == 0 || cart.HasStockProblem)
        {
            Toast(cart.Lines.Count == 0 ? "Your bag is empty." : "Lower the quantity of items marked as limited.");
            return RedirectToAction(nameof(Index), new { slug });
        }

        await Carts.AcknowledgePricesAsync(store.Id, owner);

        // TODO (طلعت): لما صفحة الـ Checkout تجهز، بدّل السطر ده بـ:
        //   return RedirectToAction("Index", "Checkout", new { slug });
        // والـ CheckoutController ينادي Carts.GetCheckoutHandoffAsync(store.Id, owner)
        return RedirectToAction(nameof(Handoff), new { slug });
    }

    // صفحة مؤقتة بتعرض اللي هيتسلم لطلعت (عشان الاتفاق على الشكل). تتشال لما الـ Checkout الحقيقي يتعمل.
    public async Task<IActionResult> Handoff(string slug)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();
        var data = await Carts.GetCheckoutHandoffAsync(store.Id, await GetCartOwnerAsync(store.Id));
        if (data == null) return RedirectToAction(nameof(Index), new { slug });
        return View(data);
    }
}
