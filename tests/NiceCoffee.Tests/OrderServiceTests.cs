using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NiceCoffee.Data;
using NiceCoffee.Models.Entities;
using NiceCoffee.Services;

namespace NiceCoffee.Tests;

public class OrderServiceTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetOrdersAsync_FiltersByUserAndPaginates()
    {
        await using var context = CreateContext();
        for (int i = 1; i <= 15; i++)
        {
            context.Orders.Add(new Order
            {
                Name = $"طلب {i}",
                Price = 5,
                UserId = "user-1",
                CreatedAt = DateTime.UtcNow.AddMinutes(i)
            });
        }
        context.Orders.Add(new Order { Name = "طلب آخر", Price = 4, UserId = "user-2" });
        await context.SaveChangesAsync();

        var service = new OrderService(context, NullLogger<OrderService>.Instance);

        var page1 = await service.GetOrdersAsync("user-1", pageIndex: 1, pageSize: 10);
        var page2 = await service.GetOrdersAsync("user-1", pageIndex: 2, pageSize: 10);

        Assert.Equal(15, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
        Assert.Equal(10, page1.Count);
        Assert.True(page1.HasNextPage);
        Assert.False(page1.HasPreviousPage);

        Assert.Equal(5, page2.Count);
        Assert.False(page2.HasNextPage);
        Assert.True(page2.HasPreviousPage);
    }

    [Fact]
    public async Task IsOwnerAsync_ReturnsTrueOnlyForOwner()
    {
        await using var context = CreateContext();
        var order = new Order { Name = "لاتيه", Price = 5, UserId = "owner-1" };
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(context, NullLogger<OrderService>.Instance);

        Assert.True(await service.IsOwnerAsync(order.Id, "owner-1"));
        Assert.False(await service.IsOwnerAsync(order.Id, "other-user"));
    }

    [Fact]
    public async Task CreateUpdateDeleteAsync_WorksEndToEnd()
    {
        await using var context = CreateContext();
        context.Users.Add(new ApplicationUser { Id = "user-1", FullName = "عميل اختبار", UserName = "u1@test.com" });
        await context.SaveChangesAsync();

        var service = new OrderService(context, NullLogger<OrderService>.Instance);

        var created = await service.CreateAsync(new Order
        {
            Name = "كابتشينو",
            Price = 5,
            Quantity = 2,
            UserId = "user-1"
        });

        Assert.True(created.Id > 0);
        Assert.Equal(10, created.TotalPrice);

        created.Price = 6;
        await service.UpdateAsync(created);
        var updated = await service.GetByIdAsync(created.Id);
        Assert.Equal(6, updated!.Price);

        await service.DeleteAsync(created.Id);
        Assert.Null(await service.GetByIdAsync(created.Id));
    }

    [Fact]
    public async Task UpdateStatusAsync_ChangesOrderStatus()
    {
        await using var context = CreateContext();
        var order = new Order { Name = "إسبريسو", Price = 3, UserId = "u1", Status = OrderStatus.Pending };
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(context, NullLogger<OrderService>.Instance);

        var updated = await service.UpdateStatusAsync(order.Id, OrderStatus.Ready);

        Assert.NotNull(updated);
        Assert.Equal(OrderStatus.Ready, updated!.Status);
    }
}
