using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using NiceCoffee.Models.Entities;

namespace NiceCoffee.Models.ViewModels;

/// <summary>
/// View model for viewing and editing the customer's profile.
/// </summary>
public class ProfileViewModel
{
    [Required(ErrorMessage = "الاسم مطلوب")]
    [MaxLength(50, ErrorMessage = "الاسم يجب ألا يتجاوز 50 حرفاً")]
    [Display(Name = "اسم المستخدم")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "رقم الهاتف غير صالح")]
    [MaxLength(20, ErrorMessage = "رقم الهاتف طويل جداً")]
    [Display(Name = "رقم التلفون")]
    public string? PhoneNumber { get; set; }

    [MaxLength(250, ErrorMessage = "العنوان يجب ألا يتجاوز 250 حرفاً")]
    [Display(Name = "الموقع / العنوان")]
    public string? Address { get; set; }

    [Display(Name = "طريقة الدفع المحفوظة")]
    public PaymentMethod PreferredPaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

    public string? ProfileImageUrl { get; set; }

    [Display(Name = "صورة الحساب")]
    public IFormFile? ProfileImage { get; set; }
}
