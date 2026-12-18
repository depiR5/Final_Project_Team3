using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace OnlineDemo_PL.Controllers
{
    /// <summary>Products, Orders and Customers pages of the owner dashboard (real data, tenant-scoped).</summary>
    [Route("owner")]


    
    public class DashboardController : OwnerControllerBase
    {

        [HttpGet("orders/{id:guid}")]
        public async Task<IActionResult> OrderDetails(Guid id, CancellationToken cancellationToken)
        {
            ViewData["Active"] = "orders";
            var details = await Stores.GetOrderDetailsAsync(UserId, id, cancellationToken);
            if (details is null)
                return NotFound();

            return View(details);
        }

        [HttpPost("orders/update-status")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(UpdateOrderStatusRequest request, CancellationToken cancellationToken)
        {
            var result = await Stores.UpdateOrderStatusAsync(UserId, request, cancellationToken);
            if (!result.Succeeded)
                TempData["ToastError"] = result.Errors.Values.FirstOrDefault() ?? "Could not update order status.";
            else
                TempData["ToastSuccess"] = "Order status updated successfully.";




            return RedirectToAction(nameof(OrderDetails), new { id = request.OrderId });
        }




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


        [HttpPost("settings")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(UpdateStoreSettingsRequest request, CancellationToken cancellationToken)
        {
            var result = await Stores.UpdateStoreSettingsAsync(UserId, request, cancellationToken);
            if (!result.Succeeded)
                TempData["ToastError"] = result.Errors.Values.FirstOrDefault() ?? "Could not save store settings.";
            else
                TempData["ToastSuccess"] = "Store settings updated.";

            return RedirectToAction(nameof(Settings));
        }



    }
}
