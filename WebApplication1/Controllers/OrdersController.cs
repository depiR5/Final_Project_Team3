using Localy.Mvc.Data;
using Localy.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Localy.Mvc.Controllers;

public class OrdersController : Controller
{
    private readonly LocalyDbContext _context;

    public OrdersController(LocalyDbContext context)
    {
        _context = context;
    }

    // GET: /Orders
    public async Task<IActionResult> Index(string? status)
    {
        var query = _context.Orders
            .Include(o => o.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query = query.Where(o => o.Status == status);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync();

        ViewBag.SelectedStatus = status ?? "All";
        return View(orders);
    }

    // GET: /Orders/Details/{id}
    public async Task<IActionResult> Details(Guid id)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .Include(o => o.History.OrderByDescending(h => h.ChangedAtUtc))
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // POST: /Orders/UpdateStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(Guid id, string newStatus, string? note)
    {
        var order = await _context.Orders
            .Include(o => o.History)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(newStatus) && order.Status != newStatus)
        {
            var oldStatus = order.Status;
            order.Status = newStatus;
            order.UpdatedAtUtc = DateTime.UtcNow;

            order.History.Add(new OrderStatusHistory
            {
                TenantId = order.TenantId,
                OrderId = order.Id,
                FromStatus = oldStatus,
                ToStatus = newStatus,
                ChangedAtUtc = DateTime.UtcNow,
                Note = string.IsNullOrWhiteSpace(note) ? "Updated from Owner Dashboard" : note.Trim()
            });

            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id = order.Id });
    }
}