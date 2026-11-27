using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http;
using NiceCoffee.Models.Entities;
using NiceCoffee.Services;

namespace NiceCoffee.Tests;

public class CartServiceTests
{
    private class InMemorySession : ISession
    {
        private readonly Dictionary<string, byte[]> _store = new();
        public string Id => "test-session";
        public bool IsAvailable => true;
        public IEnumerable<string> Keys => _store.Keys;

        public void Clear() => _store.Clear();
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Remove(string key) => _store.Remove(key);
        public void Set(string key, byte[] value) => _store[key] = value;
        public bool TryGetValue(string key, [NotNullWhen(true)] out byte[]? value) => _store.TryGetValue(key, out value);
    }

    private static CartService CreateCartService()
    {
        var httpContext = new DefaultHttpContext { Session = new InMemorySession() };
        var accessor = new HttpContextAccessor { HttpContext = httpContext };
        return new CartService(accessor);
    }

    [Fact]
    public void AddItem_WithCustomization_SeparatesDifferentVariantsAndAppliesLargeSizeSurcharge()
    {
        var cartService = CreateCartService();

        cartService.AddItem(1, "لاتيه", 5, null, 2, DrinkSize.Medium, SugarLevel.Low, MilkOption.Oat);
        cartService.AddItem(1, "لاتيه", 5, null, 1, DrinkSize.Large, SugarLevel.NoSugar, MilkOption.Almond);

        var cart = cartService.GetCart();

        Assert.Equal(2, cart.Items.Count);
        Assert.Equal(3, cart.TotalItems);
        Assert.Equal(16, cart.TotalAmount); // (5*2) + (6*1)
    }

    [Fact]
    public void UpdateQuantity_ZeroRemovesItem()
    {
        var cartService = CreateCartService();
        cartService.AddItem(1, "إسبريسو", 3, null, 2);
        var key = cartService.GetCart().Items[0].CartKey;

        cartService.UpdateQuantity(key, 0);

        Assert.Empty(cartService.GetCart().Items);
        Assert.Equal(0, cartService.GetItemCount());
    }

    [Fact]
    public void ClearCart_RemovesAllItems()
    {
        var cartService = CreateCartService();
        cartService.AddItem(1, "إسبريسو", 3, null, 1);
        cartService.AddItem(2, "لاتيه", 5, null, 2);

        cartService.ClearCart();

        Assert.Empty(cartService.GetCart().Items);
    }
}
