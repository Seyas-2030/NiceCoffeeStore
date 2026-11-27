using NiceCoffee.Models.ViewModels;

namespace NiceCoffee.Services.Interfaces;

/// <summary>
/// Result of a payment processing attempt.
/// </summary>
public record PaymentResult(bool Success, string? TransactionId, string Message);

/// <summary>
/// Service for processing customer payments.
/// </summary>
public interface IPaymentService
{
    Task<PaymentResult> ProcessPaymentAsync(CheckoutViewModel model, int amount);
    bool ValidateCardNumber(string? cardNumber);
}
