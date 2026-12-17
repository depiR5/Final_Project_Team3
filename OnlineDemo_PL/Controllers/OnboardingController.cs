using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.RateLimiting;
using OnlineDemo_PL.Security;
using OnlineDemo_PL.ViewModels;

namespace OnlineDemo_PL.Controllers
{
    /// <summary>Owner onboarding: name the store, send the store profile for review, then see the review status.</summary>
    [Authorize(Roles = AuthRoles.Owner)]
    [Route("owner/onboarding")]
    public class OnboardingController : Controller
    {
        private readonly IStoreService _stores;
        private readonly IWebHostEnvironment _environment;

        public OnboardingController(IStoreService stores, IWebHostEnvironment environment)
        {
            _stores = stores;
            _environment = environment;
        }

        private Guid UserId => User.GetUserId() ?? Guid.Empty;

        // Step 1 ---------------------------------------------------------------

        [HttpGet("store")]
        public async Task<IActionResult> StoreName(CancellationToken cancellationToken)
        {
            var state = await _stores.GetOnboardingStateAsync(UserId, cancellationToken);
            if (state.Stage == OnboardingStage.Submitted)
                return RedirectToAction("Products", "Dashboard");

            return View(new StoreNameViewModel { Name = state.StoreName, Slug = state.Slug });
        }

        [HttpPost("store")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StoreName(StoreNameViewModel model, CancellationToken cancellationToken)
        {
            var state = await _stores.GetOnboardingStateAsync(UserId, cancellationToken);
            if (state.Stage == OnboardingStage.Submitted)
                return RedirectToAction("Products", "Dashboard");

            var result = await _stores.SaveStoreNameAsync(UserId, new SaveStoreNameRequest(model.Name, model.Slug), cancellationToken);
            if (!result.Succeeded)
            {
                ModelState.AddErrors(result);
                return View(model);
            }

            return RedirectToAction(nameof(Profile));
        }

        // Step 2 ---------------------------------------------------------------

        [HttpGet("profile")]
        public async Task<IActionResult> Profile(CancellationToken cancellationToken)
        {
            var state = await _stores.GetOnboardingStateAsync(UserId, cancellationToken);
            if (state.Stage == OnboardingStage.NeedsStoreName)
                return RedirectToAction(nameof(StoreName));
            if (state.Stage == OnboardingStage.Submitted)
                return RedirectToAction("Products", "Dashboard");

            return View(new StoreProfileViewModel
            {
                Name = state.StoreName,
                Category = state.Category,
                City = state.City,
                About = state.About,
                LogoUrl = state.LogoUrl
            });
        }

        [HttpPost("profile")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(StoreProfileViewModel model, CancellationToken cancellationToken)
        {
            var state = await _stores.GetOnboardingStateAsync(UserId, cancellationToken);
            if (state.Stage == OnboardingStage.NeedsStoreName)
                return RedirectToAction(nameof(StoreName));
            if (state.Stage == OnboardingStage.Submitted)
                return RedirectToAction("Products", "Dashboard");

            string? logoKey = null;
            if (model.Logo is { Length: > 0 } logo)
            {
                if (logo.Length > 3 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(model.Logo), "Choose an image smaller than 3 MB.");
                    return View(model);
                }

                var extension = await GetImageExtensionAsync(logo, cancellationToken);
                if (extension is null)
                {
                    ModelState.AddModelError(nameof(model.Logo), "Choose a PNG, JPG, GIF, or WebP image.");
                    return View(model);
                }

                var fileName = $"{Guid.NewGuid():N}{extension}";
                var folder = Path.Combine(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"), "uploads", "stores");
                Directory.CreateDirectory(folder);
                var path = Path.Combine(folder, fileName);
                await using (var stream = System.IO.File.Create(path))
                    await logo.CopyToAsync(stream, cancellationToken);
                logoKey = $"/uploads/stores/{fileName}";
            }

            var result = await _stores.SubmitProfileAsync(
                UserId,
                new SubmitStoreProfileRequest(model.Name, model.Category, model.City, model.About, logoKey),
                cancellationToken);
            if (!result.Succeeded)
            {
                if (logoKey is not null)
                    System.IO.File.Delete(Path.Combine(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"), logoKey.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));
                ModelState.AddErrors(result);
                model.LogoUrl = (await _stores.GetOnboardingStateAsync(UserId, cancellationToken)).LogoUrl;
                return View(model);
            }

            return RedirectToAction(nameof(Review));
        }

        private static async Task<string?> GetImageExtensionAsync(IFormFile file, CancellationToken cancellationToken)
        {
            var header = new byte[Math.Min((int)file.Length, 12)];
            await using var stream = file.OpenReadStream();
            var read = await stream.ReadAsync(header.AsMemory(), cancellationToken);
            if (read >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return ".png";
            if (read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF) return ".jpg";
            if (read >= 6 && System.Text.Encoding.ASCII.GetString(header, 0, 6) is "GIF87a" or "GIF89a") return ".gif";
            if (read >= 12 && System.Text.Encoding.ASCII.GetString(header, 0, 4) == "RIFF" && System.Text.Encoding.ASCII.GetString(header, 8, 4) == "WEBP") return ".webp";
            return null;
        }

        // Step 3: admin review status ------------------------------------------

        [HttpGet("review")]
        public async Task<IActionResult> Review(CancellationToken cancellationToken)
        {
            var state = await _stores.GetOnboardingStateAsync(UserId, cancellationToken);
            if (state.Stage == OnboardingStage.NeedsStoreName)
                return RedirectToAction(nameof(StoreName));
            if (state.Stage == OnboardingStage.NeedsProfile)
                return RedirectToAction(nameof(Profile));

            var store = await _stores.GetOwnerStoreAsync(UserId, cancellationToken);
            if (store is null)
                return RedirectToAction(nameof(StoreName));

            ViewData["Store"] = store;
            return View(store);
        }

        // Live "is this link available?" check used by the store link field ------

        [HttpGet("slug-check")]
        [EnableRateLimiting("slug-check")]
        public async Task<IActionResult> SlugCheck(string? slug, CancellationToken cancellationToken)
        {
            var result = await _stores.CheckSlugAsync(UserId, slug, cancellationToken);
            return Json(new { available = result.Available, message = result.Message });
        }
    }
}
