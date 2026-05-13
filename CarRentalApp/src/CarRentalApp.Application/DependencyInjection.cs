using CarRentalApp.Application.Interfaces;
using CarRentalApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CarRentalApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<ICarService, CarService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IRentalService, RentalService>();
        return services;
    }
}
