using Demo_BLL.DTOs.Stores;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Security;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers;

[Authorize]
[Route("{slug}/account/addresses")]
public class CustomerAddressController : Controller
{
    private readonly ICustomerAddressService _addresses;
    private readonly IStoreLookupService _stores;

    public CustomerAddressController(ICustomerAddressService addresses, IStoreLookupService stores)
    {
        _addresses = addresses;
        _stores = stores;
    }

    private Guid UserId => User.GetUserId()!.Value;

    [HttpGet("")]
    public async Task<IActionResult> Index(string slug, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        FillStore(store);

        var items = await _addresses.ListAsync(store.Id, UserId, ct);
        return View(new CustomerAddressListViewModel { HasCustomer = items is not null, Items = items ?? [] });
    }

    [HttpGet("new")]
    public async Task<IActionResult> Create(string slug, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();

        FillStore(store, isNew: true);
        return View("Form", new CustomerAddressViewModel());
    }

    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string slug, CustomerAddressViewModel model, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        FillStore(store, isNew: true);

        if (!ModelState.IsValid) return View("Form", model);

        var result = await _addresses.CreateAsync(store.Id, UserId, model.ToRequest(), ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View("Form", model);
        }

        TempData["Success"] = "تم إضافة العنوان.";
        return RedirectToAction(nameof(Index), new { slug = store.Slug });
    }

    [HttpGet("{id:guid}/edit")]
    public async Task<IActionResult> Edit(string slug, Guid id, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();

        var address = await _addresses.GetAsync(store.Id, UserId, id, ct);
        if (address is null) return NotFound();

        FillStore(store, isNew: false, id);
        return View("Form", new CustomerAddressViewModel
        {
            Label = address.Label,
            City = address.City,
            Area = address.Area,
            AddressLine = address.AddressLine,
            IsDefault = address.IsDefault
        });
    }

    [HttpPost("{id:guid}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string slug, Guid id, CustomerAddressViewModel model, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        FillStore(store, isNew: false, id);

        if (!ModelState.IsValid) return View("Form", model);

        var result = await _addresses.UpdateAsync(store.Id, UserId, id, model.ToRequest(), ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View("Form", model);
        }

        TempData["Success"] = "تم حفظ العنوان.";
        return RedirectToAction(nameof(Index), new { slug = store.Slug });
    }

    [HttpPost("{id:guid}/default")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> SetDefault(string slug, Guid id, CancellationToken ct) =>
        RunAsync(slug, store => _addresses.SetDefaultAsync(store.Id, UserId, id, ct), "تم تحديد العنوان الافتراضي.", ct);

    [HttpPost("{id:guid}/delete")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(string slug, Guid id, CancellationToken ct) =>
        RunAsync(slug, store => _addresses.DeleteAsync(store.Id, UserId, id, ct), "تم حذف العنوان.", ct);

    private async Task<IActionResult> RunAsync(
        string slug,
        Func<StoreInfo, Task<Demo_BLL.DTOs.Common.OperationResult>> action,
        string successMessage,
        CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();

        var result = await action(store);
        if (result.Succeeded) TempData["Success"] = successMessage;
        else TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index), new { slug = store.Slug });
    }

    private void FillStore(StoreInfo store, bool isNew = false, Guid? id = null)
    {
        ViewData["Slug"] = store.Slug;
        ViewData["StoreName"] = store.Name;
        ViewData["IsNew"] = isNew;
        ViewData["Id"] = id;
    }
}
