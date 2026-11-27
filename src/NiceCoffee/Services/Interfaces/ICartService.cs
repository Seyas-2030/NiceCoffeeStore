using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;

namespace NiceCoffee.Services.Interfaces;

/// <summary>
/// Manages the user's shopping cart in the current session, including drink customizations.
/// </summary>
public interface ICartService
{
    CartViewModel GetCart();
    void AddItem(
        int menuItemId,
        string name,
        int baseUnitPrice,
        string? imageUrl,
        int quantity = 1,
        DrinkSize size = DrinkSize.Medium,
        SugarLevel sugar = SugarLevel.Medium,
        MilkOption milk = MilkOption.Regular);
    void UpdateQuantity(string cartKey, int quantity);
    void RemoveItem(string cartKey);
    void ClearCart();
    int GetItemCount();
}
