namespace NiceCoffee.Services.Interfaces;

/// <summary>
/// Manages customer loyalty points earning and redemption.
/// </summary>
public interface ILoyaltyService
{
    int CalculateEarnedPoints(int amountPaidJd);
    int CalculateDiscountJd(int pointsToRedeem, int maxOrderAmountJd);
    Task<int> AwardPointsAsync(string userId, int points);
    Task<bool> RedeemPointsAsync(string userId, int pointsToRedeem);
}
