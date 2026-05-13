using CarRentalApp.Application.DTOs;
using CarRentalApp.Application.Interfaces;
using CarRentalApp.Domain.Entities;
using CarRentalApp.Domain.Enums;
using CarRentalApp.Domain.Interfaces;

namespace CarRentalApp.Application.Services;

public class RentalService : IRentalService
{
    private readonly IRentalRepository _rentalRepo;
    private readonly ICarRepository _carRepo;
    private readonly ICustomerRepository _customerRepo;
    private readonly IPaymentRepository _paymentRepo;

    public RentalService(
        IRentalRepository rentalRepo,
        ICarRepository carRepo,
        ICustomerRepository customerRepo,
        IPaymentRepository paymentRepo)
    {
        _rentalRepo = rentalRepo;
        _carRepo = carRepo;
        _customerRepo = customerRepo;
        _paymentRepo = paymentRepo;
    }

    public async Task<IEnumerable<RentalDto>> GetAllAsync()
        => (await _rentalRepo.GetAllAsync()).Select(MapToDto);

    public async Task<RentalDto?> GetByIdAsync(int id)
    {
        var r = await _rentalRepo.GetWithDetailsAsync(id);
        return r is null ? null : MapToDto(r);
    }

    public async Task<IEnumerable<RentalDto>> GetByCustomerIdAsync(int customerId)
        => (await _rentalRepo.GetByCustomerIdAsync(customerId)).Select(MapToDto);

    public async Task<IEnumerable<RentalDto>> GetByCarIdAsync(int carId)
        => (await _rentalRepo.GetByCarIdAsync(carId)).Select(MapToDto);

    public async Task<IEnumerable<RentalDto>> GetByStatusAsync(RentalStatus status)
        => (await _rentalRepo.GetByStatusAsync(status)).Select(MapToDto);

    public async Task<IEnumerable<RentalDto>> GetActiveRentalsAsync()
        => (await _rentalRepo.GetActiveRentalsAsync()).Select(MapToDto);

    public async Task<RentalDto> CreateAsync(CreateRentalDto dto)
    {
        if (dto.StartDate >= dto.EndDate)
            throw new InvalidOperationException("End date must be after start date.");

        if (dto.StartDate < DateTime.UtcNow.Date)
            throw new InvalidOperationException("Start date cannot be in the past.");

        var customer = await _customerRepo.GetByIdAsync(dto.CustomerId)
            ?? throw new InvalidOperationException("Customer not found.");

        if (!customer.IsActive)
            throw new InvalidOperationException("Customer account is inactive.");

        if (customer.LicenseExpiry <= DateTime.UtcNow)
            throw new InvalidOperationException("Customer's driving license has expired.");

        var car = await _carRepo.GetByIdAsync(dto.CarId)
            ?? throw new InvalidOperationException("Car not found.");

        if (car.Status != CarStatus.Available)
            throw new InvalidOperationException($"Car is not available. Current status: {car.Status}.");

        var isAvailable = await _carRepo.IsAvailableForDatesAsync(dto.CarId, dto.StartDate, dto.EndDate);
        if (!isAvailable)
            throw new InvalidOperationException("Car is already booked for the selected dates.");

        var totalDays = (int)(dto.EndDate - dto.StartDate).TotalDays;
        var totalAmount = totalDays * car.DailyRate;

        var rental = new Rental
        {
            CarId = dto.CarId,
            CustomerId = dto.CustomerId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            TotalAmount = totalAmount,
            Status = RentalStatus.Reserved,
            Notes = dto.Notes
        };

        car.Status = CarStatus.Rented;
        car.UpdatedAt = DateTime.UtcNow;
        _carRepo.Update(car);

        await _rentalRepo.AddAsync(rental);
        await _rentalRepo.SaveChangesAsync();
        return MapToDto(rental);
    }

