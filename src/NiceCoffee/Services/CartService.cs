using System.Text.Json;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Services;

/// <summary>
/// Session-backed implementation of <see cref="ICartService"/> supporting drink customizations.
/// </summary>
public class CartService : ICartService
{
    private const string CartSessionKey = "NiceCoffee_ShoppingCart";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession Session => _httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("HTTP session is not available.");

    public CartViewModel GetCart()
    {
        var json = Session.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(json))
            return new CartViewModel();

        return JsonSerializer.Deserialize<CartViewModel>(json) ?? new CartViewModel();
    }

    public void AddItem(
        int menuItemId,
        string name,
        int baseUnitPrice,
        string? imageUrl,
        int quantity = 1,
        DrinkSize size = DrinkSize.Medium,
        SugarLevel sugar = SugarLevel.Medium,
        MilkOption milk = MilkOption.Regular)
    {
        if (quantity < 1) quantity = 1;

        var sizeExtra = size == DrinkSize.Large ? 1 : 0;
        var effectivePrice = baseUnitPrice + sizeExtra;
        var key = $"{menuItemId}_{(int)size}_{(int)sugar}_{(int)milk}";

        var cart = GetCart();
        var existing = cart.Items.FirstOrDefault(i => i.CartKey == key);

        if (existing is not null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            cart.Items.Add(new CartItemViewModel
            {
                MenuItemId = menuItemId,
                Name = name,
                UnitPrice = effectivePrice,
                Quantity = quantity,
                ImageUrl = imageUrl,
                Size = size,
                Sugar = sugar,
                Milk = milk
            });
        }

        SaveCart(cart);
    }

    public void UpdateQuantity(string cartKey, int quantity)
    {
        var cart = GetCart();
        var item = cart.Items.FirstOrDefault(i => i.CartKey == cartKey);

        if (item is null) return;

        if (quantity <= 0)
            cart.Items.Remove(item);
        else
            item.Quantity = quantity;

        SaveCart(cart);
    }

    public void RemoveItem(string cartKey)
    {
        var cart = GetCart();
        cart.Items.RemoveAll(i => i.CartKey == cartKey);
        SaveCart(cart);
    }

    public void ClearCart()
    {
        Session.Remove(CartSessionKey);
    }

    public int GetItemCount()
    {
        return GetCart().TotalItems;
    }

    private void SaveCart(CartViewModel cart)
    {
        var json = JsonSerializer.Serialize(cart);
        Session.SetString(CartSessionKey, json);
    }
}
