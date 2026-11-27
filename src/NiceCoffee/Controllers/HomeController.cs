using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using System.Diagnostics;

namespace NiceCoffee.Controllers;

/// <summary>
/// Handles public pages and the personalized customer welcome page.
/// </summary>
public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<HomeController> _logger;

    public HomeController(UserManager<ApplicationUser> userManager, ILogger<HomeController> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction(nameof(Welcome));

        return View();
    }

    /// <summary>
    /// Personalized Jordanian-dialect welcome page showing the customer's full name and store story.
    /// </summary>
    [Authorize]
    public async Task<IActionResult> Welcome()
    {
        var user = await _userManager.GetUserAsync(User);
        ViewData["CustomerName"] = user?.FullName ?? "ضيفنا العزيز";
        ViewData["CustomerAvatar"] = user?.ProfileImageUrl;
        ViewData["LoyaltyPoints"] = user?.LoyaltyPoints ?? 0;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        _logger.LogError("Error page displayed. RequestId: {RequestId}", requestId);
        return View(new ErrorViewModel { RequestId = requestId });
    }
}
