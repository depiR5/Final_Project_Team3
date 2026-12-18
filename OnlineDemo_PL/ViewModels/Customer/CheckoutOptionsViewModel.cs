namespace OnlineDemo_PL.ViewModels;

public class CheckoutOptionsViewModel
{
    public string Slug { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public bool AllowGuest { get; set; }

    /// <summary>Local URL of the Checkout page to continue to (validated by the controller).</summary>
    public string ReturnUrl { get; set; } = string.Empty;
}
