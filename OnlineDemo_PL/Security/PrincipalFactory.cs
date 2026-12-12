using System.Security.Claims;
using Demo_BLL.DTOs.Auth;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace OnlineDemo_PL.Security;

public static class AppRoles
{
    public const string PlatformAdmin = "PlatformAdmin";
}

public static class PrincipalFactory
{
    public static ClaimsPrincipal Create(AuthenticatedUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email)
        };
        if (user.IsPlatformAdmin)
            claims.Add(new Claim(ClaimTypes.Role, AppRoles.PlatformAdmin));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
}
