using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NiceCoffee.Models.Entities;
using NiceCoffee.Services;

namespace NiceCoffee.Tests;

public class LoyaltyServiceTests
{
    private static LoyaltyService CreateService(Mock<UserManager<ApplicationUser>>? userManagerMock = null)
    {
        userManagerMock ??= new Mock<UserManager<ApplicationUser>>(
            Mock.Of<IUserStore<ApplicationUser>>(), null!, null!, null!, null!, null!, null!, null!, null!);

        return new LoyaltyService(userManagerMock.Object, NullLogger<LoyaltyService>.Instance);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(5, 50)]
    [InlineData(12, 120)]
    public void CalculateEarnedPoints_ReturnsTenPointsPerJd(int amountJd, int expectedPoints)
    {
        var service = CreateService();
        Assert.Equal(expectedPoints, service.CalculateEarnedPoints(amountJd));
    }

    [Theory]
    [InlineData(50, 10, 0)]    // Below 100 threshold
    [InlineData(250, 10, 2)]   // 200 pts = 2 JD
    [InlineData(1000, 4, 4)]   // Capped at order total
    public void CalculateDiscountJd_CapsAtOrderAmount(int points, int orderTotal, int expectedDiscount)
    {
        var service = CreateService();
        Assert.Equal(expectedDiscount, service.CalculateDiscountJd(points, orderTotal));
    }

    [Fact]
    public async Task AwardAndRedeemPoints_UpdatesUserPointsCorrectly()
    {
        var user = new ApplicationUser { Id = "u1", FullName = "Test", LoyaltyPoints = 150 };
        var store = new Mock<IUserStore<ApplicationUser>>();
        var userManager = new Mock<UserManager<ApplicationUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        userManager.Setup(m => m.FindByIdAsync("u1")).ReturnsAsync(user);
        userManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

        var service = CreateService(userManager);

        var afterAward = await service.AwardPointsAsync("u1", 50);
        Assert.Equal(200, afterAward);

        var redeemed = await service.RedeemPointsAsync("u1", 100);
        Assert.True(redeemed);
        Assert.Equal(100, user.LoyaltyPoints);

        var overRedeem = await service.RedeemPointsAsync("u1", 500);
        Assert.False(overRedeem);
    }
}
