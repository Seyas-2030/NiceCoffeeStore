using Microsoft.AspNetCore.Identity;
using NiceCoffee.Models.Entities;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Services;

/// <summary>
/// Loyalty program: 10 points earned per 1 JD spent; 100 points = 1 JD discount.
/// </summary>
public class LoyaltyService : ILoyaltyService
{
    public const int PointsPerJd = 10;
    public const int PointsPerDiscountJd = 100;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<LoyaltyService> _logger;

    public LoyaltyService(UserManager<ApplicationUser> userManager, ILogger<LoyaltyService> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public int CalculateEarnedPoints(int amountPaidJd)
    {
        return amountPaidJd > 0 ? amountPaidJd * PointsPerJd : 0;
    }

    public int CalculateDiscountJd(int pointsToRedeem, int maxOrderAmountJd)
    {
        if (pointsToRedeem < PointsPerDiscountJd || maxOrderAmountJd <= 0)
            return 0;

        var rawDiscount = pointsToRedeem / PointsPerDiscountJd;
        return Math.Min(rawDiscount, maxOrderAmountJd);
    }

    public async Task<int> AwardPointsAsync(string userId, int points)
    {
        if (points <= 0) return 0;

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return 0;

        user.LoyaltyPoints += points;
        await _userManager.UpdateAsync(user);
        _logger.LogInformation("Awarded {Points} loyalty points to user {UserId}", points, userId);
        return user.LoyaltyPoints;
    }

    public async Task<bool> RedeemPointsAsync(string userId, int pointsToRedeem)
    {
        if (pointsToRedeem <= 0) return true;

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || user.LoyaltyPoints < pointsToRedeem)
            return false;

        user.LoyaltyPoints -= pointsToRedeem;
        await _userManager.UpdateAsync(user);
        _logger.LogInformation("Redeemed {Points} loyalty points for user {UserId}", pointsToRedeem, userId);
        return true;
    }
}
