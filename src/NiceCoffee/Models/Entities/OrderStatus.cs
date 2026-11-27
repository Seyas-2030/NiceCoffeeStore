namespace NiceCoffee.Models.Entities;

/// <summary>
/// Represents the lifecycle status of a customer order.
/// </summary>
public enum OrderStatus
{
    Pending = 0,
    Paid = 1,
    Preparing = 2,
    Ready = 3,
    Completed = 4,
    Cancelled = 5
}

/// <summary>
/// Supported payment methods at checkout.
/// </summary>
public enum PaymentMethod
{
    CashOnDelivery = 0,
    CreditCard = 1
}

/// <summary>
/// Categories for menu items.
/// </summary>
public enum MenuCategory
{
    Hot = 0,
    Cold = 1,
    Specialty = 2,
    Desserts = 3
}

/// <summary>
/// Drink size options with optional pricing tiers.
/// </summary>
public enum DrinkSize
{
    Small = 0,
    Medium = 1,
    Large = 2
}

/// <summary>
/// Sugar level customization.
/// </summary>
public enum SugarLevel
{
    NoSugar = 0,
    Low = 1,
    Medium = 2,
    High = 3
}

/// <summary>
/// Milk customization options.
/// </summary>
public enum MilkOption
{
    Regular = 0,
    Oat = 1,
    Almond = 2,
    None = 3
}
