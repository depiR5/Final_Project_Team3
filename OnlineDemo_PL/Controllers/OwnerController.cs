using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Security;

namespace OnlineDemo_PL.Controllers
{
    /// <summary>
    /// Entry point after sign-in / sign-up: sends the owner to the first incomplete onboarding step,
    /// or to the dashboard once onboarding is complete.
    /// </summary>
    [Authorize(Roles = AuthRoles.Owner)]
    [Route("owner")]
    public class OwnerController : Controller
    {
        private readonly IStoreService _stores;

        public OwnerController(IStoreService stores)
        {
            _stores = stores;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var userId = User.GetUserId();
            if (userId is null)
                return RedirectToAction("SignIn", "Account");

            var state = await _stores.GetOnboardingStateAsync(userId.Value, cancellationToken);
            return state.Stage switch
            {
                OnboardingStage.NeedsStoreName => RedirectToAction("StoreName", "Onboarding"),
                OnboardingStage.NeedsProfile => RedirectToAction("Profile", "Onboarding"),
                _ => RedirectToAction("Products", "Dashboard")
            };
        }
    }
}
