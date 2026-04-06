using EfCoreExample.Domain.Abstractions;
using EfCoreExample.Domain.Shipments;
using EfCoreExample.Infrastructure.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EfCoreExample.Infrastructure.EntityFrameworkCore;

public static class EntityFrameworkCoreExtensions
{
    public static void AddEntityFrameworkCore(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString, _ =>
            {
            });
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IShipmentRepository, ShipmentRepository>();
    }
}