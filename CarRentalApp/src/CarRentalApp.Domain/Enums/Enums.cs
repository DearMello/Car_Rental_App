namespace CarRentalApp.Domain.Enums;

public enum CarStatus
{
    Available = 0,
    Rented = 1,
    Maintenance = 2,
    Unavailable = 3
}

public enum FuelType
{
    Petrol = 0,
    Diesel = 1,
    Electric = 2,
    Hybrid = 3
}

public enum TransmissionType
{
    Manual = 0,
    Automatic = 1
}

public enum RentalStatus
{
    Reserved = 0,
    Active = 1,
    Returned = 2,
    Cancelled = 3
}

public enum PaymentMethod
{
    Cash = 0,
    CreditCard = 1,
    DebitCard = 2,
    BankTransfer = 3
}

public enum PaymentStatus
{
    Pending = 0,
    Completed = 1,
    Refunded = 2,
    Failed = 3
}
