using NiceCoffee.Models.Entities;

namespace NiceCoffee.Models.ViewModels;

/// <summary>
/// Represents a single customized item stored in the shopping cart session.
/// </summary>
public class CartItemViewModel
{
    public string CartKey => $"{MenuItemId}_{(int)Size}_{(int)Sugar}_{(int)Milk}";
    public int MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public string? ImageUrl { get; set; }

    public DrinkSize Size { get; set; } = DrinkSize.Medium;
    public SugarLevel Sugar { get; set; } = SugarLevel.Medium;
    public MilkOption Milk { get; set; } = MilkOption.Regular;

    public string CustomizationSummary
    {
        get
        {
            var sizeText = Size switch
            {
                DrinkSize.Small => "صغير",
                DrinkSize.Medium => "وسط",
                DrinkSize.Large => "كبير",
                _ => "وسط"
            };
            var sugarText = Sugar switch
            {
                SugarLevel.NoSugar => "بدون سكر",
                SugarLevel.Low => "سكر خفيف",
                SugarLevel.Medium => "سكر وسط",
                SugarLevel.High => "سكر زيادة",
                _ => "سكر وسط"
            };
            var milkText = Milk switch
            {
                MilkOption.Regular => "حليب عادي",
                MilkOption.Oat => "حليب شوفان",
                MilkOption.Almond => "حليب لوز",
                MilkOption.None => "بدون حليب",
                _ => "حليب عادي"
            };
            return $"{sizeText} | {sugarText} | {milkText}";
        }
    }

    public int Subtotal => UnitPrice * Quantity;
}

/// <summary>
/// Represents the full shopping cart view model.
/// </summary>
public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();
    public int TotalItems => Items.Sum(i => i.Quantity);
    public int TotalAmount => Items.Sum(i => i.Subtotal);
}
