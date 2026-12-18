namespace OnlineDemo_PL.ViewModels
{
    // Properties are nullable on purpose: validation (and its messages) lives in the service layer,
    // so MVC must not add its own implicit "required" errors for non-nullable strings.
    public class OwnerSignUpViewModel
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ConfirmEmail { get; set; }
        public string? Password { get; set; }
        public bool AcceptedTerms { get; set; }
    }
}
