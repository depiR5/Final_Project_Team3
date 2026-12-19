using Demo_BLL.Models;
using Demo_BLL.Services;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Services;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers;

// أساس مشترك لـ StoreController وCartController:
// 1) تحميل المتجر من الـ slug  2) معاينة المالك  3) تحديد صاحب السلة (زبون أو ضيف)  4) تجهيز الـ header
public abstract class StorefrontControllerBase : Controller
{
    protected const string GuestCookie = "guest_token";
    protected readonly IStorefrontService Storefront;
    protected readonly ICartService Carts;
    protected readonly ICurrentCustomerService CurrentCustomer;
    private CartOwner? _owner;

    protected StorefrontControllerBase(IStorefrontService storefront, ICartService carts, ICurrentCustomerService currentCustomer)
    {
        Storefront = storefront;
        Carts = carts;
        CurrentCustomer = currentCustomer;
    }

    // صاحب السلة: الزبون المسجّل في المتجر ده (من ICurrentCustomerService بتاعة أحمد) أو ضيف بـ cookie.
    // بنخزّن النتيجة في الطلب الواحد، عشان لو الـ cookie لسه جديدة ما نولّدش توكن تاني مختلف.
    protected async Task<CartOwner> GetCartOwnerAsync(Guid tenantId)
    {
        if (_owner != null) return _owner;

        var guestToken = Request.Cookies[GuestCookie];
        var customerId = await CurrentCustomer.GetCustomerIdAsync(HttpContext.RequestAborted);

        if (customerId != null)
        {
            // الزبون مسجّل دخول: لو كان معاه سلة ضيف في المتجر ده ندمجها في سلة حسابه.
            // الـ cookie بنسيبها (هي مشتركة بين كل المتاجر، والدمج بيمسح سلة الضيف بتاعة المتجر ده بس).
            if (!string.IsNullOrEmpty(guestToken))
                await Carts.MergeGuestCartAsync(tenantId, guestToken, customerId.Value);
            return _owner = new CartOwner(customerId, null);
        }

        if (string.IsNullOrEmpty(guestToken))
        {
            guestToken = Guid.NewGuid().ToString("N");
            Response.Cookies.Append(GuestCookie, guestToken, new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });
        }
        return _owner = new CartOwner(null, guestToken);
    }

    // معاينة المالك: المتجر اللي لسه مش منشور بيظهر للمالك بس.
    // مؤقتًا بنفعّلها بـ ?preview=1 (بتتخزن في cookie). لما يتعمل تسجيل دخول المالك بنستبدلها بفحص الصلاحيات.
    private bool IsPreview(string slug)
    {
        var key = "preview_" + slug;
        if (Request.Query.ContainsKey("preview"))
        {
            Response.Cookies.Append(key, "1", new CookieOptions { HttpOnly = true, IsEssential = true });
            return true;
        }
        return Request.Cookies[key] == "1";
    }

    // بيرجّع null لو المتجر مش موجود أو مش متاح للزبون (والمعاينة مش مفعّلة)
    protected async Task<StorefrontInfo?> LoadStoreAsync(string slug, string? searchQuery = null)
    {
        var store = await Storefront.GetStoreBySlugAsync(slug);
        if (store == null) return null;
        if (!store.IsOpen && !IsPreview(slug)) return null;

        ViewData["Header"] = new StoreHeaderViewModel
        {
            Name = store.Name,
            Slug = store.Slug,
            Accent = store.AccentColor,
            IsOpen = store.IsOpen,
            Banner = store.ClosedMessage,
            BagCount = await Carts.GetItemCountAsync(store.Id, await GetCartOwnerAsync(store.Id)),
            SearchQuery = searchQuery
        };
        ViewData["Title"] = store.Name;
        return store;
    }

    protected void Toast(string? message)
    {
        if (!string.IsNullOrEmpty(message)) TempData["Toast"] = message;
    }
}
