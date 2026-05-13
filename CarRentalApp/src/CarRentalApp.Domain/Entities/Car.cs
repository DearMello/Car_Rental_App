using CarRentalApp.Domain.Enums;

namespace CarRentalApp.Domain.Entities;

public class Car : BaseEntity
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int Seats { get; set; }
    public decimal DailyRate { get; set; }
    public CarStatus Status { get; set; } = CarStatus.Available;
    public FuelType FuelType { get; set; }
    public TransmissionType Transmission { get; set; }

    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
