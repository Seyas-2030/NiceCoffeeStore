using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Controllers;

/// <summary>
/// Manages customer orders. All actions require authentication
/// and enforce ownership checks.
/// </summary>
[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IMenuService _menuService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderService orderService,
        IMenuService menuService,
        UserManager<ApplicationUser> userManager,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _menuService = menuService;
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>Lists the current user's orders with pagination.</summary>
    public async Task<IActionResult> Index(int page = 1)
    {
        var userId = _userManager.GetUserId(User)!;
        var orders = await _orderService.GetOrdersAsync(userId, page, pageSize: 10);
        return View(orders);
    }

    // ── Create ───────────────────────────────────────────────

    [HttpGet]
    public IActionResult Create()
    {
        return View(new OrderViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = _userManager.GetUserId(User)!;
        var order = new Order
        {
            Name = model.Name,
            Price = model.Price,
            MenuItemId = model.MenuItemId,
            UserId = userId
        };

        await _orderService.CreateAsync(order);
        TempData["SuccessMessage"] = "تمت إضافة الطلب بنجاح! ☕";
        return RedirectToAction(nameof(Index));
    }

    // ── Edit ─────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        if (!await _orderService.IsOwnerAsync(id, userId))
            return Forbid();

        var order = await _orderService.GetByIdAsync(id);
        if (order is null) return NotFound();

        return View(new OrderViewModel
        {
            Id = order.Id,
            Name = order.Name,
            Price = order.Price,
            MenuItemId = order.MenuItemId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(OrderViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = _userManager.GetUserId(User)!;
        if (!await _orderService.IsOwnerAsync(model.Id, userId))
            return Forbid();

        var order = await _orderService.GetByIdAsync(model.Id);
        if (order is null) return NotFound();

        order.Name = model.Name;
        order.Price = model.Price;
        order.MenuItemId = model.MenuItemId;

        await _orderService.UpdateAsync(order);
        TempData["SuccessMessage"] = "تم تحديث الطلب بنجاح!";
        return RedirectToAction(nameof(Index));
    }

    // ── Delete ───────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        if (!await _orderService.IsOwnerAsync(id, userId))
            return Forbid();

        var order = await _orderService.GetByIdAsync(id);
        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        if (!await _orderService.IsOwnerAsync(id, userId))
            return Forbid();

        await _orderService.DeleteAsync(id);
        TempData["SuccessMessage"] = "تم حذف الطلب بنجاح!";
        return RedirectToAction(nameof(Index));
    }
}