    public async Task<RentalDto?> ReturnCarAsync(int id, ReturnCarDto dto)
    {
        var rental = await _rentalRepo.GetWithDetailsAsync(id);
        if (rental is null) return null;

        if (rental.Status != RentalStatus.Active && rental.Status != RentalStatus.Reserved)
            throw new InvalidOperationException("Only active or reserved rentals can be returned.");

        rental.ActualReturnDate = dto.ActualReturnDate;
        rental.Status = RentalStatus.Returned;
        rental.UpdatedAt = DateTime.UtcNow;

        if (rental.Car is not null)
        {
            rental.Car.Status = CarStatus.Available;
            rental.Car.UpdatedAt = DateTime.UtcNow;
            _carRepo.Update(rental.Car);
        }

        _rentalRepo.Update(rental);
        await _rentalRepo.SaveChangesAsync();
        return MapToDto(rental);
    }

    public async Task<bool> CancelAsync(int id)
    {
        var rental = await _rentalRepo.GetWithDetailsAsync(id);
        if (rental is null) return false;

        if (rental.Status == RentalStatus.Active)
            throw new InvalidOperationException("Cannot cancel an active rental. Please use the return process.");

        if (rental.Status == RentalStatus.Returned)
            throw new InvalidOperationException("Cannot cancel a rental that has already been returned.");

        rental.Status = RentalStatus.Cancelled;
        rental.UpdatedAt = DateTime.UtcNow;

        if (rental.Car is not null)
        {
            rental.Car.Status = CarStatus.Available;
            rental.Car.UpdatedAt = DateTime.UtcNow;
            _carRepo.Update(rental.Car);
        }

        _rentalRepo.Update(rental);
        await _rentalRepo.SaveChangesAsync();
        return true;
    }

    public async Task<PaymentDto> ProcessPaymentAsync(CreatePaymentDto dto)
    {
        var rental = await _rentalRepo.GetByIdAsync(dto.RentalId)
            ?? throw new InvalidOperationException("Rental not found.");

        var existing = await _paymentRepo.GetByRentalIdAsync(dto.RentalId);
        if (existing is not null && existing.Status == PaymentStatus.Completed)
            throw new InvalidOperationException("Payment for this rental has already been completed.");

        var payment = new Payment
        {
            RentalId = dto.RentalId,
            Amount = rental.TotalAmount,
            Method = dto.Method,
            Status = PaymentStatus.Completed,
            PaidAt = DateTime.UtcNow,
            TransactionReference = dto.TransactionReference
        };

        if (rental.Status == RentalStatus.Reserved)
        {
            rental.Status = RentalStatus.Active;
            rental.UpdatedAt = DateTime.UtcNow;
            _rentalRepo.Update(rental);
        }

        await _paymentRepo.AddAsync(payment);
        await _paymentRepo.SaveChangesAsync();
        return MapPaymentToDto(payment);
    }

    private static RentalDto MapToDto(Rental r) => new()
    {
        Id = r.Id,
        CarId = r.CarId,
        CarBrand = r.Car?.Brand ?? string.Empty,
        CarModel = r.Car?.Model ?? string.Empty,
        CarPlateNumber = r.Car?.PlateNumber ?? string.Empty,
        CustomerId = r.CustomerId,
        CustomerFullName = r.Customer is not null ? $"{r.Customer.FirstName} {r.Customer.LastName}" : string.Empty,
        CustomerEmail = r.Customer?.Email ?? string.Empty,
        StartDate = r.StartDate,
        EndDate = r.EndDate,
        ActualReturnDate = r.ActualReturnDate,
        TotalDays = (int)(r.EndDate - r.StartDate).TotalDays,
        TotalAmount = r.TotalAmount,
        Status = r.Status,
        Notes = r.Notes,
        Payment = r.Payment is not null ? MapPaymentToDto(r.Payment) : null
    };

    private static PaymentDto MapPaymentToDto(Payment p) => new()
    {
        Id = p.Id,
        RentalId = p.RentalId,
        Amount = p.Amount,
        Method = p.Method,
        Status = p.Status,
        PaidAt = p.PaidAt,
        TransactionReference = p.TransactionReference
    };
}
