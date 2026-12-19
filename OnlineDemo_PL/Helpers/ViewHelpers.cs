using System.Globalization;

namespace OnlineDemo_PL.Helpers
{
    public static class ViewHelpers
    {
        // EGP 2,450
        public static string Egp(decimal v) => "EGP " + v.ToString("N0", CultureInfo.InvariantCulture);

        public static string Initials(string name) =>
            string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => char.ToUpperInvariant(w[0])).Take(2));

        // لون خلفية الصورة المؤقتة حسب التصنيف
        public static int Tone(string category) => (int)((uint)category.Aggregate(0, (h, c) => unchecked(h * 31 + c)) % 4);
    }
}
