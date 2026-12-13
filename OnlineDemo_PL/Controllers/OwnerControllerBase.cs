using Demo_BLL;
using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OnlineDemo_PL.Security;

namespace OnlineDemo_PL.Controllers
{
    /// <summary>
    /// Base for the dashboard pages. Requires a signed-in owner whose onboarding is complete;
    /// anyone else is sent back to the first incomplete step.
    /// </summary>
    [Authorize(Roles = AuthRoles.Owner)]
    public abstract class OwnerControllerBase : Controller
    {
        protected OwnerControllerBase(IStoreService stores)
        {
            Stores = stores;
        }

        protected IStoreService Stores { get; }

        protected Guid UserId => User.GetUserId() ?? Guid.Empty;

        protected OwnerStoreDto CurrentStore { get; private set; } = null!;

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var userId = User.GetUserId();
            if (userId is null)
            {
                context.Result = RedirectToAction("SignIn", "Account");
                return;
            }

            var store = await Stores.GetOwnerStoreAsync(userId.Value, context.HttpContext.RequestAborted);
            if (store is null || store.ReviewStatus == StoreReviewStatus.Draft)
            {
                // Onboarding isn't finished: "Owner/Index" resolves the first incomplete step.
                context.Result = RedirectToAction("Index", "Owner");
                return;
            }

            CurrentStore = store;
            ViewData["Store"] = store;
            await next();
        }
    }
}
