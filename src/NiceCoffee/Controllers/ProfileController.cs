using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;

namespace NiceCoffee.Controllers;

/// <summary>
/// Manages the authenticated user's profile, avatar upload, and preferences.
/// </summary>
[Authorize]
public class ProfileController : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2 MB

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment,
        ILogger<ProfileController> logger)
    {
        _userManager = userManager;
        _environment = environment;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction("Login", "Account");

        var model = new ProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            PreferredPaymentMethod = user.PreferredPaymentMethod,
            ProfileImageUrl = user.ProfileImageUrl
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return RedirectToAction("Login", "Account");

        model.Email = user.Email ?? string.Empty;
        model.ProfileImageUrl = user.ProfileImageUrl;

        if (!ModelState.IsValid)
            return View(model);

        if (model.ProfileImage is not null && model.ProfileImage.Length > 0)
        {
            var ext = Path.GetExtension(model.ProfileImage.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                ModelState.AddModelError(nameof(model.ProfileImage), "يُسمح فقط بصور JPG أو PNG أو WEBP.");
                return View(model);
            }

            if (model.ProfileImage.Length > MaxFileSizeBytes)
            {
                ModelState.AddModelError(nameof(model.ProfileImage), "حجم الصورة يجب ألا يتجاوز 2 ميجابايت.");
                return View(model);
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{user.Id}_{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.ProfileImage.CopyToAsync(stream);
            }

            // Delete old uploaded avatar if present
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) &&
                user.ProfileImageUrl.StartsWith("/uploads/profiles/", StringComparison.OrdinalIgnoreCase))
            {
                var oldPath = Path.Combine(_environment.WebRootPath, user.ProfileImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }

            user.ProfileImageUrl = $"/uploads/profiles/{fileName}";
            model.ProfileImageUrl = user.ProfileImageUrl;
        }

        user.FullName = model.FullName;
        user.PhoneNumber = model.PhoneNumber;
        user.Address = model.Address;
        user.PreferredPaymentMethod = model.PreferredPaymentMethod;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(model);
        }

        _logger.LogInformation("User {UserId} updated their profile", user.Id);
        TempData["SuccessMessage"] = "تم تحديث معلومات حسابك بنجاح!";
        return RedirectToAction(nameof(Index));
    }
}
