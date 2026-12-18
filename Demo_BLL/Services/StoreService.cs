using System.Text.Json;
using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services
{
    /// <summary>Store onboarding and the owner dashboard's business rules.</summary>
    internal class StoreService : IStoreService
    {
        private const string LinkTakenMessage = "This link is already taken. Try another one.";
        private const string LinkRuleMessage = "Use at least 3 letters, numbers or hyphens";

        private readonly IStoreRepository _stores;

        public StoreService(IStoreRepository stores)
        {
            _stores = stores;
        }

        // ---------------------------------------------------------------- onboarding

        public async Task<OnboardingState> GetOnboardingStateAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return new OnboardingState { Stage = OnboardingStage.NeedsStoreName };

            var setting = await _stores.GetSettingAsync(tenant.Id, cancellationToken);
            return new OnboardingState
            {
                Stage = tenant.ReviewStatus == StoreReviewStatus.Draft
                    ? OnboardingStage.NeedsProfile
                    : OnboardingStage.Submitted,
                StoreName = tenant.Name,
                Slug = tenant.Slug,
                Category = setting?.Category,
                City = setting?.City,
                About = setting?.Description,
                LogoUrl = setting?.LogoObjectKey
            };
        }

        public async Task<SlugCheckResult> CheckSlugAsync(Guid userId, string? slug, CancellationToken cancellationToken = default)
        {
            var normalized = InputRules.NormalizeSlug(slug);
            if (!InputRules.Slug.IsMatch(normalized))
                return new SlugCheckResult(false, LinkRuleMessage);

            var own = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            return await _stores.SlugTakenAsync(normalized, own?.Id, cancellationToken)
                ? new SlugCheckResult(false, "Already taken")
                : new SlugCheckResult(true, "Available");
        }

        public async Task<OperationResult> SaveStoreNameAsync(Guid userId, SaveStoreNameRequest request, CancellationToken cancellationToken = default)
        {
            var errors = new Dictionary<string, string>();
            var name = (request.Name ?? string.Empty).Trim();
            var slug = InputRules.NormalizeSlug(request.Slug);

            if (name.Length == 0)
                errors["Name"] = "Enter your store name";
            else if (name.Length > InputRules.MaxStoreNameLength)
                errors["Name"] = $"Use at most {InputRules.MaxStoreNameLength} characters";

            if (!InputRules.Slug.IsMatch(slug))
                errors["Slug"] = LinkRuleMessage;

            if (errors.Count > 0)
                return OperationResult.Fail(errors);

            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is not null && tenant.ReviewStatus != StoreReviewStatus.Draft)
                return OperationResult.Fail(OperationResult.GeneralKey,
                    "Your store was already sent for review. Change its details from Store settings.");

            if (await _stores.SlugTakenAsync(slug, tenant?.Id, cancellationToken))
                return OperationResult.Fail("Slug", LinkTakenMessage);

            try
            {
                if (tenant is null)
                    await CreateStoreAsync(userId, name, slug, cancellationToken);
                else
                {
                    tenant.Name = name;
                    tenant.Slug = slug;
                    tenant.UpdatedAtUtc = DateTime.UtcNow;
                    await _stores.SaveChangesAsync(cancellationToken);
                }
            }
            catch (DbUpdateException)
            {
                // Two owners racing for the same link: the unique index on Tenants.Slug is the final guard.
                if (await _stores.SlugTakenAsync(slug, tenant?.Id, cancellationToken))
                    return OperationResult.Fail("Slug", LinkTakenMessage);
                throw;
            }

            return OperationResult.Ok();
        }

        public async Task<OperationResult> SubmitProfileAsync(Guid userId, SubmitStoreProfileRequest request, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Name your store first.");
            if (tenant.ReviewStatus != StoreReviewStatus.Draft)
                return OperationResult.Fail(OperationResult.GeneralKey, "Your store was already sent for review.");

            var errors = new Dictionary<string, string>();
            var name = (request.Name ?? string.Empty).Trim();
            var about = (request.About ?? string.Empty).Trim();

            if (name.Length == 0)
                errors["Name"] = "Enter your store name";
            else if (name.Length > InputRules.MaxStoreNameLength)
                errors["Name"] = $"Use at most {InputRules.MaxStoreNameLength} characters";

            if (!StoreOptions.Categories.Contains(request.Category ?? string.Empty))
                errors["Category"] = "Choose a category";

            if (!StoreOptions.Cities.Contains(request.City ?? string.Empty))
                errors["City"] = "Choose a city";

            if (about.Length > InputRules.MaxAboutLength)
                errors["About"] = $"Use at most {InputRules.MaxAboutLength} characters";

            if (errors.Count > 0)
                return OperationResult.Fail(errors);

            var setting = await GetOrCreateSettingAsync(tenant.Id, cancellationToken);
            setting.Category = request.Category;
            setting.City = request.City;
            setting.Description = about.Length == 0 ? null : about;
            if (!string.IsNullOrWhiteSpace(request.LogoObjectKey))
                setting.LogoObjectKey = request.LogoObjectKey;
            setting.UpdatedAtUtc = DateTime.UtcNow;

            tenant.Name = name;
            tenant.ReviewStatus = StoreReviewStatus.PendingReview;
            tenant.SubmittedAtUtc = DateTime.UtcNow;
            tenant.UpdatedAtUtc = DateTime.UtcNow;

            await _stores.SaveChangesAsync(cancellationToken);
            return OperationResult.Ok();
        }

        // ---------------------------------------------------------------- dashboard

        public async Task<OwnerStoreDto?> GetOwnerStoreAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            return tenant is null ? null : await ToDtoAsync(tenant, cancellationToken);
        }

        public async Task<OperationResult> UpdateSettingsAsync(Guid userId, UpdateStoreSettingsRequest request, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Store not found.");

            var errors = new Dictionary<string, string>();
            var name = (request.Name ?? string.Empty).Trim();
            var slug = InputRules.NormalizeSlug(request.Slug);
            var phone = InputRules.NormalizePhone(request.ContactPhone);
            var email = InputRules.NormalizeEmail(request.ContactEmail);

            if (name.Length == 0)
                errors["Name"] = "Enter your store name";
            else if (name.Length > InputRules.MaxStoreNameLength)
                errors["Name"] = $"Use at most {InputRules.MaxStoreNameLength} characters";

            if (phone.Length > 0 && !InputRules.Phone.IsMatch(phone))
                errors["ContactPhone"] = "Enter an Egyptian mobile number, for example 01012345678";

            if (email.Length > 0 && (!InputRules.IsValidEmail(email) || email.Length > InputRules.MaxEmailLength))
                errors["ContactEmail"] = "Enter a valid email address";

            if (!StoreOptions.Cities.Contains(request.City ?? string.Empty))
                errors["City"] = "Choose a city";

            if (!StoreOptions.Accents.Contains(request.Accent ?? string.Empty))
                errors["Accent"] = "Choose an accent colour";

            if (!InputRules.Slug.IsMatch(slug))
                errors["Slug"] = LinkRuleMessage;

            if (errors.Count > 0)
                return OperationResult.Fail(errors);

            if (await _stores.SlugTakenAsync(slug, tenant.Id, cancellationToken))
                return OperationResult.Fail("Slug", LinkTakenMessage);

            var setting = await GetOrCreateSettingAsync(tenant.Id, cancellationToken);
            setting.ContactPhone = phone.Length == 0 ? null : phone;
            setting.ContactEmail = email.Length == 0 ? null : email;
            setting.City = request.City;
            setting.ThemeJson = JsonSerializer.Serialize(new Dictionary<string, string> { ["accent"] = request.Accent! });
            setting.UpdatedAtUtc = DateTime.UtcNow;

            tenant.Name = name;
            tenant.Slug = slug;
            tenant.UpdatedAtUtc = DateTime.UtcNow;

            try
            {
                await _stores.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                if (await _stores.SlugTakenAsync(slug, tenant.Id, cancellationToken))
                    return OperationResult.Fail("Slug", LinkTakenMessage);
                throw;
            }

            return OperationResult.Ok();
        }



        private static readonly HashSet<string> AllowedOrderStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "Pending",
            "Confirmed",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled",
            "Refunded"
        };

        public async Task<OrderDetailsDto?> GetOrderDetailsAsync(Guid userId, Guid orderId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return null;

            var order = await _stores.GetOrderByIdAsync(tenant.Id, orderId, cancellationToken);
            if (order is null)
                return null;

            var items = await _stores.ListOrderItemsAsync(tenant.Id, order.Id, cancellationToken);
            var history = await _stores.ListOrderStatusHistoryAsync(tenant.Id, order.Id, cancellationToken);

            return new OrderDetailsDto(
                order.Id,
                order.OrderNumber,
                order.Status,
                order.PaymentMethod,
                order.PaymentStatus,
                order.Subtotal,
                order.DiscountTotal,
                order.ShippingTotal,
                order.GrandTotal,
                order.CustomerNameSnapshot,
                order.CustomerPhoneSnapshot,
                order.CustomerEmailSnapshot,
                order.ShipCity,
                order.ShipArea,
                order.ShipAddressLine,
                order.Notes,
                order.CreatedAtUtc,
                order.UpdatedAtUtc,
                items,
                history);
        }

        public async Task<OperationResult> UpdateOrderStatusAsync(Guid userId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Store not found.");

            var newStatus = (request.Status ?? string.Empty).Trim();
            if (!AllowedOrderStatuses.Contains(newStatus))
                return OperationResult.Fail("Status", "Choose a valid order status.");

            var order = await _stores.GetOrderByIdAsync(tenant.Id, request.OrderId, cancellationToken);
            if (order is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Order not found.");

            var oldStatus = order.Status;
            var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
            var now = DateTime.UtcNow;

            order.Status = newStatus;
            order.UpdatedAtUtc = now;

            var historyEntry = new OrderStatusHistory
            {
                TenantId = tenant.Id,
                OrderId = order.Id,
                FromStatus = oldStatus,
                ToStatus = newStatus,
                ChangedByUserId = userId,
                ChangedAtUtc = now,
                Note = note
            };

            await _stores.AddOrderStatusHistoryAsync(historyEntry, cancellationToken);
            await _stores.SaveChangesAsync(cancellationToken);

            return OperationResult.Ok();
        }






        public async Task<OperationResult> SetPublishedAsync(Guid userId, bool publish, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Store not found.");

            if (tenant.Status == "Suspended")
                return OperationResult.Fail(OperationResult.GeneralKey, "Localy has paused your store.");

            if (publish && tenant.ReviewStatus != StoreReviewStatus.Approved)
                return OperationResult.Fail(OperationResult.GeneralKey,
                    "Wait for Localy to approve your application before publishing.");

            tenant.IsPublished = publish;
            tenant.Status = publish ? "Active" : "Draft";
            tenant.UpdatedAtUtc = DateTime.UtcNow;
            await _stores.SaveChangesAsync(cancellationToken);
            return OperationResult.Ok();
        }

        // The tenant is always resolved from the signed-in user, never from a client-supplied id.

        public async Task<IReadOnlyList<ProductRowDto>> GetProductsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            return tenant is null ? Array.Empty<ProductRowDto>() : await _stores.ListProductsAsync(tenant.Id, cancellationToken);
        }

        public async Task<OrdersPageDto> GetOrdersAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            return tenant is null ? new OrdersPageDto() : await _stores.ListOrdersAsync(tenant.Id, cancellationToken);
        }

        public async Task<IReadOnlyList<CustomerRowDto>> GetCustomersAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            return tenant is null ? Array.Empty<CustomerRowDto>() : await _stores.ListCustomersAsync(tenant.Id, cancellationToken);
        }



        public async Task<ProductEditDto?> GetProductForEditAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return null;

            var product = await _stores.GetProductByIdAsync(tenant.Id, productId, cancellationToken);
            if (product is null)
                return null;

            return new ProductEditDto(
                product.Id,
                product.Name,
                product.SKU,
                product.Slug,
                product.CategoryId,
                product.Description,
                product.Price,
                product.Currency,
                product.StockQty,
                product.Status);
        }

        public async Task<OperationResult> SaveProductAsync(Guid userId, SaveProductRequest request, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Store not found.");

            var errors = new Dictionary<string, string>();
            var name = (request.Name ?? string.Empty).Trim();
            var sku = (request.Sku ?? string.Empty).Trim();
            var slug = InputRules.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? name : request.Slug);
            var currency = string.IsNullOrWhiteSpace(request.Currency) ? "EGP" : request.Currency.Trim().ToUpperInvariant();
            var status = string.IsNullOrWhiteSpace(request.Status) ? "Active" : request.Status.Trim();
            var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            if (name.Length == 0)
                errors["Name"] = "Enter a product name";
            else if (name.Length > 200)
                errors["Name"] = "Use at most 200 characters";

            if (sku.Length == 0)
                errors["Sku"] = "Enter a SKU";
            else if (sku.Length > 64)
                errors["Sku"] = "Use at most 64 characters";

            if (!InputRules.Slug.IsMatch(slug))
                errors["Slug"] = LinkRuleMessage;

            if (request.Price < 0)
                errors["Price"] = "Price cannot be negative";

            if (request.StockQty < 0)
                errors["StockQty"] = "Stock quantity cannot be negative";

            if (currency.Length is < 3 or > 5)
                errors["Currency"] = "Invalid currency code";

            if (status is not ("Active" or "Draft" or "OutOfStock" or "Archived"))
                errors["Status"] = "Choose a valid product status";

            if (errors.Count > 0)
                return OperationResult.Fail(errors);

            var exceptId = request.Id;
            if (await _stores.ProductSkuExistsAsync(tenant.Id, sku, exceptId, cancellationToken))
                return OperationResult.Fail("Sku", "This SKU already exists in your store.");

            if (await _stores.ProductSlugExistsAsync(tenant.Id, slug, exceptId, cancellationToken))
                return OperationResult.Fail("Slug", "This product link is already taken in your store.");

            var now = DateTime.UtcNow;

            if (request.Id is null || request.Id == Guid.Empty)
            {
                var product = new Product
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenant.Id,
                    CategoryId = request.CategoryId,
                    SKU = sku,
                    Name = name,
                    Slug = slug,
                    Description = description,
                    Price = request.Price,
                    Currency = currency,
                    StockQty = request.StockQty,
                    Status = status,
                    CreatedAtUtc = now
                };

                await _stores.AddProductAsync(product, cancellationToken);
            }
            else
            {
                var existing = await _stores.GetProductByIdAsync(tenant.Id, request.Id.Value, cancellationToken);
                if (existing is null)
                    return OperationResult.Fail(OperationResult.GeneralKey, "Product not found.");

                existing.CategoryId = request.CategoryId;
                existing.SKU = sku;
                existing.Name = name;
                existing.Slug = slug;
                existing.Description = description;
                existing.Price = request.Price;
                existing.Currency = currency;
                existing.StockQty = request.StockQty;
                existing.Status = status;
                existing.UpdatedAtUtc = now;
            }

            try
            {
                await _stores.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                return OperationResult.Fail(OperationResult.GeneralKey, "Could not save product due to a conflicting value.");
            }

            return OperationResult.Ok();
        }

        public async Task<OperationResult> DeleteProductAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Store not found.");

            var product = await _stores.GetProductByIdAsync(tenant.Id, productId, cancellationToken);
            if (product is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Product not found.");

            await _stores.RemoveProductAsync(product, cancellationToken);

            try
            {
                await _stores.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                return OperationResult.Fail(OperationResult.GeneralKey, "This product cannot be deleted because it is linked to existing records.");
            }

            return OperationResult.Ok();
        }


        public async Task<OwnerStoreDto?> GetStoreForViewerAsync(string slug, Guid? viewerUserId, CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetBySlugAsync(InputRules.NormalizeSlug(slug), cancellationToken);
            if (tenant is null)
                return null;

            var dto = await ToDtoAsync(tenant, cancellationToken);
            if (dto.IsLive)
                return dto;

            var isOwner = viewerUserId is not null
                          && await _stores.IsMemberAsync(tenant.Id, viewerUserId.Value, cancellationToken);
            return isOwner ? dto : null;
        }

        // ---------------------------------------------------------------- helpers

        private async Task CreateStoreAsync(Guid userId, string name, string slug, CancellationToken cancellationToken)
        {
            var roleId = await _stores.GetOrCreateBrandOwnerRoleIdAsync(cancellationToken);
            var now = DateTime.UtcNow;

            // Keys are generated here (not by NEWSEQUENTIALID) so the related rows can reference them in one save.
            var tenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = name,
                Slug = slug,
                Status = "Draft",
                IsPublished = false,
                ReviewStatus = StoreReviewStatus.Draft,
                CreatedAtUtc = now
            };
            var setting = NewSetting(tenant.Id);
            var membership = new TenantMembership
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                UserId = userId,
                RoleId = roleId,
                Status = "Active",
                CreatedAtUtc = now
            };

            await _stores.CreateStoreAsync(tenant, setting, membership, cancellationToken);
        }

        private static StoreSetting NewSetting(Guid tenantId) => new()
        {
            TenantId = tenantId,
            Currency = "EGP",
            DefaultLocale = "ar-EG",
            ShippingFlatFee = 0m,
            AllowGuestCheckout = true
        };

        private async Task<StoreSetting> GetOrCreateSettingAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            var setting = await _stores.GetSettingAsync(tenantId, cancellationToken);
            if (setting is not null)
                return setting;

            setting = NewSetting(tenantId);
            await _stores.AddSettingAsync(setting, cancellationToken);
            return setting;
        }

        private async Task<OwnerStoreDto> ToDtoAsync(Tenant tenant, CancellationToken cancellationToken)
        {
            var setting = await _stores.GetSettingAsync(tenant.Id, cancellationToken);
            return new OwnerStoreDto
            {
                TenantId = tenant.Id,
                Name = tenant.Name,
                Slug = tenant.Slug,
                Status = tenant.Status,
                IsPublished = tenant.IsPublished,
                ReviewStatus = tenant.ReviewStatus,
                ReviewNote = tenant.ReviewNote,
                SubmittedAtUtc = tenant.SubmittedAtUtc,
                Category = setting?.Category,
                City = setting?.City,
                About = setting?.Description,
                LogoUrl = setting?.LogoObjectKey,
                ContactPhone = setting?.ContactPhone,
                ContactEmail = setting?.ContactEmail,
                Accent = ReadAccent(setting?.ThemeJson)
            };
        }

        private static string ReadAccent(string? themeJson)
        {
            if (string.IsNullOrWhiteSpace(themeJson))
                return StoreOptions.DefaultAccent;

            try
            {
                using var doc = JsonDocument.Parse(themeJson);
                if (doc.RootElement.ValueKind == JsonValueKind.Object
                    && doc.RootElement.TryGetProperty("accent", out var accent)
                    && accent.ValueKind == JsonValueKind.String)
                {
                    var value = accent.GetString();
                    if (value is not null && StoreOptions.Accents.Contains(value))
                        return value;
                }
            }
            catch (JsonException)
            {
                // Unknown theme format: fall back to the default accent.
            }

            return StoreOptions.DefaultAccent;
        }


        public async Task<OperationResult> UpdateStoreSettingsAsync(
    Guid userId,
    UpdateStoreSettingsRequest request,
    CancellationToken cancellationToken = default)
        {
            var tenant = await _stores.GetOwnedTenantAsync(userId, cancellationToken);
            if (tenant is null)
                return OperationResult.Fail(OperationResult.GeneralKey, "Store not found.");

            var name = (request.Name ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(name))
                return OperationResult.Fail("Name", "Store name is required.");

            var slug = (request.Slug ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(slug))
                return OperationResult.Fail("Slug", "Store link slug is required.");

            if (await _stores.SlugTakenAsync(slug, tenant.Id, cancellationToken))
                return OperationResult.Fail("Slug", "This store link is already in use.");

            var now = DateTime.UtcNow;
            tenant.Name = name;
            tenant.Slug = slug;
            tenant.UpdatedAtUtc = now;

            var setting = await _stores.GetSettingAsync(tenant.Id, cancellationToken);
            var isNew = setting is null;
            if (setting is null)
            {
                setting = new StoreSetting
                {
                    TenantId = tenant.Id,
                    Currency = "EGP",
                    DefaultLocale = "en-US",
                    ShippingFlatFee = 0m,
                    AllowGuestCheckout = true
                };
            }

            setting.ContactPhone = string.IsNullOrWhiteSpace(request.ContactPhone) ? null : request.ContactPhone.Trim();
            setting.ContactEmail = string.IsNullOrWhiteSpace(request.ContactEmail) ? null : request.ContactEmail.Trim();
            setting.City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim();
            setting.UpdatedAtUtc = now;

            if (isNew)
                await _stores.AddSettingAsync(setting, cancellationToken);
            else
                await _stores.SaveChangesAsync(cancellationToken);

            return OperationResult.Ok();
        }




    }
}
