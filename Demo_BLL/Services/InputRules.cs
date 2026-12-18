using System.Text.RegularExpressions;

namespace Demo_BLL.Services
{
    /// <summary>Validation rules and normalization shared by the services.</summary>
    internal static class InputRules
    {
        public const int MinPasswordLength = 8;
        public const int MaxPasswordLength = 128;   // bounds the cost of hashing attacker-supplied input
        public const int MaxEmailLength = 256;      // matches Users.Email column
        public const int MaxFullNameLength = 150;   // matches Users.FullName column
        public const int MaxStoreNameLength = 150;  // matches Tenants.Name column
        public const int MaxAboutLength = 1000;     // matches StoreSettings.Description column

        public static readonly Regex Email =
            new(@"^[A-Z0-9.!#$%&'*+/=?^_`{|}~-]+@(?:[A-Z0-9](?:[A-Z0-9-]{0,61}[A-Z0-9])?\.)+[A-Z]{2,63}$", RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        public static bool IsValidEmail(string email)
        {
            var at = email.LastIndexOf('@');
            if (at <= 0 || at > 64 || at == email.Length - 1 || email[..at].Contains("..", StringComparison.Ordinal))
                return false;
            return Email.IsMatch(email);
        }

        // Egyptian mobile numbers, same rule as the design's client-side validation.
        public static readonly Regex Phone =
            new(@"^01[0125]\d{8}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        // Same character set as the SQL script's CK_Tenants_Slug, at least 3 characters, at most 63.
        public static readonly Regex Slug =
            new(@"^[a-z0-9-]{3,63}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        // Emails are stored trimmed and lower-case, so lookups and the unique index behave the same everywhere.
        public static string NormalizeEmail(string? email) =>
            (email ?? string.Empty).Trim().ToLowerInvariant();

        public static string NormalizePhone(string? phone) =>
            new string((phone ?? string.Empty).Where(char.IsDigit).ToArray());

        public static string NormalizeSlug(string? slug) =>
            (slug ?? string.Empty).Trim().ToLowerInvariant();
    }
}
