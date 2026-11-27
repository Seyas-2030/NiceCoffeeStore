using System.ComponentModel.DataAnnotations;

namespace NiceCoffee.Models.ViewModels;

/// <summary>
/// View model for creating/editing orders.
/// </summary>
public class OrderViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم الطلب مطلوب")]
    [MaxLength(100, ErrorMessage = "الاسم يجب ألا يتجاوز 100 حرف")]
    [Display(Name = "اسم الطلب")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "السعر مطلوب")]
    [Range(1, int.MaxValue, ErrorMessage = "السعر يجب أن يكون أكبر من صفر")]
    [Display(Name = "السعر (JD)")]
    public int Price { get; set; }

    [Display(Name = "عنصر القائمة")]
    public int? MenuItemId { get; set; }
}
