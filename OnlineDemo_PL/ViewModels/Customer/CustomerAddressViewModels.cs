using System.ComponentModel.DataAnnotations;
using Demo_BLL.DTOs.Customers;

namespace OnlineDemo_PL.ViewModels;

public class CustomerAddressViewModel
{
    [StringLength(50, ErrorMessage = "الاسم طويل جدًا")]
    [Display(Name = "اسم العنوان (مثال: البيت، الشغل)")]
    public string? Label { get; set; }

    [Required(ErrorMessage = "المدينة مطلوبة")]
    [StringLength(100, ErrorMessage = "المدينة طويلة جدًا")]
    [Display(Name = "المدينة")]
    public string City { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "المنطقة طويلة جدًا")]
    [Display(Name = "المنطقة / الحي")]
    public string? Area { get; set; }

    [Required(ErrorMessage = "العنوان بالتفصيل مطلوب")]
    [StringLength(300, ErrorMessage = "العنوان طويل جدًا")]
    [Display(Name = "العنوان بالتفصيل (شارع، عمارة، دور، شقة)")]
    public string AddressLine { get; set; } = string.Empty;

    [Display(Name = "اجعله العنوان الافتراضي")]
    public bool IsDefault { get; set; }

    public SaveAddressRequest ToRequest() => new(Label, City, Area, AddressLine, IsDefault);
}

public class CustomerAddressListViewModel
{
    /// <summary>False when the account has no Customer row in this store yet (no phone on the account).</summary>
    public bool HasCustomer { get; set; }
    public IReadOnlyList<AddressDto> Items { get; set; } = [];
}
