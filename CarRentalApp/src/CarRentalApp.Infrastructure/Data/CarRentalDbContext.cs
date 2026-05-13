using CarRentalApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRentalApp.Infrastructure.Data;

public class CarRentalDbContext : DbContext
{
    public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options) : base(options) { }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Branch>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(150);
            e.Property(x => x.Address).HasMaxLength(300);
            e.Property(x => x.City).HasMaxLength(100);
            e.Property(x => x.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<Car>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Brand).IsRequired().HasMaxLength(100);
            e.Property(x => x.Model).IsRequired().HasMaxLength(100);
            e.Property(x => x.PlateNumber).IsRequired().HasMaxLength(20);
            e.Property(x => x.Color).HasMaxLength(50);
            e.Property(x => x.DailyRate).HasColumnType("decimal(18,2)");
            e.HasIndex(x => x.PlateNumber).IsUnique();
            e.HasOne(x => x.Branch)
                .WithMany(x => x.Cars)
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(200);
            e.Property(x => x.LicenseNumber).IsRequired().HasMaxLength(50);
            e.Property(x => x.Address).HasMaxLength(300);
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.LicenseNumber).IsUnique();
        });

        modelBuilder.Entity<Rental>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.Notes).HasMaxLength(500);
            e.HasOne(x => x.Car)
                .WithMany(x => x.Rentals)
                .HasForeignKey(x => x.CarId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Customer)
                .WithMany(x => x.Rentals)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            e.Property(x => x.TransactionReference).HasMaxLength(100);
            e.HasOne(x => x.Rental)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.RentalId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
