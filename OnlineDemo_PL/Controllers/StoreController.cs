using Demo_BLL.Models;
using Demo_BLL.Services;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Services;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers;

// واجهة المتجر اللي بيشوفها الزبون: /{slug} و/{slug}/catalog و/{slug}/product/{id}
public class StoreController : StorefrontControllerBase
{
    public StoreController(IStorefrontService storefront, ICartService carts, ICurrentCustomerService currentCustomer)
        : base(storefront, carts, currentCustomer) { }

    // Storefront home
    public async Task<IActionResult> Index(string slug)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();

        return View(new StoreHomeViewModel
        {
            Store = store,
            Categories = await Storefront.GetCategoriesAsync(store.Id),
            NewArrivals = await Storefront.GetNewArrivalsAsync(store.Id, 4)
        });
    }

    // Catalogue: تصنيف + بحث + سعر + متاح فقط + ترتيب
    public async Task<IActionResult> Catalog(string slug, string? cat, string? q, decimal? min, decimal? max, bool inStock = false, string sort = "new")
    {
        var store = await LoadStoreAsync(slug, q);
        if (store == null) return NotFound();

        var filter = new ProductFilter
        {
            CategorySlug = cat,
            Query = q,
            MinPrice = min,
            MaxPrice = max,
            InStockOnly = inStock,
            Sort = sort switch { "low" => ProductSort.PriceLow, "high" => ProductSort.PriceHigh, _ => ProductSort.Newest }
        };
        var categories = await Storefront.GetCategoriesAsync(store.Id);

        return View(new CatalogViewModel
        {
            Store = store,
            Products = await Storefront.GetProductsAsync(store.Id, filter),
            Categories = categories,
            TotalCount = categories.Sum(c => c.Count),
            Category = string.IsNullOrWhiteSpace(cat) ? "All" : cat,
            Query = q,
            Min = min,
            Max = max,
            InStock = inStock,
            Sort = sort
        });
    }

    // Product detail
    public async Task<IActionResult> Product(string slug, Guid id)
    {
        var store = await LoadStoreAsync(slug);
        if (store == null) return NotFound();

        var product = await Storefront.GetProductAsync(store.Id, id);
        if (product == null) return NotFound();

        return View(new ProductDetailViewModel
        {
            Store = store,
            Product = product,
            Related = await Storefront.GetRelatedAsync(store.Id, id, 3),
            CanOrder = store.IsOpen && product.Stock > 0
        });
    }
}
