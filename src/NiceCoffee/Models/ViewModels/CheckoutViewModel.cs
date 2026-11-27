using System.ComponentModel.DataAnnotations;
using NiceCoffee.Models.Entities;

namespace NiceCoffee.Models.ViewModels;

/// <summary>
/// View model for the checkout and payment form with loyalty points redemption.
/// </summary>
public class CheckoutViewModel
{
    public CartViewModel Cart { get; set; } = new();

    public int AvailableLoyaltyPoints { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "النقاط يجب أن تكون موجبة")]
    [Display(Name = "النقاط المراد استبدالها (كل 100 نقطة = 1 JD)")]
    public int PointsToRedeem { get; set; }

    [Required(ErrorMessage = "طريقة الدفع مطلوبة")]
    [Display(Name = "طريقة الدفع")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

    [Display(Name = "اسم حامل البطاقة")]
    [MaxLength(100)]
    public string? CardHolderName { get; set; }

    [Display(Name = "رقم البطاقة")]
    [RegularExpression(@"^\d{13,19}$", ErrorMessage = "رقم البطاقة يجب أن يكون بين 13 و 19 رقماً")]
    public string? CardNumber { get; set; }

    [Display(Name = "تاريخ الانتهاء (MM/YY)")]
    [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "الصيغة المطلوبة MM/YY")]
    public string? ExpiryDate { get; set; }

    [Display(Name = "رمز الأمان (CVV)")]
    [RegularExpression(@"^\d{3,4}$", ErrorMessage = "رمز CVV يجب أن يكون 3 أو 4 أرقام")]
    public string? Cvv { get; set; }

    [Display(Name = "ملاحظات التوصيل")]
    [MaxLength(300)]
    public string? DeliveryNotes { get; set; }
}
