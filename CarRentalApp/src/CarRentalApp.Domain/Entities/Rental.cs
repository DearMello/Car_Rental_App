using CarRentalApp.Domain.Enums;

namespace CarRentalApp.Domain.Entities;

public class Rental : BaseEntity
{
    public int CarId { get; set; }
    public Car Car { get; set; } = null!;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public decimal TotalAmount { get; set; }
    public RentalStatus Status { get; set; } = RentalStatus.Reserved;
    public string? Notes { get; set; }

    public Payment? Payment { get; set; }
}
