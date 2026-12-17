namespace OnlineDemo_PL.ViewModels
{
    // Properties are nullable on purpose: validation (and its messages) lives in the service layer.
    public class StoreNameViewModel
    {
        public string? Name { get; set; }
        public string? Slug { get; set; }
    }

    public class StoreProfileViewModel
    {
        public string? Name { get; set; }
        public string? Category { get; set; }
        public string? City { get; set; }
        public string? About { get; set; }
        public IFormFile? Logo { get; set; }
        public string? LogoUrl { get; set; }
    }

    public class StoreSettingsViewModel
    {
        public string? Name { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public string? City { get; set; }
        public string? Accent { get; set; }
        public string? Slug { get; set; }
    }

    public class AccountProfileViewModel
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }

    public class ChangePasswordViewModel
    {
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
    }

    public class EmptyStateViewModel
    {
        /// <summary>One of: box, receipt, users.</summary>
        public string Icon { get; set; } = "box";
        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
    }

    public static class StoreTheme
    {
        // Accent colours from the design (ACCENTS in app.js).
        public static string Hex(string? accent) => accent switch
        {
            "Clay" => "#b8512f",
            "Blue" => "#3b5a94",
            _ => "#226b52"
        };

        public static string Initials(string name)
        {
            var letters = name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(2)
                .Select(w => char.ToUpperInvariant(w[0]))
                .ToArray();
            return letters.Length == 0 ? "?" : new string(letters);
        }
    }
}
