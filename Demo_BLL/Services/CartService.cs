using Demo_BLL.Models;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _db;
    public CartService(AppDbContext db) => _db = db;

    // ---------- إيجاد السلة: متجر + (زبون أو ضيف) ----------
    private IQueryable<Cart> CartQuery(Guid tenantId, CartOwner o)
    {
        var q = _db.Carts.Where(c => c.TenantId == tenantId);
        if (o.CustomerId != null)
        {
            var id = o.CustomerId;
            return q.Where(c => c.CustomerId == id);
        }
        var token = o.GuestToken ?? string.Empty;
        return q.Where(c => c.CustomerId == null && c.GuestToken == token);
    }

    private Task<Cart?> FindCartAsync(Guid tenantId, CartOwner o) =>
        CartQuery(tenantId, o).Include(c => c.Items).FirstOrDefaultAsync();

    private async Task<Cart> GetOrCreateAsync(Guid tenantId, CartOwner o)
    {
        var cart = await FindCartAsync(tenantId, o);
        if (cart != null) return cart;
        cart = new Cart
        {
            TenantId = tenantId,
            CustomerId = o.CustomerId,
            GuestToken = o.CustomerId == null ? o.GuestToken : null,
            UpdatedAtUtc = DateTime.UtcNow
        };
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();
        return cart;
    }

    private Task<bool> StoreIsOpenAsync(Guid tenantId) =>
        _db.Tenants.AsNoTracking().AnyAsync(t => t.Id == tenantId && t.Status == "Active" && t.IsPublished);

    // منتجات السلة (Published بس) في قاموس بالـ Id
    private async Task<Dictionary<Guid, Product>> LoadProductsAsync(Guid tenantId, IEnumerable<Guid> ids)
    {
        var list = ids.Distinct().ToList();
        return await _db.Products.AsNoTracking()
            .Where(p => p.TenantId == tenantId && p.Status == "Published" && list.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);
    }

    // ---------- القراءة ----------
    public async Task<CartSummary> GetCartAsync(Guid tenantId, CartOwner owner)
    {
        var slug = await _db.Tenants.AsNoTracking().Where(t => t.Id == tenantId).Select(t => t.Slug).FirstAsync();
        var cart = await FindCartAsync(tenantId, owner);
        var summary = new CartSummary { TenantId = tenantId, StoreSlug = slug, CartId = cart?.Id ?? Guid.Empty };
        if (cart == null) return summary;

        // أي منتج اتحذف أو اتعمله Draft/Archive بيختفي من السلة (زي سلوك التصميم)
        var products = await LoadProductsAsync(tenantId, cart.Items.Select(i => i.ProductId));
        foreach (var i in cart.Items)
        {
            if (!products.TryGetValue(i.ProductId, out var p)) continue;
            summary.Lines.Add(new CartLineDto
            {
                ProductId = p.Id,
                Sku = p.SKU,
                Name = p.Name,
                UnitPrice = p.Price,
                Quantity = i.Quantity,
                Stock = p.StockQty,
                PreviousPrice = i.PriceWhenAdded != p.Price ? i.PriceWhenAdded : null
            });
        }

        summary.Subtotal = summary.Lines.Sum(l => l.LineTotal);
        summary.RequestedCode = cart.DiscountCode;
        await ApplyDiscountAsync(summary, cart.DiscountCode, tenantId);
        return summary;
    }

    public async Task<int> GetItemCountAsync(Guid tenantId, CartOwner owner)
    {
        // التصميم الأصلي بيعرض عدد الأصناف (مش مجموع الكميات) على Bag
        var cartId = await CartQuery(tenantId, owner).Select(c => (Guid?)c.Id).FirstOrDefaultAsync();
        if (cartId == null) return 0;
        return await _db.CartItems
            .Where(i => i.CartId == cartId)
            .Join(_db.Products.Where(p => p.TenantId == tenantId && p.Status == "Published"),
                  i => i.ProductId, p => p.Id, (i, p) => i.Id)
            .CountAsync();
    }

    // ---------- الخصم: نفس قواعد التصميم، على جدول Discounts ----------
    private async Task ApplyDiscountAsync(CartSummary s, string? code, Guid tenantId)
    {
        if (string.IsNullOrWhiteSpace(code)) return;
        var d = await _db.Discounts.AsNoTracking().FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Code == code);
        if (d == null) { s.CodeMessage = $"{code} is not a valid code."; return; }

        var now = DateTime.UtcNow;
        string? problem = null;
        if (!d.IsActive) problem = "disabled";
        else if (d.UsageLimit != null && d.UsedCount >= d.UsageLimit) problem = "expired";
        else if (d.StartsAtUtc != null && now < d.StartsAtUtc) problem = "not active yet";
        else if (d.EndsAtUtc != null && now > d.EndsAtUtc) problem = "expired";

        if (problem != null) { s.CodeMessage = $"{d.Code} is {problem}."; return; }
        if (s.Subtotal < d.MinSubtotal) { s.CodeMessage = $"{d.Code} needs an order of EGP {d.MinSubtotal:N0} or more."; return; }

        var amount = d.Type == "Percentage"
            ? Math.Round(s.Subtotal * d.Value / 100m, 2, MidpointRounding.AwayFromZero)
            : d.Value;
        s.DiscountId = d.Id;
        s.DiscountCode = d.Code;
        s.Discount = Math.Min(amount, s.Subtotal);   // قيد Orders: DiscountTotal <= Subtotal
    }

    // ---------- التعديل ----------
    public async Task<CartResult> AddItemAsync(Guid tenantId, CartOwner owner, Guid productId, int quantity)
    {
        if (!await StoreIsOpenAsync(tenantId)) return CartResult.Fail("This store is not open for orders.");
        var p = await _db.Products.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == productId && x.TenantId == tenantId && x.Status == "Published");
        if (p == null) return CartResult.Fail("This product is not available.");
        if (p.StockQty <= 0) return CartResult.Fail("This product is sold out.");

        var cart = await GetOrCreateAsync(tenantId, owner);
        var qty = Math.Clamp(quantity, 1, p.StockQty);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            item.Quantity = Math.Min(item.Quantity + qty, p.StockQty);
            item.PriceWhenAdded = p.Price;
        }
        else
        {
            cart.Items.Add(new CartItem { TenantId = tenantId, ProductId = productId, Quantity = qty, PriceWhenAdded = p.Price });
        }
        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return CartResult.Ok($"{p.Name} added to your bag");
    }

    public async Task<CartResult> ChangeQuantityAsync(Guid tenantId, CartOwner owner, Guid productId, int delta)
    {
        var cart = await FindCartAsync(tenantId, owner);
        var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId);
        if (cart == null || item == null) return CartResult.Fail("Item not found in your bag.");

        var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == productId && x.TenantId == tenantId);
        var stock = p?.StockQty ?? item.Quantity;
        var q = Math.Clamp(item.Quantity + delta, 1, 99);
        if (delta > 0 && q > stock) q = Math.Max(stock, 1);
        item.Quantity = q;
        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return CartResult.Ok();
    }

    public async Task<CartResult> RemoveItemAsync(Guid tenantId, CartOwner owner, Guid productId)
    {
        var cart = await FindCartAsync(tenantId, owner);
        var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId);
        if (cart == null || item == null) return CartResult.Fail("Item not found in your bag.");
        _db.CartItems.Remove(item);
        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return CartResult.Ok("Removed from your bag");
    }

    public async Task<CartResult> ApplyCodeAsync(Guid tenantId, CartOwner owner, string? code)
    {
        var cart = await GetOrCreateAsync(tenantId, owner);
        cart.DiscountCode = string.IsNullOrWhiteSpace(code) ? null : code.Trim().ToUpperInvariant();
        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return CartResult.Ok();
    }

    public async Task AcknowledgePricesAsync(Guid tenantId, CartOwner owner)
    {
        var cart = await FindCartAsync(tenantId, owner);
        if (cart == null) return;
        var products = await LoadProductsAsync(tenantId, cart.Items.Select(i => i.ProductId));
        foreach (var i in cart.Items)
            if (products.TryGetValue(i.ProductId, out var p)) i.PriceWhenAdded = p.Price;
        await _db.SaveChangesAsync();
    }

    public async Task MergeGuestCartAsync(Guid tenantId, string guestToken, Guid customerId)
    {
        var guest = await _db.Carts.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.CustomerId == null && c.GuestToken == guestToken);
        if (guest == null) return;

        var mine = await _db.Carts.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.CustomerId == customerId);
        if (mine == null)
        {
            guest.CustomerId = customerId;
            guest.GuestToken = null;
        }
        else
        {
            foreach (var gi in guest.Items.ToList())
            {
                var same = mine.Items.FirstOrDefault(i => i.ProductId == gi.ProductId);
                if (same != null) same.Quantity += gi.Quantity;
                else mine.Items.Add(new CartItem { TenantId = tenantId, ProductId = gi.ProductId, Quantity = gi.Quantity, PriceWhenAdded = gi.PriceWhenAdded });
            }
            _db.Carts.Remove(guest);
            mine.UpdatedAtUtc = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
    }

    // ---------- التسليم لطلعت ----------
    public async Task<CheckoutHandoff?> GetCheckoutHandoffAsync(Guid tenantId, CartOwner owner)
    {
        var summary = await GetCartAsync(tenantId, owner);
        if (summary.Lines.Count == 0) return null;

        var name = await _db.Tenants.AsNoTracking().Where(t => t.Id == tenantId).Select(t => t.Name).FirstAsync();
        var settings = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(s => s.TenantId == tenantId);

        return new CheckoutHandoff
        {
            CartId = summary.CartId,
            TenantId = tenantId,
            StoreName = name,
            StoreSlug = summary.StoreSlug,
            CustomerId = owner.CustomerId,
            GuestToken = owner.CustomerId == null ? owner.GuestToken : null,
            AllowGuestCheckout = settings?.AllowGuestCheckout ?? true,
            Currency = settings?.Currency ?? "EGP",
            ShippingFlatFee = settings?.ShippingFlatFee ?? 0,
            Lines = summary.Lines.Select(l => new CheckoutLine(l.ProductId, l.Sku, l.Name, l.UnitPrice, l.Quantity)).ToList(),
            Subtotal = summary.Subtotal,
            DiscountId = summary.DiscountId,
            DiscountCode = summary.DiscountCode,
            Discount = summary.Discount,
            TotalBeforeDelivery = summary.TotalBeforeDelivery
        };
    }
}
