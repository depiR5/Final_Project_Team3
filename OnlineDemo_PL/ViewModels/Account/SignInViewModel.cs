using System.ComponentModel.DataAnnotations;
namespace OnlineDemo_PL.ViewModels.Account;
public sealed class SignInViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
}
