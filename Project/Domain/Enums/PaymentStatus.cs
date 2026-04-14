namespace Project.Domain.Enums;

/// <summary>
/// Represents the current status of a payment transaction.
/// </summary>
public enum PaymentStatus
{
    Pending = 0,
    Paid = 1,
    Failed = 2,
    Refunded = 3
}
