using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using NiceCoffee.Services.Interfaces;

namespace NiceCoffee.Services;

/// <summary>
/// Payment processor supporting Cash on Delivery and Credit Card validation (Luhn check).
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(ILogger<PaymentService> logger)
    {
        _logger = logger;
    }

    public Task<PaymentResult> ProcessPaymentAsync(CheckoutViewModel model, int amount)
    {
        if (amount <= 0)
        {
            return Task.FromResult(new PaymentResult(false, null, "المبلغ يجب أن يكون أكبر من صفر."));
        }

        if (model.PaymentMethod == PaymentMethod.CashOnDelivery)
        {
            var codRef = $"COD-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
            _logger.LogInformation("Cash on delivery order confirmed: {TransactionId}, Amount: {Amount} JD", codRef, amount);
            return Task.FromResult(new PaymentResult(true, codRef, "تم تأكيد الدفع عند الاستلام بنجاح."));
        }

        // Credit Card validation
        if (string.IsNullOrWhiteSpace(model.CardHolderName) ||
            string.IsNullOrWhiteSpace(model.CardNumber) ||
            string.IsNullOrWhiteSpace(model.ExpiryDate) ||
            string.IsNullOrWhiteSpace(model.Cvv))
        {
            return Task.FromResult(new PaymentResult(false, null, "يرجى إدخال جميع بيانات البطاقة."));
        }

        if (!ValidateCardNumber(model.CardNumber))
        {
            _logger.LogWarning("Invalid card number rejected during checkout");
            return Task.FromResult(new PaymentResult(false, null, "رقم البطاقة غير صالح."));
        }

        var txId = $"TXN-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";
        _logger.LogInformation("Card payment processed: {TransactionId}, Amount: {Amount} JD", txId, amount);
        return Task.FromResult(new PaymentResult(true, txId, "تمت عملية الدفع بالبطاقة بنجاح."));
    }

    /// <summary>
    /// Validates a credit card number using the Luhn algorithm.
    /// </summary>
    public bool ValidateCardNumber(string? cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            return false;

        var digits = cardNumber.Replace(" ", "").Replace("-", "");
        if (digits.Length < 13 || digits.Length > 19 || !digits.All(char.IsDigit))
            return false;

        int sum = 0;
        bool alternate = false;

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            int n = digits[i] - '0';
            if (alternate)
            {
                n *= 2;
                if (n > 9) n -= 9;
            }
            sum += n;
            alternate = !alternate;
        }

        return sum % 10 == 0;
    }
}
