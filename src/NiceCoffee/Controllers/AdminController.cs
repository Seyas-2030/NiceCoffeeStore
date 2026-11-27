using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NiceCoffee.Data;
using NiceCoffee.Hubs;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Controllers;

/// <summary>
/// Admin Dashboard for managing menu items (with image uploads) and updating customer order statuses.
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSizeBytes = 3 * 1024 * 1024;

    private readonly ApplicationDbContext _context;
    private readonly IMenuService _menuService;
    private readonly IOrderService _orderService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHubContext<OrderNotificationHub> _hubContext;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        ApplicationDbContext context,
        IMenuService menuService,
        IOrderService orderService,
        UserManager<ApplicationUser> userManager,
        IHubContext<OrderNotificationHub> hubContext,
        IWebHostEnvironment environment,
        ILogger<AdminController> logger)
    {
        _context = context;
        _menuService = menuService;
        _orderService = orderService;
        _userManager = userManager;
        _hubContext = hubContext;
        _environment = environment;
        _logger = logger;
    }

    /// <summary>Admin dashboard overview with KPIs and recent orders.</summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders.AsNoTracking().ToListAsync();
        var model = new AdminDashboardViewModel
        {
            TotalOrders = orders.Count,
            PendingOrders = orders.Count(o => o.Status is OrderStatus.Pending or OrderStatus.Paid or OrderStatus.Preparing),
            TotalRevenue = orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalPrice),
            TotalMenuItems = await _context.MenuItems.CountAsync(),
            TotalCustomers = await _userManager.Users.CountAsync(),
            RecentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Take(8)
                .AsNoTracking()
                .ToListAsync()
        };

        return View(model);
    }

    // ── Menu Management ──────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Menu()
    {
        var items = await _menuService.GetAllAsync();
        return View(items);
    }

    [HttpGet]
    public IActionResult CreateMenuItem()
    {
        return View(new AdminMenuItemViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMenuItem(AdminMenuItemViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var imageUrl = await SaveMenuImageAsync(model.ImageFile);
        if (!ModelState.IsValid)
            return View(model);

        await _menuService.CreateAsync(new MenuItem
        {
            Name = model.Name,
            Price = model.Price,
            Description = model.Description,
            Category = model.Category,
            IsAvailable = model.IsAvailable,
            ImageUrl = imageUrl
        });

        TempData["SuccessMessage"] = $"تمت إضافة {model.Name} إلى القائمة بنجاح!";
        return RedirectToAction(nameof(Menu));
    }

    [HttpGet]
    public async Task<IActionResult> EditMenuItem(int id)
    {
        var item = await _menuService.GetByIdAsync(id);
        if (item is null) return NotFound();

        return View(new AdminMenuItemViewModel
        {
            Id = item.Id,
            Name = item.Name,
            Price = item.Price,
            Description = item.Description,
            Category = item.Category,
            IsAvailable = item.IsAvailable,
            ExistingImageUrl = item.ImageUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMenuItem(AdminMenuItemViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var item = await _menuService.GetByIdAsync(model.Id);
        if (item is null) return NotFound();

        if (model.ImageFile is not null && model.ImageFile.Length > 0)
        {
            var newImage = await SaveMenuImageAsync(model.ImageFile);
            if (!ModelState.IsValid)
                return View(model);

            item.ImageUrl = newImage;
        }

        item.Name = model.Name;
        item.Price = model.Price;
        item.Description = model.Description;
        item.Category = model.Category;
        item.IsAvailable = model.IsAvailable;

        await _menuService.UpdateAsync(item);
        TempData["SuccessMessage"] = $"تم تحديث {item.Name} بنجاح!";
        return RedirectToAction(nameof(Menu));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMenuItem(int id)
    {
        await _menuService.DeleteAsync(id);
        TempData["SuccessMessage"] = "تم حذف العنصر من القائمة.";
        return RedirectToAction(nameof(Menu));
    }

    // ── Orders Management & Real-time SignalR Notifications ──

    [HttpGet]
    public async Task<IActionResult> Orders(OrderStatus? status = null, int page = 1)
    {
        var orders = await _orderService.GetAllOrdersAsync(status, page, pageSize: 15);
        ViewData["StatusFilter"] = status;
        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, OrderStatus newStatus)
    {
        var order = await _orderService.UpdateStatusAsync(orderId, newStatus);
        if (order is null) return NotFound();

        var statusArabic = newStatus switch
        {
            OrderStatus.Pending => "قيد الانتظار",
            OrderStatus.Paid => "مدفوع",
            OrderStatus.Preparing => "قيد التحضير ☕",
            OrderStatus.Ready => "جاهز للاستلام 🎉",
            OrderStatus.Completed => "مكتمل ✅",
            OrderStatus.Cancelled => "ملغي ❌",
            _ => newStatus.ToString()
        };

        await _hubContext.Clients.Group($"user-{order.UserId}").SendAsync(
            "ReceiveOrderNotification",
            $"تحديث لطلبك #{order.Id} ({order.Name}): أصبح الآن «{statusArabic}»");

        _logger.LogInformation("Admin updated order {OrderId} to {Status} and notified user {UserId}",
            order.Id, newStatus, order.UserId);

        TempData["SuccessMessage"] = $"تم تحديث حالة الطلب #{order.Id} إلى {statusArabic}.";
        return RedirectToAction(nameof(Orders));
    }

    private async Task<string?> SaveMenuImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return null;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
        {
            ModelState.AddModelError(nameof(AdminMenuItemViewModel.ImageFile), "يُسمح فقط بصور JPG أو PNG أو WEBP.");
            return null;
        }

        if (file.Length > MaxFileSizeBytes)
        {
            ModelState.AddModelError(nameof(AdminMenuItemViewModel.ImageFile), "حجم الصورة يجب ألا يتجاوز 3 ميجابايت.");
            return null;
        }

        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "menu");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/menu/{fileName}";
    }
}
