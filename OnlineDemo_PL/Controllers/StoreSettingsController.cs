using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers
{
    [Route("owner/store-settings")]
    public class StoreSettingsController : OwnerControllerBase
    {
        public StoreSettingsController(IStoreService stores) : base(stores)
        {
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["Active"] = "store-settings";
            return View(new StoreSettingsViewModel
            {
                Name = CurrentStore.Name,
                ContactPhone = CurrentStore.ContactPhone,
                ContactEmail = CurrentStore.ContactEmail,
                City = CurrentStore.City,
                Accent = CurrentStore.Accent,
                Slug = CurrentStore.Slug
            });
        }

        [HttpPost("")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(StoreSettingsViewModel model, CancellationToken cancellationToken)
        {
            var result = await Stores.UpdateSettingsAsync(
                UserId,
                new UpdateStoreSettingsRequest(model.Name, model.ContactPhone, model.ContactEmail, model.City, model.Accent, model.Slug),
                cancellationToken);

            if (!result.Succeeded)
            {
                ViewData["Active"] = "store-settings";
                ModelState.AddErrors(result);
                return View(model);
            }

            TempData["Notice"] = "Changes saved";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("publish")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(bool publish, CancellationToken cancellationToken)
        {
            var result = await Stores.SetPublishedAsync(UserId, publish, cancellationToken);
            if (result.Succeeded)
                TempData["Notice"] = publish ? "Your store is live" : "Your store is unpublished";
            else
                TempData["Error"] = result.Errors.Values.FirstOrDefault() ?? "The store could not be updated.";

            return RedirectToAction(nameof(Index));
        }
    }
}
