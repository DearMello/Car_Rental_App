using CarRentalApp.Domain.Entities;
using CarRentalApp.Domain.Enums;
using CarRentalApp.Domain.Interfaces;
using CarRentalApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRentalApp.Infrastructure.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly CarRentalDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(CarRentalDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
    public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
    public void Update(T entity) => _dbSet.Update(entity);
    public void Delete(T entity) => _dbSet.Remove(entity);
    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
}

public class BranchRepository : GenericRepository<Branch>, IBranchRepository
{
    public BranchRepository(CarRentalDbContext context) : base(context) { }

    public async Task<IEnumerable<Branch>> GetActiveAsync()
        => await _context.Branches.Where(b => b.IsActive).ToListAsync();

    public async Task<Branch?> GetWithCarsAsync(int id)
        => await _context.Branches
            .Include(b => b.Cars)
            .FirstOrDefaultAsync(b => b.Id == id);
}

public class CarRepository : GenericRepository<Car>, ICarRepository
{
    public CarRepository(CarRentalDbContext context) : base(context) { }

    public async Task<IEnumerable<Car>> GetAvailableAsync()
        => await _context.Cars
            .Include(c => c.Branch)
            .Where(c => c.Status == CarStatus.Available)
            .ToListAsync();

    public async Task<IEnumerable<Car>> GetByBranchIdAsync(int branchId)
        => await _context.Cars
            .Include(c => c.Branch)
            .Where(c => c.BranchId == branchId)
            .ToListAsync();

    public async Task<Car?> GetByPlateNumberAsync(string plateNumber)
        => await _context.Cars
            .Include(c => c.Branch)
            .FirstOrDefaultAsync(c => c.PlateNumber == plateNumber);

    public async Task<Car?> GetWithDetailsAsync(int id)
        => await _context.Cars
            .Include(c => c.Branch)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> IsAvailableForDatesAsync(int carId, DateTime startDate, DateTime endDate, int? excludeRentalId = null)
    {
        var query = _context.Rentals
            .Where(r => r.CarId == carId
                && r.Status != RentalStatus.Cancelled
                && r.Status != RentalStatus.Returned
                && r.StartDate < endDate
                && r.EndDate > startDate);

        if (excludeRentalId.HasValue)
            query = query.Where(r => r.Id != excludeRentalId.Value);

        return !await query.AnyAsync();
    }
}

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(CarRentalDbContext context) : base(context) { }

    public async Task<Customer?> GetByEmailAsync(string email)
        => await _context.Customers
            .FirstOrDefaultAsync(c => c.Email.ToLower() == email.ToLower());

    public async Task<Customer?> GetByLicenseNumberAsync(string licenseNumber)
        => await _context.Customers
            .FirstOrDefaultAsync(c => c.LicenseNumber == licenseNumber);
}

public class RentalRepository : GenericRepository<Rental>, IRentalRepository
{
    public RentalRepository(CarRentalDbContext context) : base(context) { }

    public async Task<IEnumerable<Rental>> GetByCarIdAsync(int carId)
        => await _context.Rentals
            .Include(r => r.Car).ThenInclude(c => c.Branch)
            .Include(r => r.Customer)
            .Include(r => r.Payment)
            .Where(r => r.CarId == carId)
            .ToListAsync();

    public async Task<IEnumerable<Rental>> GetByCustomerIdAsync(int customerId)
        => await _context.Rentals
            .Include(r => r.Car).ThenInclude(c => c.Branch)
            .Include(r => r.Customer)
            .Include(r => r.Payment)
            .Where(r => r.CustomerId == customerId)
            .ToListAsync();

    public async Task<IEnumerable<Rental>> GetByStatusAsync(RentalStatus status)
        => await _context.Rentals
            .Include(r => r.Car).ThenInclude(c => c.Branch)
            .Include(r => r.Customer)
            .Include(r => r.Payment)
            .Where(r => r.Status == status)
            .ToListAsync();

    public async Task<Rental?> GetWithDetailsAsync(int id)
        => await _context.Rentals
            .Include(r => r.Car).ThenInclude(c => c.Branch)
            .Include(r => r.Customer)
            .Include(r => r.Payment)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IEnumerable<Rental>> GetActiveRentalsAsync()
        => await _context.Rentals
            .Include(r => r.Car).ThenInclude(c => c.Branch)
            .Include(r => r.Customer)
            .Include(r => r.Payment)
            .Where(r => r.Status == RentalStatus.Active)
            .ToListAsync();
}

public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(CarRentalDbContext context) : base(context) { }

    public async Task<Payment?> GetByRentalIdAsync(int rentalId)
        => await _context.Payments
            .FirstOrDefaultAsync(p => p.RentalId == rentalId);
}
