using CarRentalApp.Domain.Enums;

namespace CarRentalApp.Application.DTOs;

public class CarDto
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int Seats { get; set; }
    public decimal DailyRate { get; set; }
    public CarStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public FuelType FuelType { get; set; }
    public string FuelTypeName => FuelType.ToString();
    public TransmissionType Transmission { get; set; }
    public string TransmissionName => Transmission.ToString();
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string BranchCity { get; set; } = string.Empty;
}

public class CreateCarDto
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int Seats { get; set; }
    public decimal DailyRate { get; set; }
    public FuelType FuelType { get; set; }
    public TransmissionType Transmission { get; set; }
    public int BranchId { get; set; }
}

public class UpdateCarDto
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal DailyRate { get; set; }
    public int Seats { get; set; }
    public CarStatus Status { get; set; }
    public FuelType FuelType { get; set; }
    public TransmissionType Transmission { get; set; }
    public int BranchId { get; set; }
}
