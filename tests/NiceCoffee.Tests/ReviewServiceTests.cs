using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NiceCoffee.Data;
using NiceCoffee.Models.Entities;
using NiceCoffee.Services;

namespace NiceCoffee.Tests;

public class ReviewServiceTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AddReviewAndGetAverageRating_CalculatesCorrectAverage()
    {
        await using var context = CreateContext();
        var user = new ApplicationUser { Id = "u1", FullName = "سالم", UserName = "salem@test.com" };
        var item = new MenuItem { Name = "لاتيه", Price = 5 };
        context.Users.Add(user);
        context.MenuItems.Add(item);
        await context.SaveChangesAsync();

        var service = new ReviewService(context, NullLogger<ReviewService>.Instance);

        await service.AddReviewAsync(new Review { MenuItemId = item.Id, UserId = user.Id, Rating = 5, Comment = "ممتاز" });
        await service.AddReviewAsync(new Review { MenuItemId = item.Id, UserId = user.Id, Rating = 4, Comment = "رائع" });

        var reviews = await service.GetByMenuItemAsync(item.Id);
        var avg = await service.GetAverageRatingAsync(item.Id);

        Assert.Equal(2, reviews.Count);
        Assert.Equal(4.5, avg);
    }
}
