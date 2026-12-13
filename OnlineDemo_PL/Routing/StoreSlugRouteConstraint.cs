using System.Globalization;

namespace OnlineDemo_PL.Routing;

// قيد على جزء {slug} في مسارات المتجر (/{slug}/...).
// بيمنع إن أسماء الـ controllers والملفات الثابتة (Home, css, lib, ...) تتفسّر كأنها slug متجر،
// فمسار زي /Home/Index يفضل بتاع HomeController بدل ما يتعارض مع مسار المتجر.
// القائمة الرسمية للأسماء المحجوزة للمتاجر الجديدة موجودة في جدول ReservedSlugs.
public class StoreSlugRouteConstraint : IRouteConstraint
{
    private static readonly HashSet<string> Reserved = new(StringComparer.OrdinalIgnoreCase)
    {
        "home", "store", "cart", "account", "customeraccount", "customerprofile", "checkout",
        "admin", "api", "error", "privacy", "css", "js", "lib", "images", "img", "fonts", "favicon.ico", "s"
    };

    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey,
                      RouteValueDictionary values, RouteDirection routeDirection)
    {
        if (!values.TryGetValue(routeKey, out var raw)) return false;
        var slug = Convert.ToString(raw, CultureInfo.InvariantCulture);
        if (string.IsNullOrWhiteSpace(slug) || slug.Contains('.')) return false;
        return !Reserved.Contains(slug);
    }
}
