using System.Security.Claims;

namespace OnlineDemo_PL.Security
{
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>The signed-in user's id from the sign-in cookie, or null for anonymous visitors.</summary>
        public static Guid? GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }
}
