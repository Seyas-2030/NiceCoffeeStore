using NiceCoffee.Models.Entities;

namespace NiceCoffee.Services.Interfaces;

/// <summary>
/// Service for managing customer reviews and ratings on menu items.
/// </summary>
public interface IReviewService
{
    Task<List<Review>> GetByMenuItemAsync(int menuItemId);
    Task<double> GetAverageRatingAsync(int menuItemId);
    Task<Review> AddReviewAsync(Review review);
}
