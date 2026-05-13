using CarRentalApp.Domain.Enums;

namespace CarRentalApp.Domain.Entities;

public class Payment : BaseEntity
{
    public int RentalId { get; set; }
    public Rental Rental { get; set; } = null!;

    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime PaidAt { get; set; }
    public string? TransactionReference { get; set; }
}
