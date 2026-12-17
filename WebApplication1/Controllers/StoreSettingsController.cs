using Localy.Mvc.Data;
using Localy.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Localy.Mvc.Controllers;

public class StoreSettingsController : Controller
{
    private readonly LocalyDbContext _context;

    public StoreSettingsController(LocalyDbContext context)
    {
        _context = context;
    }

    public class StoreSettingsViewModel
    {
        public Guid TenantId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Status { get; set; } = "Draft";
        public bool IsPublished { get; set; }
        public string? SuspensionReason { get; set; }

        public string? Description { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string Currency { get; set; } = "EGP";
        public string DefaultLocale { get; set; } = "ar-EG";
        public decimal ShippingFlatFee { get; set; }
        public bool AllowGuestCheckout { get; set; } = true;
    }

    // GET: /StoreSettings
    public async Task<IActionResult> Index()
    {
        var tenant = await _context.Tenants.FirstOrDefaultAsync();
        if (tenant == null)
        {
            ViewBag.NoTenant = true;
            return View(new StoreSettingsViewModel());
        }

        var settings = await _context.StoreSettings
            .FirstOrDefaultAsync(s => s.TenantId == tenant.Id);

        var vm = new StoreSettingsViewModel
        {
            TenantId = tenant.Id,
            StoreName = tenant.Name,
            Slug = tenant.Slug,
            Status = tenant.Status,
            IsPublished = tenant.IsPublished,
            SuspensionReason = tenant.SuspensionReason,
            Description = settings?.Description,
            ContactEmail = settings?.ContactEmail,
            ContactPhone = settings?.ContactPhone,
            Currency = settings?.Currency ?? "EGP",
            DefaultLocale = settings?.DefaultLocale ?? "ar-EG",
            ShippingFlatFee = settings?.ShippingFlatFee ?? 0m,
            AllowGuestCheckout = settings?.AllowGuestCheckout ?? true
        };

        return View(vm);
    }

    // POST: /StoreSettings
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(StoreSettingsViewModel vm)
    {
        var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.Id == vm.TenantId);
        if (tenant == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(vm.StoreName))
        {
            ModelState.AddModelError(nameof(vm.StoreName), "اسم المتجر مطلوب.");
        }

        if (!ModelState.IsValid)
        {
            vm.Status = tenant.Status;
            vm.SuspensionReason = tenant.SuspensionReason;
            return View(vm);
        }

        tenant.Name = vm.StoreName.Trim();
        if (!string.IsNullOrWhiteSpace(vm.Slug))
        {
            tenant.Slug = vm.Slug.Trim().ToLower().Replace(" ", "-");
        }
        tenant.IsPublished = vm.IsPublished;
        tenant.UpdatedAtUtc = DateTime.UtcNow;

        var settings = await _context.StoreSettings
            .FirstOrDefaultAsync(s => s.TenantId == tenant.Id);

        if (settings == null)
        {
            settings = new StoreSettings
            {
                TenantId = tenant.Id
            };
            _context.StoreSettings.Add(settings);
        }

        settings.Description = vm.Description?.Trim();
        settings.ContactEmail = vm.ContactEmail?.Trim();
        settings.ContactPhone = vm.ContactPhone?.Trim();
        settings.Currency = string.IsNullOrWhiteSpace(vm.Currency) ? "EGP" : vm.Currency.Trim().ToUpper();
        settings.DefaultLocale = string.IsNullOrWhiteSpace(vm.DefaultLocale) ? "ar-EG" : vm.DefaultLocale.Trim();
        settings.ShippingFlatFee = vm.ShippingFlatFee < 0 ? 0 : vm.ShippingFlatFee;
        settings.AllowGuestCheckout = vm.AllowGuestCheckout;
        settings.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "تم حفظ إعدادات المتجر بنجاح.";
        return RedirectToAction(nameof(Index));
    }
}