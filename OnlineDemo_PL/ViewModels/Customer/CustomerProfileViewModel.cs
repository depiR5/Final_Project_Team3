using System.ComponentModel.DataAnnotations;

namespace OnlineDemo_PL.ViewModels;

public class CustomerProfileViewModel
{
    [Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty; // read-only

    [Required(ErrorMessage = "الاسم مطلوب")]
    [StringLength(150, ErrorMessage = "الاسم طويل جدًا")]
    [Display(Name = "الاسم بالكامل")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم التليفون مطلوب")]
    [StringLength(30, ErrorMessage = "رقم التليفون طويل جدًا")]
    [Display(Name = "رقم التليفون")]
    public string Phone { get; set; } = string.Empty;
}
