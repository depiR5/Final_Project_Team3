using Demo_BLL.DTOs.Stores;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Security;

namespace OnlineDemo_PL.Controllers;

[Authorize]
[Route("{slug}/account/orders")]
public class CustomerOrdersController : Controller
{
    private const int PageSize = 10;

    private readonly ICustomerOrdersService _orders;
    private readonly IStoreLookupService _stores;

    public CustomerOrdersController(ICustomerOrdersService orders, IStoreLookupService stores)
    {
        _orders = orders;
        _stores = stores;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string slug, int page = 1, CancellationToken ct = default)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();
        FillStore(store);

        var result = await _orders.ListAsync(store.Id, User.GetUserId()!.Value, page, PageSize, ct);
        return View(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Details(string slug, Guid id, CancellationToken ct)
    {
        var store = await _stores.GetActiveStoreAsync(slug, ct);
        if (store is null) return NotFound();

        var order = await _orders.GetAsync(store.Id, User.GetUserId()!.Value, id, ct);
        if (order is null) return NotFound();

        FillStore(store);
        return View(order);
    }

    private void FillStore(StoreInfo store)
    {
        ViewData["Slug"] = store.Slug;
        ViewData["StoreName"] = store.Name;
        ViewData["Currency"] = store.Currency;
    }
}
