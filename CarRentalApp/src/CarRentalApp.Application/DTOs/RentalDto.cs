using CarRentalApp.Domain.Enums;

namespace CarRentalApp.Application.DTOs;

public class RentalDto
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public string CarBrand { get; set; } = string.Empty;
    public string CarModel { get; set; } = string.Empty;
    public string CarPlateNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerFullName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public int TotalDays { get; set; }
    public decimal TotalAmount { get; set; }
    public RentalStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public string? Notes { get; set; }
    public PaymentDto? Payment { get; set; }
}

public class CreateRentalDto
{
    public int CarId { get; set; }
    public int CustomerId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Notes { get; set; }
}

public class ReturnCarDto
{
    public DateTime ActualReturnDate { get; set; }
}

public class PaymentDto
{
    public int Id { get; set; }
    public int RentalId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string MethodName => Method.ToString();
    public PaymentStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public DateTime PaidAt { get; set; }
    public string? TransactionReference { get; set; }
}

public class CreatePaymentDto
{
    public int RentalId { get; set; }
    public PaymentMethod Method { get; set; }
    public string? TransactionReference { get; set; }
}
