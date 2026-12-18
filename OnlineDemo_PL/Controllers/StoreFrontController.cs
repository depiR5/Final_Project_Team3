using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.Security;

namespace OnlineDemo_PL.Controllers
{
    /// <summary>
    /// Public store page ("View my store"). Visible to everyone once the store is live;
    /// before that only its owner can open it (as a preview).
    /// </summary>
    [AllowAnonymous]
    [Route("s/{slug}")]
    public class StoreFrontController : Controller
    {
        private readonly IStoreService _stores;

        public StoreFrontController(IStoreService stores)
        {
            _stores = stores;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string slug, CancellationToken cancellationToken)
        {
            var store = await _stores.GetStoreForViewerAsync(slug, User.GetUserId(), cancellationToken);
            if (store is null)
                return NotFound();

            return View(store);
        }
    }
}
