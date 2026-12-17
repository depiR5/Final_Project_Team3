using Localy.Mvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Localy.Mvc.Controllers;

public class ProductsController : Controller
{
    private readonly LocalyDbContext _context;

    public ProductsController(LocalyDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Dashboard()
    {
        var totalProducts = await _context.Products.CountAsync();
        var publishedProducts = await _context.Products.CountAsync(p => p.Status == "Published");
        var draftProducts = await _context.Products.CountAsync(p => p.Status == "Draft");
        var lowStockProducts = await _context.Products.CountAsync(p => p.StockQty <= 5);
        var totalOrders = await _context.Orders.CountAsync();

        var recentProducts = await _context.Products
            .OrderByDescending(p => p.CreatedAtUtc)
            .Take(5)
            .ToListAsync();

        ViewBag.TotalProducts = totalProducts;
        ViewBag.PublishedProducts = publishedProducts;
        ViewBag.DraftProducts = draftProducts;
        ViewBag.LowStockProducts = lowStockProducts;
        ViewBag.TotalOrders = totalOrders;

        return View(recentProducts);
    }

    public async Task<IActionResult> Index(Guid? tenantId)
    {
        var query = _context.Products.AsNoTracking().AsQueryable();

        if (tenantId.HasValue && tenantId.Value != Guid.Empty)
        {
            query = query.Where(p => p.TenantId == tenantId.Value);
        }

        var products = await query
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync();

        ViewBag.TenantId = tenantId;
        return View(products);
    }


    [HttpGet]
    public IActionResult Create()
    {
        var model = new Localy.Mvc.Models.Product
        {
            Currency = "EGP",
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Localy.Mvc.Models.Product product)
    {
        if (product.Id == Guid.Empty)
        {
            product.Id = Guid.NewGuid();
        }

        if (product.TenantId == Guid.Empty)
        {
            var firstTenantId = await _context.Tenants
                .Select(t => (Guid?)t.Id)
                .FirstOrDefaultAsync();

            if (!firstTenantId.HasValue)
            {
                ModelState.AddModelError("", "لا يوجد متجر (Tenant) في قاعدة البيانات بعد. أضف متجرًا أولاً.");
                return View(product);
            }

            product.TenantId = firstTenantId.Value;
        }

        if (string.IsNullOrWhiteSpace(product.Currency))
        {
            product.Currency = "EGP";
        }

        var allowedStatuses = new[] { "Archived", "Published", "Draft" };
        if (string.IsNullOrWhiteSpace(product.Status) || !allowedStatuses.Contains(product.Status))
        {
            product.Status = "Published";
        }

        if (product.CreatedAtUtc == default)
        {
            product.CreatedAtUtc = DateTime.UtcNow;
        }

        if (string.IsNullOrWhiteSpace(product.Slug))
        {
            var baseSlug = string.IsNullOrWhiteSpace(product.Name)
                ? Guid.NewGuid().ToString("N")[..8]
                : product.Name.Trim().ToLower().Replace(" ", "-");

            product.Slug = $"{baseSlug}-{Guid.NewGuid().ToString("N")[..6]}";
        }

        // تجاهل التحقق من Navigation Properties إن وجدت
        ModelState.Remove(nameof(Localy.Mvc.Models.Product.Id));
        ModelState.Remove(nameof(Localy.Mvc.Models.Product.TenantId));
        ModelState.Remove(nameof(Localy.Mvc.Models.Product.Slug));
        ModelState.Remove(nameof(Localy.Mvc.Models.Product.CreatedAtUtc));
        ModelState.Remove("Tenant");
        ModelState.Remove("Category");

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Localy.Mvc.Models.Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        ModelState.Remove(nameof(Localy.Mvc.Models.Product.Slug));

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        try
        {
            if (string.IsNullOrWhiteSpace(product.Slug))
            {
                var baseSlug = string.IsNullOrWhiteSpace(product.Name)
                    ? Guid.NewGuid().ToString("N")[..8]
                    : product.Name.Trim().ToLower().Replace(" ", "-");

                product.Slug = $"{baseSlug}-{Guid.NewGuid().ToString("N")[..6]}";
            }

            var allowedStatuses = new[] { "Archived", "Published", "Draft" };
            if (string.IsNullOrWhiteSpace(product.Status) || !allowedStatuses.Contains(product.Status))
            {
                product.Status = "Published";
            }

            _context.Update(product);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.Products.AnyAsync(p => p.Id == product.Id);
            if (!exists)
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }


}