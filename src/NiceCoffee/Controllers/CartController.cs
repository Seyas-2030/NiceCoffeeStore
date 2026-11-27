using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NiceCoffee.Hubs;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using NiceCoffee.Services;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Controllers;

/// <summary>
/// Manages the shopping cart, drink customizations, loyalty redemption, and checkout.
/// </summary>
[Authorize]
public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly IMenuService _menuService;
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly ILoyaltyService _loyaltyService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHubContext<OrderNotificationHub> _hubContext;
    private readonly ILogger<CartController> _logger;

    public CartController(
        ICartService cartService,
        IMenuService menuService,
        IOrderService orderService,
        IPaymentService paymentService,
        ILoyaltyService loyaltyService,
        UserManager<ApplicationUser> userManager,
        IHubContext<OrderNotificationHub> hubContext,
        ILogger<CartController> logger)
    {
        _cartService = cartService;
        _menuService = menuService;
        _orderService = orderService;
        _paymentService = paymentService;
        _loyaltyService = loyaltyService;
        _userManager = userManager;
        _hubContext = hubContext;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_cartService.GetCart());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(
        int menuItemId,
        int quantity = 1,
        DrinkSize size = DrinkSize.Medium,
        SugarLevel sugar = SugarLevel.Medium,
        MilkOption milk = MilkOption.Regular)
    {
        var menuItem = await _menuService.GetByIdAsync(menuItemId);
        if (menuItem is null || !menuItem.IsAvailable)
        {
            TempData["ErrorMessage"] = "العنصر غير متوفر حالياً.";
            return RedirectToAction("Index", "Menu");
        }

        _cartService.AddItem(menuItem.Id, menuItem.Name, menuItem.Price, menuItem.ImageUrl, quantity, size, sugar, milk);
        TempData["SuccessMessage"] = $"تمت إضافة {menuItem.Name} إلى السلة.";
        return RedirectToAction("Index", "Menu");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(string cartKey, int quantity)
    {
        _cartService.UpdateQuantity(cartKey, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(string cartKey)
    {
        _cartService.RemoveItem(cartKey);
        TempData["SuccessMessage"] = "تمت إزالة العنصر من السلة.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        _cartService.ClearCart();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = _cartService.GetCart();
        if (!cart.Items.Any())
        {
            TempData["ErrorMessage"] = "سلة التسوق فارغة.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.GetUserAsync(User);
        return View(new CheckoutViewModel
        {
            Cart = cart,
            PaymentMethod = user?.PreferredPaymentMethod ?? PaymentMethod.CashOnDelivery,
            AvailableLoyaltyPoints = user?.LoyaltyPoints ?? 0
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = _cartService.GetCart();
        var user = await _userManager.GetUserAsync(User);
        model.Cart = cart;
        model.AvailableLoyaltyPoints = user?.LoyaltyPoints ?? 0;

        if (!cart.Items.Any())
        {
            ModelState.AddModelError("", "سلة التسوق فارغة.");
            return View(model);
        }

        if (!ModelState.IsValid)
            return View(model);

        var discountJd = 0;
        var pointsToRedeem = 0;

        if (user is not null && model.PointsToRedeem > 0)
        {
            if (model.PointsToRedeem > user.LoyaltyPoints)
            {
                ModelState.AddModelError(nameof(model.PointsToRedeem), "رصيد نقاطك غير كافٍ.");
                return View(model);
            }

            discountJd = _loyaltyService.CalculateDiscountJd(model.PointsToRedeem, cart.TotalAmount);
            pointsToRedeem = discountJd * LoyaltyService.PointsPerDiscountJd;
        }

        var finalAmount = Math.Max(0, cart.TotalAmount - discountJd);
        var paymentResult = finalAmount == 0
            ? new PaymentResult(true, $"LOY-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}", "تم الدفع بالكامل عبر نقاط الولاء!")
            : await _paymentService.ProcessPaymentAsync(model, finalAmount);

        if (!paymentResult.Success)
        {
            ModelState.AddModelError("", paymentResult.Message);
            return View(model);
        }

        var userId = user!.Id;
        if (pointsToRedeem > 0)
        {
            await _loyaltyService.RedeemPointsAsync(userId, pointsToRedeem);
        }

        var status = model.PaymentMethod == PaymentMethod.CreditCard || finalAmount == 0
            ? OrderStatus.Paid
            : OrderStatus.Pending;

        var discountAppliedOnce = false;
        foreach (var item in cart.Items)
        {
            await _orderService.CreateAsync(new Order
            {
                Name = item.Name,
                Price = item.UnitPrice,
                Quantity = item.Quantity,
                CustomizationDetails = item.CustomizationSummary,
                DiscountApplied = !discountAppliedOnce ? discountJd : 0,
                MenuItemId = item.MenuItemId,
                UserId = userId,
                Status = status,
                PaymentMethod = model.PaymentMethod,
                TransactionId = paymentResult.TransactionId
            });
            discountAppliedOnce = true;
        }

        var earnedPoints = _loyaltyService.CalculateEarnedPoints(finalAmount);
        if (earnedPoints > 0)
        {
            await _loyaltyService.AwardPointsAsync(userId, earnedPoints);
        }

        _cartService.ClearCart();
        _logger.LogInformation("Checkout completed for user {UserId}, Tx: {Tx}, Earned: {Points} pts",
            userId, paymentResult.TransactionId, earnedPoints);

        // Notify admins in real time
        await _hubContext.Clients.Group("Admins").SendAsync(
            "ReceiveOrderNotification",
            $"طلب جديد من {user.FullName} بقيمة {finalAmount} JD!");

        TempData["TransactionId"] = paymentResult.TransactionId;
        TempData["PaymentMessage"] = paymentResult.Message;
        TempData["TotalAmount"] = finalAmount;
        TempData["EarnedPoints"] = earnedPoints;
        return RedirectToAction(nameof(Confirmation));
    }

    [HttpGet]
    public IActionResult Confirmation()
    {
        if (TempData["TransactionId"] is null)
            return RedirectToAction("Index", "Orders");

        return View();
    }
}
