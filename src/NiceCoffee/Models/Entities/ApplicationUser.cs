using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace NiceCoffee.Models.Entities;

/// <summary>
/// Extends the default Identity user with profile, address, avatar, loyalty points, and payment preferences.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(50)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Address { get; set; }

    public PaymentMethod PreferredPaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

    [MaxLength(300)]
    public string? ProfileImageUrl { get; set; }

    public int LoyaltyPoints { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
