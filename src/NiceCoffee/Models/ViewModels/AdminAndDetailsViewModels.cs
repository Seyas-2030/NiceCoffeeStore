using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using NiceCoffee.Models.Entities;

namespace NiceCoffee.Models.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int TotalRevenue { get; set; }
    public int TotalMenuItems { get; set; }
    public int TotalCustomers { get; set; }
    public List<Order> RecentOrders { get; set; } = new();
}

public class AdminMenuItemViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم المشروب مطلوب")]
    [MaxLength(100)]
    [Display(Name = "اسم المشروب")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "السعر مطلوب")]
    [Range(1, 1000, ErrorMessage = "السعر يجب أن يكون بين 1 و 1000")]
    [Display(Name = "السعر (JD)")]
    public int Price { get; set; }

    [MaxLength(500)]
    [Display(Name = "الوصف")]
    public string? Description { get; set; }

    [Display(Name = "التصنيف")]
    public MenuCategory Category { get; set; } = MenuCategory.Hot;

    [Display(Name = "متوفر في القائمة")]
    public bool IsAvailable { get; set; } = true;

    public string? ExistingImageUrl { get; set; }

    [Display(Name = "صورة المشروب")]
    public IFormFile? ImageFile { get; set; }
}

public class MenuDetailsViewModel
{
    public MenuItem MenuItem { get; set; } = null!;
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<Review> Reviews { get; set; } = new();

    [Range(1, 5, ErrorMessage = "التقييم يجب أن يكون من 1 إلى 5")]
    public int NewRating { get; set; } = 5;

    [Required(ErrorMessage = "يرجى كتابة تعليق")]
    [MaxLength(500, ErrorMessage = "التعليق يجب ألا يتجاوز 500 حرف")]
    public string NewComment { get; set; } = string.Empty;
}
