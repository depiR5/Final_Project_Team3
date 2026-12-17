namespace Demo_BLL.DTOs;

public enum OnboardingStage
{
    /// <summary>The owner has no store yet: step "Name your store".</summary>
    NeedsStoreName,
    /// <summary>Store name and link are saved: step "Store profile".</summary>
    NeedsProfile,
    /// <summary>The application was sent for review; onboarding is complete.</summary>
    Submitted
}

public class OnboardingState
{
    public OnboardingStage Stage { get; init; }
    public string? StoreName { get; init; }
    public string? Slug { get; init; }
    public string? Category { get; init; }
    public string? City { get; init; }
    public string? About { get; init; }
    public string? LogoUrl { get; init; }
}

public record SaveStoreNameRequest(string? Name, string? Slug);

public record SubmitStoreProfileRequest(string? Name, string? Category, string? City, string? About, string? LogoObjectKey = null);

public record UpdateStoreSettingsRequest(
    string? Name,
    string? ContactPhone,
    string? ContactEmail,
    string? City,
    string? Accent,
    string? Slug);

public record SlugCheckResult(bool Available, string Message);

public class OwnerStoreDto
{
    public Guid TenantId { get; init; }
    public string Name { get; init; } = null!;
    public string Slug { get; init; } = null!;
    public string Status { get; init; } = null!;
    public bool IsPublished { get; init; }
    public string ReviewStatus { get; init; } = null!;
    public string? ReviewNote { get; init; }
    public DateTime? SubmittedAtUtc { get; init; }
    public string? Category { get; init; }
    public string? City { get; init; }
    public string? About { get; init; }
    public string? LogoUrl { get; init; }
    public string? ContactPhone { get; init; }
    public string? ContactEmail { get; init; }
    public string Accent { get; init; } = StoreOptions.DefaultAccent;

    public bool IsLive => IsPublished && Status == "Active";
}

public record ProductRowDto(string Name, string Sku, string? CategoryName, decimal Price, string Currency, int StockQty, string Status);

public record OrderRowDto(int OrderNumber, string CustomerName, decimal GrandTotal, string PaymentStatus, string Status, DateTime CreatedAtUtc);

public class OrdersPageDto
{
    public IReadOnlyList<OrderRowDto> Orders { get; init; } = Array.Empty<OrderRowDto>();
    public IReadOnlyDictionary<string, int> StatusCounts { get; init; } = new Dictionary<string, int>();
}

public record CustomerRowDto(string FullName, string Phone, string? Email, int OrderCount, decimal TotalOrdered, DateTime? LastOrderUtc);

public record OwnerProfileDto(string FullName, string? Phone, string Email);

public record UpdateOwnerProfileRequest(string? FullName, string? Phone, string? Email);

public record ChangePasswordRequest(string? CurrentPassword, string? NewPassword);
