using CarRentalApp.Domain.Entities;
using CarRentalApp.Domain.Enums;

namespace CarRentalApp.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<int> SaveChangesAsync();
}

public interface IBranchRepository : IRepository<Branch>
{
    Task<IEnumerable<Branch>> GetActiveAsync();
    Task<Branch?> GetWithCarsAsync(int id);
}

public interface ICarRepository : IRepository<Car>
{
    Task<IEnumerable<Car>> GetAvailableAsync();
    Task<IEnumerable<Car>> GetByBranchIdAsync(int branchId);
    Task<Car?> GetByPlateNumberAsync(string plateNumber);
    Task<Car?> GetWithDetailsAsync(int id);
    Task<bool> IsAvailableForDatesAsync(int carId, DateTime startDate, DateTime endDate, int? excludeRentalId = null);
}

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email);
    Task<Customer?> GetByLicenseNumberAsync(string licenseNumber);
}

public interface IRentalRepository : IRepository<Rental>
{
    Task<IEnumerable<Rental>> GetByCarIdAsync(int carId);
    Task<IEnumerable<Rental>> GetByCustomerIdAsync(int customerId);
    Task<IEnumerable<Rental>> GetByStatusAsync(RentalStatus status);
    Task<Rental?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Rental>> GetActiveRentalsAsync();
}

public interface IPaymentRepository : IRepository<Payment>
{
    Task<Payment?> GetByRentalIdAsync(int rentalId);
}
