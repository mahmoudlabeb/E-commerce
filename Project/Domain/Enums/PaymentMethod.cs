namespace Project.Domain.Enums;

/// <summary>
/// Represents the payment method chosen by the customer.
/// </summary>
public enum PaymentMethod
{
    CreditCard = 0,
    PayPal = 1,
    COD = 2,      // Cash On Delivery
    Wallet = 3
}
