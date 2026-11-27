using Microsoft.EntityFrameworkCore;
using NiceCoffee.Data;
using NiceCoffee.Models.Entities;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Services;

/// <summary>
/// EF Core implementation of <see cref="IReviewService"/>.
/// </summary>
public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(ApplicationDbContext context, ILogger<ReviewService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Review>> GetByMenuItemAsync(int menuItemId)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.MenuItemId == menuItemId)
            .OrderByDescending(r => r.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<double> GetAverageRatingAsync(int menuItemId)
    {
        var ratings = await _context.Reviews
            .Where(r => r.MenuItemId == menuItemId)
            .Select(r => r.Rating)
            .ToListAsync();

        return ratings.Count == 0 ? 0 : Math.Round(ratings.Average(), 1);
    }

    public async Task<Review> AddReviewAsync(Review review)
    {
        review.CreatedAt = DateTime.UtcNow;
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Added review {ReviewId} for menu item {MenuItemId} by user {UserId}",
            review.Id, review.MenuItemId, review.UserId);
        return review;
    }
}
