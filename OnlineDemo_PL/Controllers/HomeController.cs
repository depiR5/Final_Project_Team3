using Demo_BLL.Services;
using Microsoft.AspNetCore.Mvc;
using OnlineDemo_PL.ViewModels;
using System.Diagnostics;

namespace OnlineDemo_PL.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStorefrontService _storefront;
        public HomeController(IStorefrontService storefront) => _storefront = storefront;

        // Shop discovery: قايمة المتاجر المنشورة + بحث باسم المتجر أو منتجاته
        public async Task<IActionResult> Index(string? q)
        {
            return View(new HomeViewModel { Query = q, Stores = await _storefront.GetOpenStoresAsync(q) });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
