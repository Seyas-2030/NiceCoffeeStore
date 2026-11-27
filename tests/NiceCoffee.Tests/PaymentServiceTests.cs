using Microsoft.Extensions.Logging.Abstractions;
using NiceCoffee.Models.Entities;
using NiceCoffee.Models.ViewModels;
using NiceCoffee.Services;

namespace NiceCoffee.Tests;

public class PaymentServiceTests
{
    private static PaymentService CreateService() =>
        new(NullLogger<PaymentService>.Instance);

    [Fact]
    public async Task ProcessPaymentAsync_CashOnDelivery_SucceedsWithCodPrefix()
    {
        var service = CreateService();
        var model = new CheckoutViewModel { PaymentMethod = PaymentMethod.CashOnDelivery };

        var result = await service.ProcessPaymentAsync(model, 15);

        Assert.True(result.Success);
        Assert.StartsWith("COD-", result.TransactionId);
    }

    [Fact]
    public async Task ProcessPaymentAsync_InvalidAmount_Fails()
    {
        var service = CreateService();
        var model = new CheckoutViewModel { PaymentMethod = PaymentMethod.CashOnDelivery };

        var result = await service.ProcessPaymentAsync(model, 0);

        Assert.False(result.Success);
        Assert.Null(result.TransactionId);
    }

    [Theory]
    [InlineData("4111111111111111", true)]   // Valid Visa test number (Luhn)
    [InlineData("4111111111111112", false)]  // Invalid Luhn check digit
    [InlineData("1234", false)]              // Too short
    [InlineData("", false)]                  // Empty
    public void ValidateCardNumber_ChecksLuhnAlgorithm(string cardNumber, bool expected)
    {
        var service = CreateService();

        Assert.Equal(expected, service.ValidateCardNumber(cardNumber));
    }

    [Fact]
    public async Task ProcessPaymentAsync_ValidCard_SucceedsWithTxnPrefix()
    {
        var service = CreateService();
        var model = new CheckoutViewModel
        {
            PaymentMethod = PaymentMethod.CreditCard,
            CardHolderName = "Salah",
            CardNumber = "4111111111111111",
            ExpiryDate = "12/28",
            Cvv = "123"
        };

        var result = await service.ProcessPaymentAsync(model, 20);

        Assert.True(result.Success);
        Assert.StartsWith("TXN-", result.TransactionId);
    }
}
