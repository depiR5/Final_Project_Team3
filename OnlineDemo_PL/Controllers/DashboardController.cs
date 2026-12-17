using Demo_BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace OnlineDemo_PL.Controllers
{
    /// <summary>Products, Orders and Customers pages of the owner dashboard (real data, tenant-scoped).</summary>
    [Route("owner")]
    public class DashboardController : OwnerControllerBase
    {
        public DashboardController(IStoreService stores) : base(stores)
        {
        }

        [HttpGet("products")]
        public async Task<IActionResult> Products(CancellationToken cancellationToken)
        {
            ViewData["Active"] = "products";
            return View(await Stores.GetProductsAsync(UserId, cancellationToken));
        }

        [HttpGet("orders")]
        public async Task<IActionResult> Orders(CancellationToken cancellationToken)
        {
            ViewData["Active"] = "orders";
            return View(await Stores.GetOrdersAsync(UserId, cancellationToken));
        }

        [HttpGet("customers")]
        public async Task<IActionResult> Customers(CancellationToken cancellationToken)
        {
            ViewData["Active"] = "customers";
            return View(await Stores.GetCustomersAsync(UserId, cancellationToken));
        }
    }
}
