using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Controllers;

/// <summary>
/// Displays the coffee menu with search, category filtering, and customer reviews.
/// </summary>
[Authorize]
public class MenuController : Controller
{
    private readonly IMenuService _menuService;
    private readonly IReviewService _reviewService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<MenuController> _logger;

    public MenuController(
        IMenuService menuService,
        IReviewService reviewService,
        UserManager<ApplicationUser> userManager,
        ILogger<MenuController> logger)
    {
        _menuService = menuService;
        _reviewService = reviewService;
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>Shows available menu items with optional search query and category filter.</summary>
    public async Task<IActionResult> Index(string? search = null, MenuCategory? category = null)
    {
        var items = await _menuService.SearchAsync(search, category);
        ViewData["Search"] = search;
        ViewData["Category"] = category;
        return View(items);
    }

    /// <summary>Shows details, customization options, and reviews for a menu item.</summary>
    public async Task<IActionResult> Details(int id)
    {
        var item = await _menuService.GetByIdAsync(id);
        if (item is null)
        {
            _logger.LogWarning("Menu item {Id} not found", id);
            return NotFound();
        }

        var reviews = await _reviewService.GetByMenuItemAsync(id);
        var avg = await _reviewService.GetAverageRatingAsync(id);

        var model = new MenuDetailsViewModel
        {
            MenuItem = item,
            Reviews = reviews,
            AverageRating = avg,
            ReviewCount = reviews.Count
        };

        return View(model);
    }

    /// <summary>Submits a customer rating and comment for a menu item.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int id, int newRating, string newComment)
    {
        if (newRating < 1 || newRating > 5 || string.IsNullOrWhiteSpace(newComment))
        {
            TempData["ErrorMessage"] = "يرجى إدخال تقييم (1-5) وتعليق صالح.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var item = await _menuService.GetByIdAsync(id);
        if (item is null) return NotFound();

        var userId = _userManager.GetUserId(User)!;
        await _reviewService.AddReviewAsync(new Review
        {
            MenuItemId = id,
            UserId = userId,
            Rating = newRating,
            Comment = newComment.Trim()
        });

        TempData["SuccessMessage"] = "شكراً لك! تم إضافة تقييمك بنجاح.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
