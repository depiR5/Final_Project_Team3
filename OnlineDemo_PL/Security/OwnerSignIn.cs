using System.Security.Claims;
using Demo_BLL.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace OnlineDemo_PL.Security
{
    public static class OwnerSignIn
    {
        /// <summary>Issues (or refreshes) the owner's sign-in cookie.</summary>
        public static Task SignInAsync(HttpContext httpContext, AuthenticatedOwner owner)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, owner.UserId.ToString()),
                new(ClaimTypes.Name, owner.FullName),
                new(ClaimTypes.Email, owner.Email),
                new(ClaimTypes.Role, AuthRoles.Owner)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            return httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = false });
        }
    }
}
