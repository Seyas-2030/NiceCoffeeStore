using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NiceCoffee.Data;
using NiceCoffee.Models.Entities;
using NiceCoffee.Services;

namespace NiceCoffee.Tests;

public class MenuServiceTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetAvailableAsync_ReturnsOnlyAvailableItemsOrderedByName()
    {
        await using var context = CreateContext();
        context.MenuItems.AddRange(
            new MenuItem { Name = "لاتيه", Price = 5, IsAvailable = true },
            new MenuItem { Name = "إسبريسو", Price = 3, IsAvailable = true },
            new MenuItem { Name = "موكا", Price = 6, IsAvailable = false }
        );
        await context.SaveChangesAsync();

        var service = new MenuService(context, NullLogger<MenuService>.Instance);

        var result = (await service.GetAvailableAsync()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("إسبريسو", result[0].Name);
        Assert.Equal("لاتيه", result[1].Name);
    }

    [Fact]
    public async Task CreateAndGetByIdAsync_PersistsMenuItem()
    {
        await using var context = CreateContext();
        var service = new MenuService(context, NullLogger<MenuService>.Instance);

        var created = await service.CreateAsync(new MenuItem
        {
            Name = "أمريكانو",
            Price = 4,
            Description = "إسبريسو مخفف"
        });

        var fetched = await service.GetByIdAsync(created.Id);

        Assert.NotNull(fetched);
        Assert.Equal("أمريكانو", fetched.Name);
        Assert.Equal(4, fetched.Price);
    }

    [Fact]
    public async Task DeleteAsync_RemovesExistingItem()
    {
        await using var context = CreateContext();
        var item = new MenuItem { Name = "تركية", Price = 3 };
        context.MenuItems.Add(item);
        await context.SaveChangesAsync();

        var service = new MenuService(context, NullLogger<MenuService>.Instance);

        await service.DeleteAsync(item.Id);

        Assert.Null(await service.GetByIdAsync(item.Id));
    }

    [Fact]
    public async Task SearchAsync_FiltersByCategoryAndSearchText()
    {
        await using var context = CreateContext();
        context.MenuItems.AddRange(
            new MenuItem { Name = "إسبريسو", Price = 3, Category = MenuCategory.Hot, IsAvailable = true },
            new MenuItem { Name = "موكا مثلجة", Price = 6, Category = MenuCategory.Cold, IsAvailable = true },
            new MenuItem { Name = "تشيز كيك", Price = 4, Category = MenuCategory.Desserts, IsAvailable = true }
        );
        await context.SaveChangesAsync();

        var service = new MenuService(context, NullLogger<MenuService>.Instance);

        var cold = (await service.SearchAsync(null, MenuCategory.Cold)).ToList();
        var search = (await service.SearchAsync("تشيز", null)).ToList();

        Assert.Single(cold);
        Assert.Equal("موكا مثلجة", cold[0].Name);
        Assert.Single(search);
        Assert.Equal("تشيز كيك", search[0].Name);
    }
}
