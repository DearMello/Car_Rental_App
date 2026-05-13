using CarRentalApp.Application.DTOs;
using CarRentalApp.Domain.Enums;

namespace CarRentalApp.Application.Interfaces;

public interface IBranchService
{
    Task<IEnumerable<BranchDto>> GetAllAsync();
    Task<BranchDto?> GetByIdAsync(int id);
    Task<IEnumerable<BranchDto>> GetActiveAsync();
    Task<BranchDto> CreateAsync(CreateBranchDto dto);
    Task<BranchDto?> UpdateAsync(int id, UpdateBranchDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface ICarService
{
    Task<IEnumerable<CarDto>> GetAllAsync();
    Task<CarDto?> GetByIdAsync(int id);
    Task<IEnumerable<CarDto>> GetAvailableAsync();
    Task<IEnumerable<CarDto>> GetByBranchAsync(int branchId);
    Task<IEnumerable<CarDto>> GetAvailableForDatesAsync(DateTime startDate, DateTime endDate);
    Task<CarDto> CreateAsync(CreateCarDto dto);
    Task<CarDto?> UpdateAsync(int id, UpdateCarDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllAsync();
    Task<CustomerDto?> GetByIdAsync(int id);
    Task<CustomerDto?> GetByEmailAsync(string email);
    Task<CustomerDto> CreateAsync(CreateCustomerDto dto);
    Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IRentalService
{
    Task<IEnumerable<RentalDto>> GetAllAsync();
    Task<RentalDto?> GetByIdAsync(int id);
    Task<IEnumerable<RentalDto>> GetByCustomerIdAsync(int customerId);
    Task<IEnumerable<RentalDto>> GetByCarIdAsync(int carId);
    Task<IEnumerable<RentalDto>> GetByStatusAsync(RentalStatus status);
    Task<IEnumerable<RentalDto>> GetActiveRentalsAsync();
    Task<RentalDto> CreateAsync(CreateRentalDto dto);
    Task<RentalDto?> ReturnCarAsync(int id, ReturnCarDto dto);
    Task<bool> CancelAsync(int id);
    Task<PaymentDto> ProcessPaymentAsync(CreatePaymentDto dto);
}
