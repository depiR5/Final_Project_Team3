using System.Text;
using System.Text.RegularExpressions;

namespace Demo_BLL.Services.Customers;

internal static class PhoneNumber
{
    private static readonly Regex Pattern = new("^\\+?[0-9]{8,15}$", RegexOptions.Compiled);

    /// <summary>Keeps digits (Arabic-Indic digits are converted) and a leading '+'. Returns null if not 8-15 digits.</summary>
    public static string? Normalize(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        var sb = new StringBuilder();
        foreach (var ch in raw)
        {
            if (char.IsDigit(ch))
                sb.Append((char)('0' + (int)char.GetNumericValue(ch)));
            else if (ch == '+' && sb.Length == 0)
                sb.Append(ch);
        }

        var phone = sb.ToString();
        return Pattern.IsMatch(phone) ? phone : null;
    }
}
