using System.ComponentModel.DataAnnotations;

namespace NiceCoffee.Models.Entities;

/// <summary>
/// Represents a coffee or dessert item on the menu (catalog).
/// </summary>
public class MenuItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0, int.MaxValue)]
    public int Price { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(250)]
    public string? ImageUrl { get; set; }

    public MenuCategory Category { get; set; } = MenuCategory.Hot;

    public bool IsAvailable { get; set; } = true;

    // Navigation
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
