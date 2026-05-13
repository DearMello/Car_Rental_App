using CarRentalApp.Application.DTOs;
using CarRentalApp.Application.Interfaces;
using CarRentalApp.Domain.Entities;
using CarRentalApp.Domain.Interfaces;

namespace CarRentalApp.Application.Services;

public class BranchService : IBranchService
{
    private readonly IBranchRepository _repo;

    public BranchService(IBranchRepository repo) => _repo = repo;

    public async Task<IEnumerable<BranchDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(b => MapToDto(b, b.Cars?.Count ?? 0));

    public async Task<BranchDto?> GetByIdAsync(int id)
    {
        var b = await _repo.GetWithCarsAsync(id);
        return b is null ? null : MapToDto(b, b.Cars?.Count ?? 0);
    }

    public async Task<IEnumerable<BranchDto>> GetActiveAsync()
        => (await _repo.GetActiveAsync()).Select(b => MapToDto(b, 0));

    public async Task<BranchDto> CreateAsync(CreateBranchDto dto)
    {
        var branch = new Branch
        {
            Name = dto.Name,
            Address = dto.Address,
            City = dto.City,
            Phone = dto.Phone
        };
        await _repo.AddAsync(branch);
        await _repo.SaveChangesAsync();
        return MapToDto(branch, 0);
    }

    public async Task<BranchDto?> UpdateAsync(int id, UpdateBranchDto dto)
    {
        var branch = await _repo.GetByIdAsync(id);
        if (branch is null) return null;

        branch.Name = dto.Name;
        branch.Address = dto.Address;
        branch.City = dto.City;
        branch.Phone = dto.Phone;
        branch.IsActive = dto.IsActive;
        branch.UpdatedAt = DateTime.UtcNow;

        _repo.Update(branch);
        await _repo.SaveChangesAsync();
        return MapToDto(branch, 0);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var branch = await _repo.GetByIdAsync(id);
        if (branch is null) return false;
        _repo.Delete(branch);
        await _repo.SaveChangesAsync();
        return true;
    }

    private static BranchDto MapToDto(Branch b, int carCount) => new()
    {
        Id = b.Id,
        Name = b.Name,
        Address = b.Address,
        City = b.City,
        Phone = b.Phone,
        IsActive = b.IsActive,
        CarCount = carCount
    };
}

public class CarService : ICarService
{
    private readonly ICarRepository _repo;

    public CarService(ICarRepository repo) => _repo = repo;

    public async Task<IEnumerable<CarDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    public async Task<CarDto?> GetByIdAsync(int id)
    {
        var c = await _repo.GetWithDetailsAsync(id);
        return c is null ? null : MapToDto(c);
    }

    public async Task<IEnumerable<CarDto>> GetAvailableAsync()
        => (await _repo.GetAvailableAsync()).Select(MapToDto);

    public async Task<IEnumerable<CarDto>> GetByBranchAsync(int branchId)
        => (await _repo.GetByBranchIdAsync(branchId)).Select(MapToDto);

    public async Task<IEnumerable<CarDto>> GetAvailableForDatesAsync(DateTime startDate, DateTime endDate)
    {
        var all = await _repo.GetAvailableAsync();
        var result = new List<CarDto>();
        foreach (var car in all)
        {
            var isAvailable = await _repo.IsAvailableForDatesAsync(car.Id, startDate, endDate);
            if (isAvailable) result.Add(MapToDto(car));
        }
        return result;
    }

    public async Task<CarDto> CreateAsync(CreateCarDto dto)
    {
        var car = new Car
        {
            Brand = dto.Brand,
            Model = dto.Model,
            Year = dto.Year,
            PlateNumber = dto.PlateNumber,
            Color = dto.Color,
            Seats = dto.Seats,
            DailyRate = dto.DailyRate,
            FuelType = dto.FuelType,
            Transmission = dto.Transmission,
            BranchId = dto.BranchId
        };
        await _repo.AddAsync(car);
        await _repo.SaveChangesAsync();
        return MapToDto(car);
    }

    public async Task<CarDto?> UpdateAsync(int id, UpdateCarDto dto)
    {
        var car = await _repo.GetByIdAsync(id);
        if (car is null) return null;

        car.Brand = dto.Brand;
        car.Model = dto.Model;
        car.Color = dto.Color;
        car.DailyRate = dto.DailyRate;
        car.Seats = dto.Seats;
        car.Status = dto.Status;
        car.FuelType = dto.FuelType;
        car.Transmission = dto.Transmission;
        car.BranchId = dto.BranchId;
        car.UpdatedAt = DateTime.UtcNow;

        _repo.Update(car);
        await _repo.SaveChangesAsync();
        return MapToDto(car);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var car = await _repo.GetByIdAsync(id);
        if (car is null) return false;
        _repo.Delete(car);
        await _repo.SaveChangesAsync();
        return true;
    }

    private static CarDto MapToDto(Car c) => new()
    {
        Id = c.Id,
        Brand = c.Brand,
        Model = c.Model,
        Year = c.Year,
        PlateNumber = c.PlateNumber,
        Color = c.Color,
        Seats = c.Seats,
        DailyRate = c.DailyRate,
        Status = c.Status,
        FuelType = c.FuelType,
        Transmission = c.Transmission,
        BranchId = c.BranchId,
        BranchName = c.Branch?.Name ?? string.Empty,
        BranchCity = c.Branch?.City ?? string.Empty
    };
}
